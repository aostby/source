using Kolibri.net.C64Sorter.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Kolibri.net.C64Sorter.Controllers
{
    internal class FTPControllerC64
    {
        public static List<FtpItemDetail> GetDirectoryListing(string ftpPath, string username, string password)
        {
            List<FtpItemDetail> details = new List<FtpItemDetail>();
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpPath);
            request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
            request.Credentials = new NetworkCredential(username, password);

            try
            {
                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // Simple parsing logic (might need adjustment based on server OS)
                        // Example line: "drwxr-xr-x 2 user group 4096 Jan 1 2024 directoryName"
                        // or "-rw-r--r-- 1 user group 1024 Jan 1 2024 fileName.txt"
                        string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 8)
                        {
                            string[] itemNames = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Select((value, index) => new { value, index }).Where(i => i.index > 7).Select(i => i.value).ToArray();
                            bool isDirectory = parts[0].StartsWith("d");
                            string name = string.Join(" ", itemNames);  // parts[8];
                            if (name != "." && name != "..")
                            {
                                details.Add(new FtpItemDetail
                                {
                                    Name = name,
                                    FullPath = ftpPath.TrimEnd('/') + "/" + name,
                                    IsDirectory = isDirectory
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., connection issues, permissions)
                Console.WriteLine($"Error listing directory {ftpPath}: {ex.Message}");
            }
            return details;
        }

        public static FileInfo DownloadFileFTP(UE2LogOn logon, DirectoryInfo destinationPath, string ftpfilepath)
        {
            FileInfo ret = null;
            string inputfilepath = Path.Combine(destinationPath.FullName,  Path.GetFileName(ftpfilepath)); // @"C:\Temp\FileName.exe";
           // string ftphost = "xxx.xx.x.xxx";
            //string ftpfilepath = "/Updater/Dir1/FileName.exe";

            string ftpfullpath = "ftp://" + logon.Hostname + ftpfilepath;

            using (WebClient request = new WebClient())
            {
                request.Credentials = new NetworkCredential(logon.Username,logon.Password);
                byte[] fileData = request.DownloadData(ftpfullpath);

                using (FileStream file = File.Create(inputfilepath))
                {
                    file.Write(fileData, 0, fileData.Length);
                    file.Close();
                }
             //   MessageBox.Show("Download Complete");
                ret= new FileInfo(inputfilepath); 
            }
            return ret;
        }

        // ---- Asynkron klient, brukt av FTPClientForm ----

        private static readonly TimeSpan ResponseTimeout = TimeSpan.FromSeconds(30);

        // rettigheter, antall, eier, gruppe, størrelse, dato (Jan 01 1980 eller Jan 01 12:30), navn
        private static readonly Regex ListLine = new(
            @"^(?<type>[\-dl])\S*\s+\d+\s+\S+\s+\S+\s+(?<size>\d+)\s+(?<date>\S+\s+\d+\s+[\d:]+) (?<name>.+)$", RegexOptions.Compiled);

        // MS-DOS-format, som noen Windows-servere bruker
        private static readonly Regex DosLine = new(
            @"^(?<date>\d\d-\d\d-\d\d(?:\d\d)?\s+\d\d:\d\d(?:AM|PM)?)\s+(?:(?<type><DIR>)|(?<size>\d+))\s+(?<name>.+)$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private readonly string _root;
        private readonly NetworkCredential _credentials;

        /// <summary>Blankt brukernavn betyr anonymous, og passordet kan være blankt.</summary>
        public FTPControllerC64(string host, string? username, string? password)
        {
            host = Regex.Replace(host.Trim(), "^ftp://", string.Empty, RegexOptions.IgnoreCase).TrimEnd('/');
            if (host.Length == 0) throw new ArgumentException("Host is missing.");
            _root = $"ftp://{host}";
            _credentials = new NetworkCredential(string.IsNullOrWhiteSpace(username) ? "anonymous" : username.Trim(), password ?? string.Empty);
        }

        public static string Combine(string folder, string name) => $"{folder.TrimEnd('/')}/{name}";

        public static string Parent(string path)
        {
            path = path.TrimEnd('/');
            int slash = path.LastIndexOf('/');
            return slash <= 0 ? "/" : path[..slash];
        }

        /// <summary>Innholdet i en mappe. Kaster feil i stedet for å gi en tom liste.</summary>
        public async Task<List<FtpItemDetail>> ListAsync(string path, CancellationToken token = default)
        {
            var text = await RunAsync(path.TrimEnd('/') + "/", WebRequestMethods.Ftp.ListDirectoryDetails, token, async (request, alive) =>
            {
                using var response = await request.GetResponseAsync();
                using var reader = new StreamReader(response.GetResponseStream());
                return await reader.ReadToEndAsync();
            });

            var items = new List<FtpItemDetail>();
            foreach (var line in text.Split('\n').Select(l => l.TrimEnd('\r')))
            {
                var match = ListLine.Match(line);
                if (!match.Success) match = DosLine.Match(line);
                if (!match.Success) continue;

                string name = match.Groups["name"].Value;
                string type = match.Groups["type"].Value;
                if (type == "l") name = name.Split(" -> ")[0];
                if (name is "." or "..") continue;
                items.Add(new FtpItemDetail
                {
                    Name = name,
                    FullPath = Url(Combine(path, name)),
                    IsDirectory = type is "d" or "<DIR>",
                    Size = long.TryParse(match.Groups["size"].Value, out var size) ? size : 0,
                    Modified = match.Groups["date"].Value
                });
            }
            return items;
        }

        /// <summary>Laster ned til en midlertidig fil først, så en avbrutt overføring aldri ødelegger en fil som finnes fra før.</summary>
        public async Task DownloadAsync(string remotePath, FileInfo target, IProgress<long>? progress, CancellationToken token)
        {
            target.Directory!.Create();
            string partial = target.FullName + ".part";
            try
            {
                await RunAsync(remotePath, WebRequestMethods.Ftp.DownloadFile, token, async (request, alive) =>
                {
                    using var response = await request.GetResponseAsync();
                    using var source = response.GetResponseStream();
                    using var file = File.Create(partial);
                    await CopyAsync(source, file, progress, alive, token);
                    return true;
                });
                File.Move(partial, target.FullName, true);
            }
            catch
            {
                try { File.Delete(partial); } catch (IOException) { }
                throw;
            }
        }

        public Task UploadAsync(FileInfo source, string remotePath, IProgress<long>? progress, CancellationToken token) =>
            RunAsync(remotePath, WebRequestMethods.Ftp.UploadFile, token, async (request, alive) =>
            {
                using var file = source.OpenRead();
                request.ContentLength = file.Length;
                using (var target = await request.GetRequestStreamAsync())
                    await CopyAsync(file, target, progress, alive, token);
                using var response = await request.GetResponseAsync();
                return true;
            });

        public Task CreateDirectoryAsync(string path, CancellationToken token = default) =>
            SendAsync(path, WebRequestMethods.Ftp.MakeDirectory, token);

        public Task RenameAsync(string path, string newName, CancellationToken token = default) =>
            SendAsync(path, WebRequestMethods.Ftp.Rename, token, newName);

        /// <summary>Sletter en fil, eller en mappe med alt som ligger i den.</summary>
        public async Task DeleteAsync(string path, bool isDirectory, CancellationToken token = default)
        {
            if (isDirectory)
                foreach (var item in await ListAsync(path, token))
                    await DeleteAsync(Combine(path, item.Name), item.IsDirectory, token);
            await SendAsync(path, isDirectory ? WebRequestMethods.Ftp.RemoveDirectory : WebRequestMethods.Ftp.DeleteFile, token);
        }

        private Task SendAsync(string path, string method, CancellationToken token, string? renameTo = null) =>
            RunAsync(path, method, token, async (request, alive) =>
            {
                if (renameTo != null) request.RenameTo = renameTo;
                using var response = await request.GetResponseAsync();
                return true;
            });

        // Tegn som # og % i filnavn må kodes, ellers tolkes de som en del av adressen
        private string Url(string path) =>
            _root + "/" + string.Join('/', path.TrimStart('/').Split('/').Select(Uri.EscapeDataString));

        private static async Task CopyAsync(Stream source, Stream target, IProgress<long>? progress, Action alive, CancellationToken token)
        {
            var buffer = new byte[32 * 1024];
            long total = 0;
            int read;
            while ((read = await source.ReadAsync(buffer, token)) > 0)
            {
                await target.WriteAsync(buffer.AsMemory(0, read), token);
                alive();
                progress?.Report(total += read);
            }
        }

        /// <summary>Kjører en kommando, og avbryter den ved Cancel eller når serveren har vært stille for lenge.</summary>
        private async Task<T> RunAsync<T>(string path, string method, CancellationToken token, Func<FtpWebRequest, Action, Task<T>> work)
        {
            token.ThrowIfCancellationRequested();
#pragma warning disable SYSLIB0014 // Samme FTP-klasse som resten av programmet
            var request = (FtpWebRequest)WebRequest.Create(Url(path));
#pragma warning restore SYSLIB0014
            request.Method = method;
            request.Credentials = _credentials;

            using var silence = new CancellationTokenSource(ResponseTimeout);
            using var stop = CancellationTokenSource.CreateLinkedTokenSource(token, silence.Token);
            using var abort = stop.Token.Register(request.Abort);
            try
            {
                return await Task.Run(() => work(request, () => silence.CancelAfter(ResponseTimeout)), CancellationToken.None);
            }
            catch (Exception ex) when (stop.IsCancellationRequested)
            {
                token.ThrowIfCancellationRequested();
                throw new TimeoutException($"No answer from {_root}.", ex);
            }
            catch (WebException ex) when (ex.Response is FtpWebResponse { StatusDescription: { Length: > 0 } reason })
            {
                throw new IOException($"{path}: {reason.Trim()}", ex);
            }
        }
    }
}
