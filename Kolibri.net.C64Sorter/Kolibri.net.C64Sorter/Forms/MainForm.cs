using FastColoredTextBoxNS;
using File_Organizer;
using Kolibri.net.C64Sorter.Controllers;
using Kolibri.net.C64Sorter.Entities;
using Kolibri.net.C64Sorter.Forms;
using Kolibri.net.Common.FormUtilities.Forms;
using Kolibri.net.Common.Images;
using Kolibri.net.Common.Utilities;
using Kolibri.net.Common.Utilities.Extensions;
using Newtonsoft.Json;
using System.Data;
using System.Net;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Kolibri.net.C64Sorter
{
    public partial class MainForm : Form
    {
        private UE2LogOn _ue2logon = new UE2LogOn();
        private DirectoryInfo _sSelectedFolder = new DirectoryInfo(Application.StartupPath);
        private string _searchText = string.Empty;
        private Controllers.UltmateEliteClient _client = null;
        private Form? _linksForm = null;

        public MainForm()
        {
            InitializeComponent();
            Init();
        }
        private async Task Init()
        {
            this.KeyPreview = true; // This makes the form receive key events first.

            try { _ue2logon = JsonConvert.DeserializeObject<UE2LogOn>(File.ReadAllText(UltmateEliteClient.AppsettingsPath.FullName)); } catch (Exception) { }
            if (string.IsNullOrWhiteSpace(_ue2logon.Hostname))
            {
                SetStatusLabel($"NB! - no IP or Hostname for the Ultimate Elite II is set! Please fill it in in the {fileToolStripMenuItem.Text} menu.");
            }
            else
            {
                try
                {
                    _client = new UltmateEliteClient(_ue2logon.Hostname);
                    var sysInfo = await _client.GetSystemInformationAsync();
                    SetStatusLabel($"{sysInfo.Product} - Host: {sysInfo.Hostname}, Firmware version: {sysInfo.FirmwareVersion}");
                }
                catch (AggregateException aex)
                {
                    MessageBox.Show(aex.Message, aex.GetType().Name);
                    SetStatusLabel($"Getting SystemInformation failed: {aex.Message}");
                }
                catch (Exception ex)
                {
                    SetStatusLabel($"SystemInformation failed: {ex.Message}");
                }
            }

            this.AllowDrop = true;
            this.Text = $" {Assembly.GetExecutingAssembly().GetName().Name} ({_ue2logon.Hostname})";
            try
            {
                this.Text += $" Version: {Assembly.GetExecutingAssembly()?
                                 .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
                                 .InformationalVersion.Substring(0, 5)}";

            }
            catch (Exception) { }

            try
            {
                LinksFile.EnsureExists();
            }
            catch (Exception ex) { SetStatusLabel($"Could not create {LinksFile.FilePath}: {ex.Message}"); }

            try
            {
                ScriptFiles.EnsureExists();
            }
            catch (Exception ex) { SetStatusLabel($"Could not create the scripts in {ScriptFiles.FolderPath}: {ex.Message}"); }
            InitScriptsMenu();

            try
            {
                InitToolsMenu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetType().Name, ex.Message);
            }



        }

        private void InitToolsMenu()
        {
            if (toolStripMenuItemTools.HasDropDownItems)
                toolStripMenuItemTools.DropDownItems.Clear();
            List<FileItemDetail> items = new List<FileItemDetail>();
            try
            {
                ToolsFile.EnsureExists();
                items = ToolsFile.Load();
            }
            catch (Exception ex) { SetStatusLabel($"Could not read {ToolsFile.FilePath}: {ex.Message}"); }

            foreach (var item in items)
            {
                if (File.Exists($"{item.FullPath}"))
                {
                    try
                    {
                        item.Icon = Icons.ExtractAssociatedIcon(item.FullPath).ToBitmap();
                    }
                    catch (Exception)
                    {
                        item.Icon = Icons.GetMessageBoxIcon(MessageBoxIcon.Warning).ToBitmap();// SystemIcons.Error.ToBitmap();  
                    }
                }
                else
                {
                    item.Icon = SystemIcons.Warning.ToBitmap();
                }
                ToolStripMenuItem tmi = new ToolStripMenuItem()
                {
                    ToolTipText = $"{item.Description}",
                    Image = item.Icon ?? null,
                    BackColor = File.Exists(item.FullPath) ? Color.White : Color.LightSalmon,
                    Text = item.Name,
                    Tag = item.FullPath
                };
                tmi.Tag = item;
                tmi.Click += toolsMenuItem_Click;
                toolStripMenuItemTools.DropDownItems.Add(tmi);
            }

            if (toolStripMenuItemTools.HasDropDownItems)
                toolStripMenuItemTools.DropDownItems.Add(new ToolStripSeparator());
            toolStripMenuItemTools.DropDownItems.Add("Edit tools...", null, editToolsMenuItem_Click);
        }

        private void editToolsMenuItem_Click(object? sender, EventArgs e)
        {
            try
            {
                if (ActivateExisting<EditTools>())
                    return;

                var form = new EditTools();
                form.MdiParent = this;
                form.Saved += (s, args) => InitToolsMenu();
                form.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
        }

        /// <summary>
        /// Henter frem vinduet hvis det alt er åpent. To redigeringsvinduer kunne overskrevet hverandres endringer.
        /// </summary>
        private bool ActivateExisting<T>() where T : Form
        {
            var form = MdiChildren.OfType<T>().FirstOrDefault();
            if (form == null)
                return false;

            if (form.WindowState == FormWindowState.Minimized)
                form.WindowState = FormWindowState.Normal;
            form.Activate();
            return true;
        }

        public void SetStatusLabel(string statusText)
        {
            try { toolStripStatusLabelStatus.Text = statusText; }
            catch (Exception) { }
        }

        private void organizeFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Form newMDIChild = null;
                if (sender.Equals(singleFileCategorizerToolStripMenuItem))
                {
                    newMDIChild = new FileOrganizer();
                }
                else if (sender.Equals(extensionOrganizerToolStripMenuItem))
                {
                    newMDIChild = new ExtensionOrganizer();
                }
                else if (sender.Equals(amigaZIPArchivesSorterToolStripMenuItem))
                {
                    newMDIChild = new AmigaExtensionOrganizer();
                }
                newMDIChild.MdiParent = this;
                newMDIChild.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
        }


        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception)
            {

            }

            Application.Exit();
        }

        private void windowsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                if (sender.Equals(closeAllToolStripMenuItem)) { foreach (Form frm in this.MdiChildren) { frm.Dispose(); return; } }
                else if (sender.Equals(cascadeWindowsToolStripMenuItem)) { this.LayoutMdi(System.Windows.Forms.MdiLayout.Cascade); }
                else if (sender.Equals(tileVerticalToolStripMenuItem)) { this.LayoutMdi(System.Windows.Forms.MdiLayout.TileVertical); }
                else if (sender.Equals(tileHorizontalToolStripMenuItem)) { this.LayoutMdi(System.Windows.Forms.MdiLayout.TileHorizontal); }
                else if (sender.Equals(arrangeIconsToolStripMenuItem)) { this.LayoutMdi(System.Windows.Forms.MdiLayout.ArrangeIcons); }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
        }

        private void toolStripMenuItemRemoveEmptyDirs_Click(object sender, EventArgs e)
        {
            try
            {
                DirectoryInfo folder = FileUtilities.LetOppMappe(null, "Let opp mappen med tomme undermapper");
                if (folder != null && folder.Exists)
                {
                    SetStatusLabel($"Starting recursive removal of empty directories from ...\\{folder.Name}");
                    Kolibri.net.Common.Utilities.FileUtilities.DeleteEmptyDirs(folder);
                    SetStatusLabel($"Operation complete. Name: \\{folder.Name}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
                SetStatusLabel($"Exception occured when trying to remove directories from folder.");
            }
        }

        private void d64FoldersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog fbd = new FolderBrowserDialog();
                fbd.Description = $"Look up folder with with files in it";

                if (fbd.ShowDialog() == DialogResult.OK)
                {

                    _sSelectedFolder = new DirectoryInfo(fbd.SelectedPath);
                    D64ImagesController ctrl = new D64ImagesController(new DirectoryInfo(_sSelectedFolder.FullName));
                    var jall = ctrl.GetDiskInfos();
                    FileUtilities.OpenFolderHighlightFile(jall);
                }
                else throw new FileNotFoundException("file wasnt found");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
        }

        private void PrintFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string filetype = ".png";

            try
            {
                if (sender == null)
                {
                    _sSelectedFolder = new DirectoryInfo(_ue2logon.LocalPrintPath);
                }
                else
                {
                    FolderBrowserDialog fbd = new FolderBrowserDialog();
                    fbd.Description = $"Look up folder with with files in it";

                    if (fbd.ShowDialog() == DialogResult.OK)
                    {
                        _sSelectedFolder = new DirectoryInfo(fbd.SelectedPath);
                    }

                }

                if (sender != null) { filetype = $"{(sender as ToolStripMenuItem).Tag}"; }
                if (sender == null || sender.Equals(rtfStripMenuItem))
                {
                    var ret = CreateRTF(_sSelectedFolder, filetype);
                    if (ret != null) FileUtilities.Start(ret);
                }
                else if (sender != null)
                {
                    PrintImages(filetype);
                }
                else throw new FileNotFoundException("file wasnt found");


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
            SetStatusLabel($"Printing completed.");
        }

        /// <summary>Leser teksten i én eller flere PNG-utskrifter, og lagrer den som én tekstfil i samme mappe.</summary>
        private async void txtStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Select one or more PNG files to read text from",
                Filter = "PNG files (*.png)|*.png",
                Multiselect = true
            };
            if (Directory.Exists(_ue2logon.LocalPrintPath)) ofd.InitialDirectory = _ue2logon.LocalPrintPath;
            if (ofd.ShowDialog() != DialogResult.OK) return;

            txtStripMenuItem.Enabled = false;
            try
            {
                var files = ofd.FileNames.Select(f => new FileInfo(f)).OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase).ToList();
                _sSelectedFolder = files[0].Directory!;

                var progress = new Progress<string>(SetStatusLabel);
                string text = await Task.Run(() => PrintOcrController.ReadText(files, ((IProgress<string>)progress).Report));

                var target = new FileInfo(Path.Combine(_sSelectedFolder.FullName, $"TXT_{DateTime.Now:yyyy-MM-dd_HHmmss}.txt"));
                await File.WriteAllTextAsync(target.FullName, text, new UTF8Encoding(true));
                FileUtilities.Start(target);
                SetStatusLabel($"Text saved to {target.FullName}");
            }
            catch (Exception error)
            {
                var ex = (error is AggregateException all ? all.Flatten().InnerExceptions[0] : error).GetBaseException();
                SetStatusLabel($"Reading text failed: {ex.Message}");
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
            finally { txtStripMenuItem.Enabled = true; }
        }

        /// <summary>Åpner et diskbilde og viser geoWrite-dokumentene på det.</summary>
        private void geosStripMenuItem_Click(object? sender, EventArgs e)
        {
            try
            {
                using var ofd = new OpenFileDialog { Title = "Select a GEOS disk image", Filter = "Disk images (*.d64;*.d71;*.d81)|*.d64;*.d71;*.d81" };
                if (Directory.Exists(_ue2logon.LocalPrintPath)) ofd.InitialDirectory = _ue2logon.LocalPrintPath;
                if (ofd.ShowDialog() != DialogResult.OK) return;

                var file = new FileInfo(ofd.FileName);
                new GeosDocumentForm(file, file.Directory!) { MdiParent = this }.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
                SetStatusLabel($"GEOS: {ex.Message}");
            }
        }

        private void PrintImages(string filetype)
        {
            var list = _sSelectedFolder.GetFiles($"*.{filetype}", SearchOption.TopDirectoryOnly);

            var infos = list.Where(file => file.Extension.Contains(filetype, StringComparison.OrdinalIgnoreCase)).ToList();
            SetStatusLabel($"Printing {_sSelectedFolder.Name}");
            if (infos.Count >= 1)
            {
                PrinterController.PrintImage(infos);
            }
            else SetStatusLabel($"No files found ({filetype}).");
        }

        private FileInfo CreateRTF(DirectoryInfo source, string fileext = "PNG")
        {
            FileInfo ret = null;
            try
            {

                if (string.IsNullOrEmpty(fileext)) fileext = "PNG";
                string folder = source.FullName;
                var files = Directory.GetFiles(folder, $"*.{fileext.TrimStart('.')}");
                if (files is null || files.Length <= 0)
                { throw new FileNotFoundException($"No {fileext} files found in {folder}"); }

                ret = new FileInfo($@"{Path.Combine(source.FullName)}\{fileext}_{FileUtilities.SafeFileName(DateTime.Now.ToString("G"))}.rtf");

                var rtf = new StringBuilder();
                rtf.Append(@"{\rtf1\ansi\deff0");

                foreach (var file in files)
                {
                    byte[] imgBytes = File.ReadAllBytes(file);
                    string hex = BitConverter.ToString(imgBytes).Replace("-", "");

                    using (Image img = Image.FromFile(file))
                    {
                        float dpiX = img.HorizontalResolution;
                        float dpiY = img.VerticalResolution;

                        int widthPx = img.Width;
                        int heightPx = img.Height;

                        // Convert pixels → twips (1 inch = 1440 twips)
                        int widthTwips = (int)((widthPx / dpiX) * 1440);
                        int heightTwips = (int)((heightPx / dpiY) * 1440);

                        // A4 page size in twips (minus margins if needed)
                        int maxWidth = 12240;
                        int maxHeight = 15840;

                        float scale = Math.Min((float)maxWidth / widthTwips,
                                               (float)maxHeight / heightTwips);

                        int finalW = (int)(widthTwips * scale);
                        int finalH = (int)(heightTwips * scale);

                        rtf.Append(@"{\pard\qc");
                        rtf.Append(@"{\pict\pngblip");
                        rtf.Append($@"\picwgoal{finalW}\pichgoal{finalH} ");
                        rtf.Append(hex);
                        rtf.Append("}");
                        rtf.Append(@"\par}");
                        rtf.Append(@"\page");
                    }
                }

                rtf.Append("}");

                File.WriteAllText(ret.FullName, rtf.ToString());
                FileUtilities.OpenFolderHighlightFile(ret);
                SetStatusLabel($"Printing completed.");
                return ret;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
            return ret;

        }




        private void toolStripMenuItemFTP_Click(object sender, EventArgs e)
        {
            try
            {
                Form newMDIChild = null;

                if (sender.Equals(toolStripMenuItemFTPClient))
                {
                    //newMDIChild = new frmFTP(_ue2logon.Hostname, _ue2logon.Username, _ue2logon.Password);
                    var json = Path.Combine(UltmateEliteClient.ResourcesPath.FullName, $"tools.json");
                    if (File.Exists(json))
                    {
                        dynamic data = JsonConvert.DeserializeObject<dynamic>(File.ReadAllText(json));

                        foreach (var item in data)
                        {
                            FileInfo info = new FileInfo($"{item.FullPath}");
                            if (info.Exists && (info.Name.EndsWith("filezilla.exe") || info.Name.Contains("FTP")))
                            {
                                FileUtilities.Start(info);
                                SetStatusLabel($"Staring FTP: {info.Name}");
                                return;
                            }
                        }
                    }
                }
                else if (sender.Equals(toolStripMenuItemFTPClientLocal))
                {
                    newMDIChild = new FTPClientForm(_ue2logon);
                }
                else if (sender.Equals(toolStripMenuItemFTPTreeView))
                {
                    newMDIChild = new FTPTreeviewForm(_ue2logon);
                }
                newMDIChild.MdiParent = this;
                newMDIChild.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
                SetStatusLabel($"FTP: {ex.Message}");
            }
        }

        private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        {

            object displayChoice = null;
            try
            {
                FolderBrowserDialog fbd = new FolderBrowserDialog();
                if (_sSelectedFolder != null && _sSelectedFolder.Exists)
                {
                    fbd.InitialDirectory = _sSelectedFolder.FullName;
                }
                fbd.UseDescriptionForTitle = true;
                fbd.Description = $"Look up folder with with .d64 files with whilename to search for.";

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    _sSelectedFolder = new DirectoryInfo(fbd.SelectedPath);
                    D64ImagesController ctrl = new D64ImagesController(new DirectoryInfo(_sSelectedFolder.FullName));

                    var choice = InputDialogs.InputBox("Part of filename to search for", "Please input a search string", ref _searchText);
                    if (choice == DialogResult.Cancel) return;
                    Cursor.Current = Cursors.WaitCursor;
                    var result = ctrl.GetSearchResults(_searchText);
                    Cursor.Current = Cursors.Default;
                    DataSet ds = DataSetUtilities.CSVToDataSet(result, ",", true);
                    DataTable table = ds.Tables[0];
                    table.TableName = FileUtilities.SafeFileName(_searchText);
                    // Convert the DataTable to an EnumerableRowCollection, select the column values, and get distinct ones
                    IEnumerable<string> distinctValues = table.AsEnumerable()
                                                             .Select(row => row.Field<string>(table.Columns[0].ColumnName)) // Use Field<T> for type safety and handling nulls
                                                             .Distinct();


                    choice = InputDialogs.ChooseListBox($"Choose action for {table.TableName}", "Please choose how to present the result",
                                      new List<string>() { "1 - Just show me the CSV file",
                                             "2 - Table with result, so I can sort and such, with the possibility to 'SAVE as...' ( CTRL+s )  ",
                                             $"3 - Open each {distinctValues.Count()} .d64 file with whatever my OS says is the program for those extensions. (result has rowcount: {table.Rows.Count})" },
                                      ref displayChoice, false);
                    if (choice == DialogResult.Cancel) return;


                    switch (((displayChoice as ListViewItem).Text.ToString())[0])
                    {
                        case '1': FileUtilities.OpenFolderHighlightFile(result); break;
                        case '2': OutputDialogs.ShowDataTableDialog(table.TableName, table, this.Size); break;
                        case '3':

                            foreach (var item in distinctValues)
                            {
                                FileUtilities.Start(new FileInfo(item.Trim('"')));
                                Thread.Sleep(500);
                            }
                            break;
                        default:
                            OutputDialogs.ShowDataTableDialog(table.TableName, table, this.Size);
                            break;
                    }

                }
                else throw new FileNotFoundException("file wasnt found");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
        }


        private async void toolsMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var info = new FileInfo(((sender as ToolStripMenuItem).Tag as FileItemDetail).FullPath);
                FileUtilities.Start(info);

            }
            catch (Exception ex)
            {
                SetStatusLabel(ex.Message);
            }

        }

        private async void mountersMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_ue2logon.Hostname)) { toolStripMenuItemHostname_Click(null, null); return; }

                var text = ((sender as ToolStripMenuItem).Text.Replace("or", " ").Replace(",", " ").Split(" ")).ToArray().Where(s => !string.IsNullOrEmpty(s)).ToArray();
                string filter = FileUtilities.GetFileDialogFilter(text, true);

                FileInfo fbd = FileUtilities.LetOppFil(_sSelectedFolder, $"{text} file to search for ", filter = filter);
                if (fbd != null && fbd.Exists
                          && fbd.Name.Contains(".D64", StringComparison.OrdinalIgnoreCase)
                          || fbd.Name.Contains(".G64", StringComparison.OrdinalIgnoreCase)
                          || fbd.Name.Contains(".D81", StringComparison.OrdinalIgnoreCase)
                          || fbd.Name.Contains(".D71", StringComparison.OrdinalIgnoreCase)
                          || fbd.Name.Contains(".G71", StringComparison.OrdinalIgnoreCase)
                          )
                {
                    SetStatusLabel($"Mounting {fbd.Name} remotely to {_ue2logon.Hostname}");
                    var existing = _client.FtpUpload(_ue2logon.Hostname, fbd.FullName);
                    if (fbd.Extension.Substring(fbd.Extension.Length - 2, 2).ToInt32() > 41)
                    { Thread.Sleep(1000); }
                    _client.MountAndRunExistingTempFile(_ue2logon.Hostname, Path.GetFileName(fbd.Name), false);
                    SetStatusLabel($"Mounting {fbd.Name} remotely to {existing}");
                }
                else SetStatusLabel($"Wrong filetype: {fbd.Name} - not a {string.Join(" or ", text)}");
            }
            catch (HttpRequestException hex)
            {
                MessageBox.Show(hex.Message, hex.GetType().Name);
                SetStatusLabel($"Mounting failed: {hex.Message}");
            }
            catch (AggregateException aex)
            {
                MessageBox.Show(aex.Message, aex.GetType().Name);
                SetStatusLabel($"Mounting failed: {aex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
                SetStatusLabel($"Mounting failed: {ex.Message}");
            }
        }
        private async void runnersMenuItem_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(_ue2logon.Hostname)) { toolStripMenuItemHostname_Click(null, null); return; }
            try
            {
                ToolStripMenuItem item = sender as ToolStripMenuItem;
                //  Controllers.UltmateEliteClient client = new UltmateEliteClient(_hostname.Hostname);
                var text = ((sender as ToolStripMenuItem).Text.Replace("or", " ").Replace(",", " ").Split(" ")).ToArray().Where(s => !string.IsNullOrEmpty(s)).ToArray();
                string filter = FileUtilities.GetFileDialogFilter(text, true);

                if (sender.Equals(allFilesToolStripMenuItem))
                {
                    filter = FileUtilities.GetFileDialogFilter(new List<string>() { "*.*" }.ToArray(), true);
                }


                FileInfo fbd = FileUtilities.LetOppFil(_sSelectedFolder, $"{item.Text} file to search for ", filter = filter);
                if (fbd != null && fbd.Exists)
                {
                    if (fbd.Exists && (fbd.Name.Contains(".PRG", StringComparison.OrdinalIgnoreCase) || fbd.Name.Contains(".CRT", StringComparison.OrdinalIgnoreCase)))
                    {
                        SetStatusLabel($"Mounting {fbd.Name} remotely to {_ue2logon}");
                        _client.UploadAndRunPrgOrCrt(_ue2logon.Hostname, new FileInfo(fbd.FullName));

                    }
                    else if (fbd.Exists && (fbd.Name.Contains(".CFG", StringComparison.OrdinalIgnoreCase)))
                    {
                        await UploadCfgFile(fbd.FullName);
                    }

                    else if (fbd.Exists && fbd.Name.Contains(".D64", StringComparison.OrdinalIgnoreCase)
                        || fbd.Name.Contains(".G64", StringComparison.OrdinalIgnoreCase)
                        || fbd.Name.Contains(".D81", StringComparison.OrdinalIgnoreCase)
                        || fbd.Name.Contains(".D71", StringComparison.OrdinalIgnoreCase)
                        || fbd.Name.Contains(".G71", StringComparison.OrdinalIgnoreCase)
                        )
                    {
                        SetStatusLabel($"Mounting {fbd.Name} remotely to {_ue2logon.Hostname}");
                        var existing = _client.FtpUpload(_ue2logon.Hostname, fbd.FullName);
                        if (fbd.Extension.Substring(fbd.Extension.Length - 2, 2).ToInt32() > 41)
                        { await _client.MachineReset(); Thread.Sleep(3500); }
                        _client.MountAndRunExistingTempFile(_ue2logon.Hostname, Path.GetFileName(fbd.Name));
                        SetStatusLabel($"Mounting {fbd.Name} remotely to {existing}");
                    }
                    else if (fbd.Exists && fbd.Name.Contains(".SID", StringComparison.OrdinalIgnoreCase)
                        || fbd.Name.Contains(".MOD", StringComparison.OrdinalIgnoreCase)
                        )
                    {
                        SetStatusLabel($"Mounting {fbd.Name} remotely to {_ue2logon.Hostname}");
                        var existing = _client.FtpUpload(_ue2logon.Hostname, fbd.FullName);
                        _client.UploadAndRunPrgOrCrt(_ue2logon.Hostname, fbd);
                        SetStatusLabel($"Mounting {fbd.Name} remotely to {existing}");
                    }
                    else { throw new Exception($"{fbd.Extension.ToUpper()} files not supported!"); }
                }
            }
            catch (HttpRequestException hex)
            {
                MessageBox.Show(hex.Message, hex.GetType().Name);
                SetStatusLabel($"Mounting failed: {hex.Message}");
            }
            catch (AggregateException aex)
            {
                MessageBox.Show(aex.Message, aex.GetType().Name);
                SetStatusLabel($"Mounting failed: {aex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
                SetStatusLabel($"Mounting failed: {ex.Message}");
            }
        }






        private void toolStripMenuItemHostname_Click(object sender, EventArgs e)
        {
            string filename = UltmateEliteClient.AppsettingsPath.FullName;
            if(!UltmateEliteClient.AppsettingsPath.Directory.Exists) UltmateEliteClient.AppsettingsPath.Directory.Create();

            try
            {
                UE2LogOn logon = GetLogonSettings(filename);
                string hostname = logon.Hostname, username = logon.Username, password = logon.Password;


                var choice = InputDialogs.InputBox("IP or HostName", "Please input a value", ref hostname);
                if (choice == DialogResult.OK)
                {
                    var res = InputDialogs.PasswordDialog("Set username / password (blank if none)", "Leave blank for anonymous", ref username, ref password);
                    if (res == DialogResult.OK)
                    {
                        logon.Username = username;
                        logon.Password = password;
                        logon.Hostname = hostname;
                        _ue2logon = logon;
                        File.WriteAllText(filename, logon.JsonSerializeObject());

                        SetStatusLabel($"IP or Hostname for the Ultimate Elite II is set! {_ue2logon.Hostname}.");
                        Init();
                    }
                    else { SetStatusLabel($"No changes to config for {_ue2logon.Hostname}."); }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
        }

        private UE2LogOn GetLogonSettings(string filename)
        {
            UE2LogOn logon = new UE2LogOn();
            string hostname = _ue2logon.Hostname;
            string username = _ue2logon.Username;
            string password = _ue2logon.Password;
            try
            {

                logon = JsonConvert.DeserializeObject<UE2LogOn>(File.ReadAllText(filename));
            }
            catch (Exception) { }
            return logon;
        }

        private async void aboutC64SorterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Form form = new net.Common.FormUtilities.Forms.WebBrowserForm("https://www.problembar.net/uranus/BeerXML/uploads/APPS/Kolibri.net.C64Sorter_UserManual.pdf");
                form.MdiParent = this;
                form.Show();

                //   Controllers.UltmateEliteClient client = new UltmateEliteClient(_hostname.Hostname);
                var version = "1.0.0.0";// await _client.GetVersionAsync().ToString();

                try
                {
                    version = Assembly.GetExecutingAssembly()?
                                      .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
                                      .InformationalVersion.Substring(0, 5).ToString();
                }
                catch (Exception)
                { }


                string text = $"Version: {version} - {GetIPv4AddressForInterface("en0")}";

                SplashScreen.Splash(text, 2000, this.Icon.ToBitmap());



            }
            catch (Exception ex)
            {

                SplashScreen.Splash("PCUtil for the Commodore Ultimate Elite II", 4000, this.Icon.ToBitmap());
                SetStatusLabel(ex.Message);
            }

        }

        private void browseLocalFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {if (!Directory.Exists(Controllers.UltmateEliteClient.ResourcesPath.FullName)) Directory.CreateDirectory(Controllers.UltmateEliteClient.ResourcesPath.FullName);
                if (sender.Equals(toolStripMenuItemOpenResoursesfolder))
                { FileUtilities.OpenWindowsExplorer(Controllers.UltmateEliteClient.ResourcesPath.FullName); }
                else
                {
                    FileUtilities.OpenWindowsExplorer(_sSelectedFolder == null ? null : _sSelectedFolder.FullName);
                }
            }
            catch (Exception ex)
            {
                SetStatusLabel(ex.Message);
            }
        }

        private void machineToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                //   Controllers.UltmateEliteClient client = new UltmateEliteClient(_hostname.Hostname);
                if (sender.Equals(resetToolStripMenuItem))
                { _client.MachineReset(); }
                else if (sender.Equals(rebootToolStripMenuItem))
                    _client.MachineReboot();

                else if (sender.Equals(pauseToolStripMenuItem))
                    _client.MachinePause();
                else if (sender.Equals(resumeToolStripMenuItem))
                    _client.MachineResume();
                else if (sender.Equals(powerOffToolStripMenuItem))
                    _client.MachinePowerOff();
                else if (sender.Equals(ue2MenutoolStripMenuItem))
                    _client.MachineMenu();
            }
            catch (Exception ex)
            {
                SetStatusLabel(ex.Message);
            }
        }

        public string? GetIPv4AddressForInterface(string interfaceName)
        {
            try
            {
                var networkInterface = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(ni => ni.Name == interfaceName);

                if (networkInterface == null)
                {
                    Console.WriteLine($"No network interface found with name: {interfaceName}");
                    return null;
                }

                var ipProperties = networkInterface.GetIPProperties();
                var ipv4Address = ipProperties.UnicastAddresses
                    .FirstOrDefault(ua => ua.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);

                return ipv4Address?.Address.ToString();
            }
            catch (Exception ex)
            {
                SetStatusLabel(ex.Message);
            }
            return string.Empty;
        }

        private void linksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Menyen lukkes ikke av seg selv når punktet har et underpunkt
            aboutToolStripMenuItem.HideDropDown();
            ShowLinks();
        }

        private void ShowLinks()
        {
            try
            {
                LinksFile.EnsureExists();
                _linksForm = new Kolibri.net.Common.FormUtilities.Forms.RSSForm(LinksFile.FilePath);
                _linksForm.MdiParent = this;
                _linksForm.Show();
            }
            catch (Exception ex)
            {
                SetStatusLabel(ex.Message);
            }
        }

        private void editLinksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (ActivateExisting<EditLinks>())
                    return;

                LinksFile.EnsureExists();
                var form = new EditLinks();
                form.MdiParent = this;
                form.Saved += (s, args) =>
                {
                    // Er Links-vinduet åpent, åpnes det på nytt med de nye lenkene
                    if (_linksForm != null && !_linksForm.IsDisposed)
                    {
                        _linksForm.Close();
                        ShowLinks();
                    }
                };
                form.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
        }

        private async void ConfigurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //     Controllers.UltmateEliteClient client = new UltmateEliteClient(_hostname.Hostname);
                if (sender.Equals(volumeToolStripMenuItem))
                {
                    Form form = new Forms.VolumeControlForm(_client);
                    form.MdiParent = this;
                    form.Show();
                }
                else if (sender.Equals(configsToolStripMenuItem))
                {
                    Form form = new Forms.ConfigsTreeviewForm(_ue2logon);
                    form.MdiParent = this;
                    form.Show();
                }
                else if (sender.Equals(videostreamToolStripMenuItem))
                {
                    Form form = new Forms.VideoStreamForm(_ue2logon);
                    form.MdiParent = this;
                    form.Show();
                }
                else if (sender.Equals(displayCfgFilesToolStripMenuItem) || sender.Equals(uploadLocalCfgFileToolStripMenuItem))
                {
                    string filter = FileUtilities.GetFileDialogFilter(new List<string>() { "cfg" }.ToArray(), true);
                    FileInfo fileInfo = FileUtilities.LetOppFil(title: "Let opp mappen med cfg fil i", filter: filter);
                    if (fileInfo != null && fileInfo.Exists && sender.Equals(displayCfgFilesToolStripMenuItem))
                    {
                        Form form = Common.FormUtilities.Controller.OutputFormController.RichTexBoxForm(fileInfo.Name, "",
                            //FastColoredTextBoxNS.Language.PHP,
                            //FastColoredTextBoxNS.Language.Lua,
                            FastColoredTextBoxNS.Language.Custom,
                            new Size(600, 300));

                        var fctb = form.Controls.Find("dgv", false).FirstOrDefault() as FastColoredTextBoxNS.FastColoredTextBox;
                        fctb.TextChanged += (s, e) =>
                        {
                            HighlightIni(fctb);
                        };

                        form.MdiParent = this;
                        form.Show();
                        fctb.Text = FileUtilities.ReadTextFile(fileInfo.FullName);
                    }
                    else if (sender.Equals(uploadLocalCfgFileToolStripMenuItem))
                    {
                        if (fileInfo != null && fileInfo.Exists)
                            await UploadCfgFile(fileInfo.FullName);
                    }
                }
            }
            catch (Exception ex)
            {
                SetStatusLabel(ex.Message);
            }
        }

        /// <summary>
        /// Tar i bruk en cfg-fil på C64, og spør om den også skal lagres til flash.
        /// </summary>
        private async Task UploadCfgFile(string fileName)
        {
            if (_client == null) { SetStatusLabel("No IP or Hostname for the Ultimate is set"); return; }
            var name = Path.GetFileName(fileName);
            var (sent, problems) = await _client.UploadCfg(fileName, SetStatusLabel);
            var details = string.Join(Environment.NewLine, problems.Take(20));
            if (sent == 0)
            {
                SetStatusLabel($"{name} was not uploaded");
                MessageBox.Show(this, details, $"Upload {name}", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SetStatusLabel($"{name}: {sent} categories uploaded, {problems.Count} problem(s)");
            var question = "The config is now active on the C64, but is lost at the next restart unless it is saved to flash.\r\n\r\nSave it to flash?";
            if (problems.Count > 0)
                question = $"Some settings were not accepted:\r\n{details}\r\n\r\n{question}";
            var icon = problems.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Question;
            if (MessageBox.Show(this, question, $"Upload {name}", MessageBoxButtons.YesNo, icon) != DialogResult.Yes)
            {
                SetStatusLabel($"{name} is active, but not saved to flash");
                return;
            }

            try
            {
                await _client.SaveConfigToFlash();
                SetStatusLabel($"{name} uploaded and saved to flash");
            }
            catch (Exception ex)
            {
                SetStatusLabel("Config was NOT saved to flash");
                MessageBox.Show(this, $"The config was not saved to flash.\r\n\r\n{ex.Message}", $"Upload {name}", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        Style sectionStyle = new TextStyle(Brushes.DarkBlue, null, FontStyle.Bold);
        Style keyStyle = new TextStyle(Brushes.Brown, null, FontStyle.Regular);
        Style valueStyle = new TextStyle(Brushes.DarkOliveGreen, null, FontStyle.Regular);
        Style commentStyle = new TextStyle(Brushes.Green, null, FontStyle.Italic);
        private void HighlightIni(FastColoredTextBoxNS.FastColoredTextBox tb)
        {
            //tb.ClearStyle( (sectionStyle, keyStyle, valueStyle, commentStyle);

            // Sections [Section]
            tb.Range.SetStyle(sectionStyle, @"^\s*\[.+?\]\s*$", RegexOptions.Multiline);

            // Comments ; or #
            tb.Range.SetStyle(commentStyle, @"^\s*[;#].*$", RegexOptions.Multiline);

            // Keys (left side of =)
            tb.Range.SetStyle(keyStyle, @"^\s*[^=;\[#]+(?=\=)", RegexOptions.Multiline);

            // Values (right side of =)
            tb.Range.SetStyle(valueStyle, @"(?<=\=).*", RegexOptions.Multiline);
        }

        private void MainForm_DragEnter(object sender, DragEventArgs e)
        {
            Console.WriteLine("DragEnter!");


            // Check if the data being dragged is a file drop (e.g., from Explorer)
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // If it is, show the 'Copy' cursor icon (or other effect)
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                // Otherwise, show the 'None' (no-drop) cursor icon
                e.Effect = DragDropEffects.None;
            }
        }

        // Event handler for when the user releases the mouse button over the form
        private async void MainForm_DragDrop(object sender, DragEventArgs e)
        {
            // cfg-filer tas i bruk direkte, og skal ikke starte maskinen på nytt
            if (e.Data.GetData(DataFormats.FileDrop) is string[] dropped && dropped.Length > 0
                && dropped.All(f => Path.GetExtension(f).Equals(".cfg", StringComparison.OrdinalIgnoreCase)))
            {
                foreach (var cfg in dropped)
                    await UploadCfgFile(cfg);
                return;
            }

            await _client.MachineReboot();

            // Extract the file paths from the data
            // object into a string array
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            //Thread.Sleep(2800);
            // Process the dropped files (example: display in a MessageBox)
            if (files != null && files.Length > 0)
            {
                string text = "Dropped files:\n" + string.Join("\n", files);
                SetStatusLabel(text);

                // You can add further logic here, such as loading the file contents
                // into a control or performing file operations.


                Controllers.UltmateEliteClient client = new UltmateEliteClient(_ue2logon.Hostname);
                //client.UploadAndRunPrgOrCrt(_hostname.Hostname, files[0].ToString());
                var rt = string.Empty;
                foreach (var item in files)
                {
                    text = "Uploading file:\n" + item; SetStatusLabel(text);
                    rt = client.FtpUpload(_ue2logon.Hostname, item);
                }


                Uri uri = new Uri(rt);
                string ext = Path.GetExtension(Path.GetFileName(uri.LocalPath));
                if ((ext.ToLower().Contains("mod") || ext.ToLower().Contains("sid") || ext.ToLower().Contains("prg") || ext.ToLower().Contains("crt")))
                {
                    var retur = client.UploadAndRunPrgOrCrt(_ue2logon.Hostname, new FileInfo(files[0].ToString()));
                }
                else if (ext.ToUpper().Contains(".CFG", StringComparison.OrdinalIgnoreCase))
                {

                    SetStatusLabel($"File uploaded to {uri}");
                    if (files.Count() == 1)
                    {
                        MessageBox.Show($"File uploaded to {uri}", uri.Fragment.LastOrDefault().ToString(), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else client.MountAndRunExistingTempFile(_ue2logon.Hostname, Path.GetFileName(uri.LocalPath));
            }
        }

        private void MainForm_DragOver(object sender, DragEventArgs e)
        {
            // Check if the data being dragged is something your control can use (e.g., files)
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                //   DragDropEffects.Copy; // Allow copying files
                //   e.Handled = true; // Tell the system we handled it
            }
            else
            {
                // e.Effects = DragDropEffects.None; // Show the red icon (not allowed)
                //  e.Handled = true;
            }
        }

        private async void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                //  Controllers.UltmateEliteClient client = new UltmateEliteClient(_hostname.Hostname);
                var key = e.KeyValue;
                switch (key)
                {
                    case 173/*mute*/:
                        var tmp = await _client.ConfigurationGetSpeakerEnable();
                        switch (tmp)
                        {
                            case "Enabled": await _client.ConfigurationSpeakerEnable("Disabled"); break;
                            case "Disabled": await _client.ConfigurationSpeakerEnable("Enabled"); break;
                            default:
                                break;
                        }
                        e.Handled = true; break;
                    case 174/*down*/:
                        var current = await _client.ConfigurationGetVolumeLevel();

                        await _client.ConfigurationVolumeLevel(current - 5);
                        SetStatusLabel($"Volume down pressed. ({current})");
                        e.Handled = true; break;
                    case 175/*up*/:
                        var level = await _client.ConfigurationGetVolumeLevel();
                        int value = level;
                        if (level < -18)
                        {
                            if (level > -27)
                                value = -24 + 4;
                            else if (level > -30)
                                value = -27 + 5;
                            else if (level > -36)
                                value = -30 + 5;
                            else if (level > -36)
                                value = -30 + 5;
                            else value = -5;
                        }

                        value = value + 5;

                        SetStatusLabel($"Volume up pressed. ({value})");
                        await _client.ConfigurationVolumeLevel(value + 1);
                        e.Handled = true; break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
            }
        }

        [Obsolete("LibVLC er for komprimerte formater, finn ut hvordan proprietær udp for UE2 kan løses")]
        private void uE2VideoStreamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Form form = new Forms.VideoStreamForm(_ue2logon);
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                SetStatusLabel(ex.Message);
            }
        }

        /// <summary>
        /// Leser scriptene på nytt hver gang Send Command åpnes, slik at nye filer kommer med uten omstart.
        /// </summary>
        private void toolStripMenuItem2_DropDownOpening(object sender, EventArgs e)
        {
            InitScriptsMenu();
        }

        private void InitScriptsMenu()
        {
            var root = savedScriptsToolStripMenuItem.DropDownItems;
            root.Clear();
            try
            {
                var groups = new Dictionary<string, ToolStripMenuItem>(StringComparer.OrdinalIgnoreCase);
                foreach (FileInfo file in ScriptFiles.GetFiles())
                {
                    var (group, name) = ScriptFiles.GetMenuText(file);
                    var target = root;
                    if (group.Length > 0)
                    {
                        if (!groups.TryGetValue(group, out ToolStripMenuItem? groupItem))
                        {
                            groupItem = new ToolStripMenuItem(group.Replace("&", "&&"));
                            groups[group] = groupItem;
                            root.Add(groupItem);
                        }
                        target = groupItem.DropDownItems;
                    }
                    target.Add(new ToolStripMenuItem(name.Replace("&", "&&"), null, commandToolStripMenuItem_Click)
                    {
                        Tag = file,
                        ToolTipText = file.Name
                    });
                }
            }
            catch (Exception ex) { SetStatusLabel($"Could not read the scripts: {ex.Message}"); }
            savedScriptsToolStripMenuItem.Enabled = root.Count > 0;
        }

        private async void commandToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult res = DialogResult.Cancel;
                string script = string.Empty;
                if (sender.Equals(commandToolStripMenuItem))
                {
                    res = InputDialogs.InputBox($"Send a command to {_ue2logon.Hostname} (no PETSCII)", "Command to send (run, load, poke etc.)", ref script);
                }
                else if (sender is ToolStripMenuItem item && (item == scriptToolStripMenuItem || item.Tag is FileInfo))
                {
                    // Et lagret script vises i formen først, slik at det kan endres før det sendes
                    if (item.Tag is FileInfo file)
                        script = ScriptFiles.Read(file);
                    res = InputDialogs.InputRichTextBox($"Send a script to {_ue2logon.Hostname} (no PETSCII or special commands)", "Command to send (10 print MyName 20 Goto 10; etc.)", ref script);
                }
                if (res == DialogResult.OK)
                {

                    using (Controllers.UltmateEliteClient client = new UltmateEliteClient(_ue2logon.Hostname))
                    {
                        await client.SendScript(script);
                        client.Dispose();
                    }
                }
                else SetStatusLabel($"No command given!");
            }
            catch (Exception ex)
            {
                SetStatusLabel($"{ex.GetType().Name} - {ex.Message}");
            }
        }

        private void toolStripMenuItemHTTPServer_Click(object sender, EventArgs e)
        {
            try
            {
                Form form = new Kolibri.net.Common.FormUtilities.Forms.WebBrowserForm($"http://{_ue2logon.Hostname}");
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                SetStatusLabel($"{ex.GetType().Name} - {ex.Message}");
            }
        }

        private async void setCommodorePrintPathToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (sender.Equals(setCommodorePrintPathToolStripMenuItem))
                {

                    var newMDIChild = new FTPTreeviewForm(_ue2logon, "Right click to Set Commodore PrintPath.");
                    if (newMDIChild.ShowDialog() == DialogResult.OK)
                    {
                        //Task.Run(async ()=> { await Init(); });
                        await Init();
                        SetStatusLabel($"Path is set to {_ue2logon.FTPPrintPath}");
                    }
                }
                else if (sender.Equals(setLocalPrintPathToolStripMenuItem))
                {
                    var folder = FolderUtilities.LetOppMappe(_ue2logon.LocalPrintPath, "Set local working path for Commodore print files");
                    if (folder == null) { SetStatusLabel($"Path is not changed, still  {_ue2logon.LocalPrintPath}"); }
                    else if (folder.Exists)
                    {

                        _ue2logon.LocalPrintPath = folder.FullName;
                        string filename = UltmateEliteClient.AppsettingsPath.FullName;
                        File.WriteAllText(filename, _ue2logon.JsonSerializeObject());
                        SetStatusLabel($"Path is set to {_ue2logon.LocalPrintPath}");

                    }
                }
            }
            catch (Exception ex)
            {
                SetStatusLabel($"{ex.GetType().Name} - {ex.Message}");
            }
        }

        private void getCommodorePrintFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                FileInfo info = null;
                DirectoryInfo destination = new DirectoryInfo(_ue2logon.LocalPrintPath);
                if (!destination.Exists) { destination.Create(); }

                var lines = Controllers.FTPControllerC64.GetDirectoryListing(_ue2logon.FTPPrintPath, _ue2logon.Username, _ue2logon.Password);

                // 2. Process each item (Simplified parsing example)
                foreach (var line in lines)
                {
                    // Note: Parsing depends heavily on server format (Unix vs Windows)

                    string currentLocalPath = Path.Combine(_ue2logon.LocalPrintPath, line.Name);
                    Uri currentRemoteUrl = new Uri(_ue2logon.FTPPrintPath + line.Name.Trim().Insert(0, "/"));

                    info = Controllers.FTPControllerC64.DownloadFileFTP(_ue2logon, destination, currentRemoteUrl.AbsolutePath);
                    SetStatusLabel($"Downloaded {info.FullName}");
                }
                if (info is null || !info.Exists)
                {
                    MessageBox.Show($"No files found at {_ue2logon.FTPPrintPath}");
                }
                else
                {
                    FileUtilities.OpenFolderHighlightFile(info);
                    PrintFilesToolStripMenuItem_Click(null, null);
                }

            }
            catch (Exception ex)
            {
                SetStatusLabel($"{ex.GetType().Name} - {ex.Message}");
            }
        }
        public static void DownloadFtpDirectory(string url, NetworkCredential credentials, string localPath)
        {
            // 1. List files and folders
            var request = (FtpWebRequest)WebRequest.Create(url);
            request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
            request.Credentials = credentials;

            List<string> lines = new List<string>();
            using (var response = (FtpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                while (!reader.EndOfStream) lines.Add(reader.ReadLine());
            }

            // 2. Process each item (Simplified parsing example)
            foreach (string line in lines)
            {
                // Note: Parsing depends heavily on server format (Unix vs Windows)
                string[] tokens = line.Split(new[] { ' ' }, 9, StringSplitOptions.RemoveEmptyEntries);
                string name = tokens[8];
                string permissions = tokens[0];
                string currentLocalPath = Path.Combine(localPath, name);
                string currentRemoteUrl = url + name;

                if (permissions.StartsWith("d")) // Directory
                {
                    if (!Directory.Exists(currentLocalPath)) Directory.CreateDirectory(currentLocalPath);
                    DownloadFtpDirectory(currentRemoteUrl + "/", credentials, currentLocalPath);
                }
                else // File
                {
                    using (var fileStream = new FileStream(currentLocalPath, FileMode.Create))
                    using (var ftpStream = ((FtpWebResponse)((FtpWebRequest)WebRequest.Create(currentRemoteUrl)).GetResponse()).GetResponseStream())
                    {
                        ftpStream.CopyTo(fileStream);
                    }
                }
            }
        }

        private void setMouseHover(object sender, EventArgs e)
        {
            if (sender.Equals(setCommodorePrintPathToolStripMenuItem))
            {
                setCommodorePrintPathToolStripMenuItem.ToolTipText = _ue2logon.FTPPrintPath;
            }

            else if (sender.Equals(setLocalPrintPathToolStripMenuItem))
            {
                setLocalPrintPathToolStripMenuItem.ToolTipText = _ue2logon.LocalPrintPath;
            }
        }

        private async   void  setExternalFTPAddressToolStripMenuItem_Click(object sender, EventArgs e)
        { /*
           * Arnold C64 Archive
           Adresse: arnold.c64.org
           Hva det er: Et av de eldste, mest ikoniske og største spillarkivene for Commodore 64. [1] (/goto?url=CAESZAHrOzAVK9JGZ-JfODObIBZu99nWtRLtkFsXCzHDzGu-XZ824KjE6PencEEBv-FCdyqcuRjwjskh_6kkgKb0UrZpsTrlLV7pPMhwyNnnTO4gCQT7bbnAH2t21RlZ_L01YE0dJlk), [2] (/goto?url=CAES0AEB6zswFSQTfroZHWam99J98tChwARobUymcWzbhXUA5VCKUfGQkt8OJNq7X4cuwt-aVxn3Ns4OsACoi2fwixXx5mqKHn0_hg4Mvz0dBPc6anXIJx_mMgu9C958w_ZM3cu13vq2LoBX5dgEv1zZk0Al8547mLBOkXWrMGm2gg6u5YGyAGRPDiADPhM9B3Xwk32r9J0t_i_BYBNNNm8rOwuohQX-IKcIeM2kCWHGWNuPyhG3O0g1dWrljs3bXJRxgzo9xd8UffxMuTdBzMdzn-k0)
           * Chromance (Gangsta's Paradise)
           Adresse: c64.rulez.org
           Hva det er: En svært populær europeisk server som oppdateres hyppig med spill, demoer, magasiner og verktøy. Filene her er ofte ferdig preparert for enheter som Ultimate og SD2IEC. [1] (/goto?url=CAESVgHrOzAVHWQOvBz84oiET0b8j6Q9DJnvHRPC2My38iCeDX06fmfsTaQ9Obyu4kkwTHJm2UGyeSAx-NCAwc3Tb6S__-Kowo2G-iW6XDaurJovM67gQ-bB)
           * Zimmers CBM Archive
            Adresse: ftp.zimmers.net 
           * (Sti: /pub/cbm/)Hva det er: Det ultimate tekniske arkivet. I tillegg til programvare finner du offisielle manualer, firmware-filer, skjemaer og historisk dokumentasjon. [1] (/goto?url=CAESYwHrOzAV_fPlSr_ZLmHsPN9dtwodd5-9esX76XOoLiB5jfaBsdsyfPA8BoNd8WuQ5rXm0wzPwhymCB8RTEAQj9ltnf6CEDSQu5Eps849i_htZ790EmoONjPnEjZ6LeLOTph_Mg), [2] (/goto?url=CAESXAHrOzAVb8Bi8oLB7kfArYRHSsT4k-Ng9C5HmX54GEfxx45Z4WoV4aFebIeuxH8vDYvGpacBFQKAJT9VXfNDfHBJV0cC4Kng652MGm_GSpsHKXnfQhktQrmkzFmS)
           * FUNet / Nic Funet Archive Mirror
            Adresse: ftp.giga.or.at
            (Sti: /pub/c64/)Hva det er: Et av de eldste uavbrutte filarkivene i verden, opprinnelig basert i Finland. Inneholder enorme mengder historisk 8-bit programvare. [1] (/goto?url=CAESbwHrOzAVxZ7rnvrbIEM_oQchasTHGzr5cwp787xlNlS92CLdUJey12QUN6_iKdiHntGXZ8D0ArajHvoVlryxgoEmn8D0Rd7oXH-vx2UQZqeqFsfX28RlrYUc-fhprqaPL_eGSq1oQ_VuSYn_xiXvbA), [2] (/goto?url=CAESYwHrOzAV_fPlSr_ZLmHsPN9dtwodd5-9esX76XOoLiB5jfaBsdsyfPA8BoNd8WuQ5rXm0wzPwhymCB8RTEAQj9ltnf6CEDSQu5Eps849i_htZ790EmoONjPnEjZ6LeLOTph_Mg)*/
            try
            {
               
            }
            catch (Exception ex)
            {

                SetStatusLabel($"{ex.GetType().Name} - {ex.Message}");
            }
        }
    }
}
 