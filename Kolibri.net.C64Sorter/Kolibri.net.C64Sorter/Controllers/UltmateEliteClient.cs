using Kolibri.net.C64Sorter.Entities;
using Kolibri.net.Common.Utilities.Extensions;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using static Kolibri.net.C64Sorter.Controllers.Ultimate64Commands;
using Version = Kolibri.net.C64Sorter.Entities.Version;

// Make sure to install Newtonsoft.Json NuGet package if using older .NET versions, 
// or use the built-in System.Text.Json in modern .NET.
namespace Kolibri.net.C64Sorter.Controllers
{
    public class UltmateEliteClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private TcpClient? _keyboardSocket;
        private bool _noKeyboardUrl;
        private bool _sendingScript;
        private string _clientName;
        public string ClientName { get { return _clientName; } }

        public static FileInfo AppsettingsPath { get { return new FileInfo(@".\Resources\appsettings.json"); } }
        public static DirectoryInfo ResourcesPath { get { return new DirectoryInfo(@".\Resources\"); } }

        public UltmateEliteClient(string clientName)
        {
            _clientName = clientName;
            // Ultimate har plass til få forbindelser og avviser nye når gamle blir stående åpne.
            // Med levetid null lukkes hver forbindelse så snart svaret er lest
            _httpClient = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.Zero });
            _httpClient.BaseAddress = new Uri($"http://{_clientName}/"); // Replace with your API base URL
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<Version> GetVersionAsync() // Replace Product with your model class
        {
            HttpResponseMessage response = await _httpClient.GetAsync("v1/version"); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Version>();
            }
            else
            {
                throw new Exception($"{response.RequestMessage} Error: {response.StatusCode}");
            }
        }

        public async Task UploadAndRunPrgOrCrt(string ipAddress, FileInfo localFilePath)
        {
            var ext = Path.GetExtension(localFilePath.FullName).TrimStart('.').ToLower();
            using HttpClient client = new HttpClient();
            string url = $"http://{ipAddress}/v1/runners:run_{ext}";
            if (ext.Equals("sid") || ext.Equals("mod"))
                url = $"http://{ipAddress}/v1/runners:{ext}play";


            // Read the .prg file into a byte array
            byte[] prgData = await File.ReadAllBytesAsync(localFilePath.FullName);

            // Create the content as a binary stream
            using ByteArrayContent content = new ByteArrayContent(prgData);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            // Post the binary data to the Ultimate
            HttpResponseMessage response = await client.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
        }


        public string FtpUpload(string ipAddress, string localPath)

        {
            string remoteFileName = $"{Path.GetFileName(localPath)}";

            // The Ultimate-64 typically uses /usb0/ or /flash/
            string ftpUrl = $"ftp://{ipAddress}/Temp/{remoteFileName}";

            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
            request.Method = WebRequestMethods.Ftp.UploadFile;
            // No credentials usually needed, but you can provide dummy ones
            request.Credentials = new NetworkCredential("anonymous", string.Empty);

            byte[] fileContents = File.ReadAllBytes(localPath);
            request.ContentLength = fileContents.Length;

            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(fileContents, 0, fileContents.Length);
            }

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                Console.WriteLine($"Upload Finished: {response.StatusDescription}");
            }
            Thread.Sleep(500);
            return ftpUrl;
        }
      
        public async void MountAndRunExistingTempFile(string ipAddress, string remoteFileName, bool run=true)
        {
            var drive = "a";
            using HttpClient client = new HttpClient();
            var mode = "1541";//1541, 1571 and 1581
            var ext = Path.GetExtension(remoteFileName).TrimStart('.').ToLower();

            // 1. Mount the local file (now it has a name, extension doesn't matter if you use ?type=d64)
            string mountUrl = $"http://{ipAddress}/v1/drives/{drive}:mount?image=Temp/{remoteFileName}&type={ext}";

            switch (ext)// d64, g64, d71, g71 or d81.
            {
                case "d71":
                case "g71":
                    mode = "1571";

                    break;
                case "d81":
                    mode = "1581";

                    break;

                default:
                    mode = "1541";//1541, 1571 and 1581
                    break;
            }
            mountUrl += $"&mode={mode}";

            await client.PutAsync(mountUrl, null);

            // 2. Wait 1 second for the 1541 hardware to "see" the disk
            await Task.Delay(2000);
            if (run)
            {
                // 3. Send the keyboard commands
                string runCmd = "load\"*\",8,1\rrun\r";
                runCmd = (runCmd);
                // Ensure the data is URL-encoded
                string keyboardUrl = $"http://{ipAddress}/v1/machine:keyboard?data={runCmd}";
                var result = await client.PutAsync(keyboardUrl, null);
                if (!result.IsSuccessStatusCode)
                {
                    try { await SendCommandAsBytes(runCmd, ipAddress); }
                    finally { CloseKeyboard(); }
                }
            }
        }
        private async Task SendCommandAsBytes(string command, string ipAddress)
        {
            Config config = new Config() { Hostname = ipAddress };
            String text = command.ToUpper();
            if (!text.EndsWith('\r')) { text += "\r"; }
            var data = Encoding.ASCII.GetBytes(text);
            int startIndex = 0;
            const int count = 10;  // Max size of C64 keyboard buffer

            do
            {
                byte[] part = data.Skip(startIndex).Take(count).ToArray();
                await SendToKeyboard(config, part);
                // Ultimate overskriver bufferen, så C64 må få tid til å lese den. En hel linje tar lengst tid
                await Task.Delay(part.Contains((byte)'\r') ? 250 : 60);
                startIndex += count;
            }
            while (startIndex < data.Length);

        }

        /// <summary>
        /// Bruker samme forbindelse for alle delene. Ultimate har plass til få forbindelser og stopper hvis hver del får sin egen.
        /// </summary>
        private async Task SendToKeyboard(Config config, byte[] data)
        {
            if (_keyboardSocket == null)
            {
                var socket = new TcpClient { NoDelay = true };
                try
                {
                    using var timeout = new CancellationTokenSource(SOCKET_TIMEOUT);
                    await socket.ConnectAsync(config.Hostname, config.Port, timeout.Token);
                }
                catch (Exception ex)
                {
                    socket.Dispose();
                    throw new Exception("Ultimate64: Cannot send command: " + (ex is OperationCanceledException ? "Failed to connect - Check IP Address." : ex.Message));
                }
                _keyboardSocket = socket;
            }
            UInt16 command = (UInt16)SocketCommand.SOCKET_CMD_KEYB;
            byte[] header = { (byte)command, (byte)(command >> 8), (byte)data.Length, (byte)(data.Length >> 8) };
            await _keyboardSocket.GetStream().WriteAsync(header.Concat(data).ToArray());
        }

        #region Machine commands
        internal async Task<bool> MachineMenu(bool show=true)
        {
            HttpResponseMessage response = await _httpClient.GetAsync("v1/version"); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                string url = $"http://{_clientName}/v1/machine:menu_button";
                var res = await _httpClient.PutAsync(url, null);
                return res.IsSuccessStatusCode;
            }
            return false;
        } 

        internal async Task<bool> MachineReset()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("v1/version"); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                string url = $"http://{_clientName}/v1/machine:reset";
                var res = await _httpClient.PutAsync(url, null);
                return res.IsSuccessStatusCode;
            }
            return false;
        }

        internal async Task<bool> MachineReboot()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("v1/version"); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                string url = $"http://{_clientName}/v1/machine:reboot";
                var res = await _httpClient.PutAsync(url, null);
                return res.IsSuccessStatusCode;
            }
            return false;
        }

        internal async Task<bool> MachinePowerOff()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("v1/version"); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                string url = $"http://{_clientName}/v1/machine:poweroff";
                var res = await _httpClient.PutAsync(url, null);
                return res.IsSuccessStatusCode;
            }
            return false;
        }

        internal async Task<bool> MachineResume()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("v1/version"); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                string url = $"http://{_clientName}/v1/machine:resume";
                var res = await _httpClient.PutAsync(url, null);
                return res.IsSuccessStatusCode;
            }
            return false;
        }

        internal async Task<bool> MachinePause()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("v1/version"); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                string url = $"http://{_clientName}/v1/machine:pause";
                var res = await _httpClient.PutAsync(url, null);
                return res.IsSuccessStatusCode;
            }
            return false;
        }
        #endregion
        #region Configuration commands

        /// <summary>
        /// Types are video, audio and debug.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal async Task<string> ConfigurationGetCurrentStreamSettings(string type = "debug")
        {
            string ret = string.Empty;
            try
            {
                var url = $"v1/configs/Data Streams/Stream Debug to*/*current";
                if (type == "video")
                {
                    url = $"v1/configs/Data Streams/Stream VIC to*/*current";
                }
                if (type == "audio")
                {
                    url = $"v1/configs/Data Streams/Stream Audio to*/*current";
                }
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string test = string.Empty;
                        var json = await response.Content.ReadAsStringAsync();
                        dynamic data = JsonConvert.DeserializeObject<dynamic>(json.Replace(" ", string.Empty));
                        switch (type)
                        {
                            case "video": test = $"{data.DataStreams.StreamVICto.current}"; break;
                            case "audio": test = $"{data.DataStreams.StreamAudioto.current}"; break;
                            case "debug": test = $"{data.DataStreams.StreamDebugto.current}"; break;
                            default:
                                break;
                        } 
                        ret = test;
                    }
                    else
                    {
                          ret=string.Empty;
                    }
                }
            }
            catch (Exception) { }
            return ret;
        }



        internal async Task<int> ConfigurationGetVolumeLevel()
        {
            int ret = 0;
            var url = $"v1/configs/Speaker%20Mixer/Vol%20UltiSid%20{1}*/*current";
            HttpResponseMessage response = await _httpClient.GetAsync(url); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    dynamic data = JsonConvert.DeserializeObject<dynamic>(json.Replace(" ", string.Empty));
                    var test = $"{data.SpeakerMixer.VolUltiSid1.current}".Replace("dB", string.Empty).ToInt32();
                    ret = test;
                }
                else
                {
                    return ret;
                }
            }
            return ret;
        }
        /// <summary>
        /// Type can be UltiSid or Drive
        /// </summary>
        /// <param name="level"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        internal async Task<bool> ConfigurationVolumeLevel(int level, string type= "UltiSid")
        {
            HttpResponseMessage response = await _httpClient.GetAsync("v1/version"); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                int value = level;
                if (level < -18)
                {
                    if (level > -27)
                        value = -24;
                    else if (level > -30)
                        value = -27;
                    else if (level > -36)
                        value = -30;
                    else if (level > -36)
                        value = -30;
                    else value = -42;
                }

                //     var url = $"http://{_clientName}/v1/configs/Speaker%20Mixer/Vol%20UltiSid%20{2}?value={value}%20dB";
                var url = $"v1/configs/Speaker%20Mixer/Vol%20{type}%20{1}?value={value}%20dB";
                var result = await _httpClient.PutAsync(url, null);
                url = $"v1/configs/Speaker%20Mixer/Vol%20{type}%20{2}?value={value}%20dB";
                result = await _httpClient.PutAsync(url, null);
                string body = await result.Content.ReadAsStringAsync();
                return result.IsSuccessStatusCode;

                //using var client = new HttpClient();
                //client.BaseAddress = new Uri("http://192.168.5.65");

                //string category = Uri.EscapeDataString("Speaker Mixer");
                //string item = Uri.EscapeDataString("Vol UltiSid 1");

                //string url = $"/v1/configs/{category}/{item}?value=-5%20dB";

                //var result = await client.PutAsync(url, null);
                //string body = await result.Content.ReadAsStringAsync();

                //return result.IsSuccessStatusCode;





            }
            return false;
        }
        internal async Task<bool> ConfigurationVolumeOff()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("v1/version"); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                //Speaker Mixer/ Vol UltiSid 1
                //     string url = $"v1/configs/Speaker%20Mixer/Vol%20UltiSid%201?value={level}%20dB";
                //     var reult = await _httpClient.PutAsync(url, null); 

                var url = $"http://{_clientName}/v1/configs/Speaker%20Mixer/Speaker%20Enable?value=Disabled";
                var result = await _httpClient.PutAsync(url, null);
                //Thread.Sleep(1000);
                //url = $"http://{_clientName}/v1/configs/Audio%20Mixer/Vol%20UltiSid%201?value=Off";
                //result = await _httpClient.PutAsync(url, null);

                return result.IsSuccessStatusCode;
            }
            return false;
        }

        internal async Task<string> ConfigurationGetSpeakerEnable()
        {
            var url = $"v1/configs/Speaker%20Mixer/Speaker%20Enable/";
            HttpResponseMessage response = await _httpClient.GetAsync(url); // Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {
                // Read response content as a string asynchronously
                string responseBody = await response.Content.ReadAsStringAsync();


                Speaker dynamicObject = JsonConvert.DeserializeObject<Speaker>(responseBody);

                var ret = dynamicObject.SpeakerMixer.SpeakerEnable.current;
                return ret;
            }
            return null;
        }

        internal async Task<bool> ConfigurationSpeakerEnable(string state = "Enabled")
        {
            var url = $"v1/configs/Speaker%20Mixer/Speaker%20Enable?value={state}";
            HttpResponseMessage response = await _httpClient.PutAsync(url, null);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Lagrer hele den gjeldende konfigurasjonen til flash, slik at den lastes ved neste oppstart.
        /// Ultimate kan svare 200 og likevel melde feil i "errors".
        /// </summary>
        public async Task SaveConfigToFlash()
        {
            using HttpResponseMessage response = await _httpClient.PutAsync(ApiUrls.SaveConfigToFlash(_clientName), null);
            var errors = await ReadErrors(response);
            if (errors.Count > 0)
                throw new Exception(string.Join(Environment.NewLine, errors));
        }

        /// <summary>
        /// Setter verdiene i en kategori, uten å lagre til flash. Gyldige verdier tas i bruk selv om andre avvises.
        /// Send en kategori om gangen: Ultimate avviser JSON med mer enn 1024 elementer.
        /// </summary>
        /// <returns>Feilmeldinger fra Ultimate, tom liste når alt gikk bra</returns>
        public async Task<List<string>> UpdateConfigCategory(string category, Dictionary<string, string> values)
        {
            var json = JsonConvert.SerializeObject(new Dictionary<string, Dictionary<string, string>> { [category] = values });
            using var content = new ByteArrayContent(Encoding.UTF8.GetBytes(json));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json"); // Ultimate godtar ikke charset her
            using HttpResponseMessage response = await _httpClient.PostAsync(ApiUrls.UpdateConfig(_clientName), content);
            if (response.StatusCode == HttpStatusCode.Forbidden)
                response.EnsureSuccessStatusCode();
            return await ReadErrors(response);
        }

        /// <summary>
        /// Tar i bruk innholdet i en cfg-fil fra PC-en, uten å lagre til flash. Kaster ikke unntak; feil kommer i Problems.
        /// </summary>
        /// <returns>Antall kategorier som ble sendt, og feilmeldinger</returns>
        public async Task<(int Sent, List<string> Problems)> UploadCfg(string fileName, Action<string>? status = null)
        {
            var problems = new List<string>();
            int sent = 0;
            try
            {
                var config = ParseCfg(File.ReadAllLines(fileName));
                // Klokka i fila er fra da den ble laget, og ville stilt C64 tilbake i tid
                foreach (var clock in config.Keys.Where(k => k.Equals("Clock Settings", StringComparison.OrdinalIgnoreCase)).ToList())
                    config.Remove(clock);
                if (config.Count == 0)
                    throw new Exception("No settings found in the file.");

                // Nettverk til slutt, siden en ny IP-adresse kan bryte forbindelsen
                foreach (var category in config.OrderBy(c => Regex.IsMatch(c.Key, "network|ethernet|wifi", RegexOptions.IgnoreCase)))
                {
                    status?.Invoke($"Uploading {category.Key}...");
                    problems.AddRange(await UpdateConfigCategory(category.Key, category.Value));
                    sent++;
                }
            }
            catch (Exception ex)
            {
                problems.Add(ex.Message);
            }
            return (sent, problems);
        }

        /// <summary>
        /// Leser [kategori] og navn=verdi. Mellomrom i verdien beholdes, fordi Ultimate krever det (f.eks. " 0 dB").
        /// </summary>
        private static Dictionary<string, Dictionary<string, string>> ParseCfg(IEnumerable<string> lines)
        {
            var ret = new Dictionary<string, Dictionary<string, string>>();
            Dictionary<string, string> current = null;
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                int split = line.IndexOf('=');
                if (trimmed.StartsWith('[') && trimmed.EndsWith(']'))
                {
                    var name = trimmed[1..^1];
                    if (!ret.TryGetValue(name, out current))
                        ret[name] = current = new Dictionary<string, string>();
                }
                else if (current != null && split > 0)
                    current[line[..split].Trim()] = line[(split + 1)..];
            }
            return ret.Where(c => c.Value.Count > 0).ToDictionary(c => c.Key, c => c.Value);
        }

        private static async Task<List<string>> ReadErrors(HttpResponseMessage response)
        {
            var text = await response.Content.ReadAsStringAsync();
            var errors = new List<string>();
            try
            {
                if (Newtonsoft.Json.Linq.JObject.Parse(text)["errors"] is Newtonsoft.Json.Linq.JArray list)
                    errors.AddRange(list.Select(x => x.ToString()));
            }
            catch (JsonException) { } // ikke alle svar er JSON
            if (errors.Count == 0 && !response.IsSuccessStatusCode)
                errors.Add($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}");
            return errors;
        }

        public async Task<string> GetConfigs(string category = null)
        {
            string url = "v1/configs";
            if (category != null)
                url = url + $"/{Uri.EscapeDataString(category)}";

            HttpResponseMessage response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else
            {
                throw new Exception($"{response.RequestMessage} Error: {response.StatusCode}");
            }
        }

        public async Task<Configs> GetConfigs()
        {
            string url = "v1/configs";

            HttpResponseMessage response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var text = response.Content.ReadAsStringAsync();
                var ret = await response.Content.ReadFromJsonAsync<Configs>(); 
                return ret;
            }
            else
            {
                throw new Exception($"{response.RequestMessage} Error: {response.StatusCode}");
            }
        }
         


        /* volume control values
        Set UltiSID 1 volume

To set the volume for UltiSID 1:

PUT http://<IP>/v1/configs/Audio%20Mixer/Vol%20UltiSid%201?value=-6%20dB


Or for another level like 0 dB:

PUT http://<IP>/v1/configs/Audio%20Mixer/Vol%20UltiSid%201?value=0%20dB


Note:

If using curl it would look like:

curl -X PUT "http://<IP>/v1/configs/Audio%20Mixer/Vol%20UltiSid%201?value=-12%20dB"

Set UltiSID 2 volume

Similarly, to change UltiSID 2:

PUT http://<IP>/v1/configs/Audio%20Mixer/Vol%20UltiSid%202?value=-12%20dB


Or “Off”:

PUT http://<IP>/v1/configs/Audio%20Mixer/Vol%20UltiSid%202?value=Off
        */



        #endregion
        #region System commands
        public async Task<UltimateSystem> GetSystemInformationAsync() // Replace Product with your model class
        {
            HttpResponseMessage response = await _httpClient.GetAsync("v1/info"); // v1/system var dårlig. Replace "products" with your endpoint path
            if (response.IsSuccessStatusCode)
            {   
                return await response.Content.ReadFromJsonAsync<UltimateSystem>();
            }
            return null;
        }

        internal async Task<bool> PostUrl(string url)
        {
            HttpResponseMessage response = await _httpClient.PostAsync(url, null); // Replace "products" with your endpoint path
            return (response.IsSuccessStatusCode);
        }
         internal async Task<string> Get(string url)
        {
                
            using HttpResponseMessage response = await _httpClient.GetAsync(url);

            // Throws an exception if the status code is not a success code (200-299)
            response.EnsureSuccessStatusCode();
            var jsonResponse = await response.Content.ReadAsStringAsync();
            return (jsonResponse);
        
        }

        /// <summary>
        /// Laster og starter et program. Ultimate nullstiller C64 først.
        /// </summary>
        internal async Task RunPrg(byte[] prg)
        {
            using ByteArrayContent content = new ByteArrayContent(prg);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            using HttpResponseMessage response = await _httpClient.PostAsync("v1/runners:run_prg", content);
            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Sender et script. Hele programmer sendes samlet, det er raskere og ingen tegn kan falle ut.
        /// Resten tastes inn linje for linje.
        /// </summary>
        internal async Task SendScript(string script)
        {
            if (BasicProgram.TryCreatePrg(script, out byte[] prg))
            {
                await RunPrg(prg);
                return;
            }
            _sendingScript = true;
            try
            {
                foreach (var line in script.Split(Environment.NewLine))
                    await SendCommand(line);
            }
            finally
            {
                _sendingScript = false;
                CloseKeyboard();
            }
        }

        /// <summary>
        /// Ultimate betjener bare én tilkobling om gangen, så den må ikke stå åpen lenger enn nødvendig.
        /// </summary>
        private void CloseKeyboard()
        {
            _keyboardSocket?.Dispose();
            _keyboardSocket = null;
        }

        internal async Task<bool> SendCommand(string command)
        {  // 3. Send the keyboard commands
            string runCmd = command;
            // Ensure the data is URL-encoded
            string keyboardUrl = $"v1/machine:keyboard?data={Uri.EscapeDataString(runCmd)}";
            using var result = _noKeyboardUrl ? null : await _httpClient.PutAsync(keyboardUrl, null);

            if (result == null || !result.IsSuccessStatusCode)
            {
                _noKeyboardUrl = true; // Ikke spør på nytt for hver linje
                try
                {
                    await SendCommandAsBytes(runCmd, _clientName);
                }
                finally
                {
                    if (!_sendingScript)
                        CloseKeyboard();
                }
                return true;
            }
            else return result.IsSuccessStatusCode;
        }
        internal async Task<bool> PutUrl(string url, bool run = false)
        {
            {
                HttpResponseMessage response = await _httpClient.PutAsync(url, null); // Replace "products" with your endpoint path
                if (response.IsSuccessStatusCode)
                {
                    var text = response.Content.ReadAsStringAsync();

                    if (run)
                    {
                        Thread.Sleep(500);
                        // 3. Send the keyboard commands
                        string runCmd = "load \"*\" ,8,1 ";
                        await SendCommand(runCmd);
                        runCmd = "\rRUN";
                        await SendCommand(runCmd);
                    }

                    return response.IsSuccessStatusCode;
                }
                else
                {
                    var text = response.Content.ReadAsStringAsync();
                    return (response.IsSuccessStatusCode);
                }
            }
        }
        #endregion
        //public async Task RunLocalPrg(string ipAddress, string filePathOnUltimate)
        //{
        //    using HttpClient client = new HttpClient();

        //    // Example: 192.168.1.100
        //    string url = $"http://{ipAddress}/v1/runners:run_prg?file={Uri.EscapeDataString(filePathOnUltimate)}";

        //    HttpResponseMessage response = await client.PutAsync(url, null);
        // var msg=   response.EnsureSuccessStatusCode();
        //    if (msg.IsSuccessStatusCode) {
        //        var text = "ja"; 
        //    }
        //}

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                // free managed resources
                CloseKeyboard();
            }
            // free native resources if there are any.
        }

       
    }
}