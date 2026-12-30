using Kolibri.net.C64Sorter.Controllers;
using Kolibri.net.C64Sorter.Entities;
using Kolibri.net.Common.FormUtilities.Forms;
using Kolibri.net.Common.Utilities;
using Microsoft.VisualBasic.FileIO;
using System.Diagnostics;

namespace Kolibri.net.C64Sorter.Forms
{
    /// <summary>
    /// Enkel FTP-klient: lokal mappe til venstre, FTP-serveren til høyre.
    /// Filer og mapper overføres med knappene, dobbeltklikk eller ved å dra dem over.
    /// </summary>
    public partial class FTPClientForm : Form
    {
        private const string RemoteDragFormat = "C64SorterFtpItems";

        private sealed record Transfer(string Name, long Size, string Remote, FileInfo Local, bool Exists);

        private FTPControllerC64? _client;
        private string _remotePath = "/";
        private DirectoryInfo _localFolder;
        private CancellationTokenSource? _running;

        public FTPClientForm(UE2LogOn logon)
        {
            InitializeComponent();
            textBoxHost.Text = logon.Hostname;
            textBoxUser.Text = logon.Username;
            textBoxPassword.Text = logon.Password;
            _localFolder = new DirectoryInfo(FindStartFolder(logon.LocalPrintPath));
            ShowLocal(_localFolder);
            UpdateButtons();
        }

        /// <summary>
        /// LocalPrintPath fra appsettings.json. Finnes den ikke, prøves samme sti på de andre diskene, siden en disk kan ha
        /// fått ny bokstav. Deretter nærmeste mappe over, og til slutt Dokumenter.
        /// </summary>
        private static string FindStartFolder(string? path)
        {
            string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path)) return documents;
            if (Directory.Exists(path)) return path;

            string root = Path.GetPathRoot(path)!, rest = path[root.Length..];
            if (rest.Length == 0) return documents;
            var other = DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed && d.IsReady)
                .Select(d => Path.Combine(d.Name, rest)).FirstOrDefault(Directory.Exists);
            if (other != null) return other;

            for (var folder = Path.GetDirectoryName(path); folder != null && folder.Length > root.Length; folder = Path.GetDirectoryName(folder))
                if (Directory.Exists(folder)) return folder;
            return documents;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (textBoxHost.Text.Length > 0) buttonConnect.PerformClick();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _running?.Cancel();
            base.OnFormClosing(e);
        }

        // ---- Felles ----

        /// <summary>Kjører én oppgave om gangen, siden FTP-serveren i Ultimate har få tilkoblinger.</summary>
        private async Task RunAsync(string status, Func<CancellationToken, Task> work)
        {
            if (_running != null) return;
            using var running = _running = new CancellationTokenSource();
            SetStatus(status);
            UpdateButtons();
            string? error = null;
            try { await work(running.Token); }
            catch (OperationCanceledException) { error = "Cancelled."; }
            catch (Exception ex) { error = ex.Message; }
            _running = null;
            if (IsDisposed) return;

            progressBar.Value = 0;
            UpdateButtons();
            if (error != null) SetStatus(error);
        }

        private void SetStatus(string text)
        {
            if (!IsDisposed) labelStatus.Text = text;
        }

        private void UpdateButtons()
        {
            bool idle = _running == null, connected = _client != null;
            buttonConnect.Enabled = idle;
            buttonCancel.Enabled = !idle;
            toolStripLocal.Enabled = textBoxLocal.Enabled = idle;
            toolStripRemote.Enabled = textBoxRemote.Enabled = idle && connected;
            buttonUpload.Enabled = idle && connected;
        }

        private static string FormatSize(long bytes) =>
            bytes < 1024 ? $"{bytes} B" : bytes < 1024 * 1024 ? $"{bytes / 1024.0:0.#} KB" : $"{bytes / 1048576.0:0.#} MB";

        private static void Fill(ListView list, IEnumerable<(string Name, bool IsDirectory, long Size, string Modified, object Tag)> items)
        {
            list.BeginUpdate();
            list.Items.Clear();
            foreach (var item in items.OrderBy(i => !i.IsDirectory).ThenBy(i => i.Name, StringComparer.CurrentCultureIgnoreCase))
                list.Items.Add(new ListViewItem(new[] { item.Name, item.IsDirectory ? "Folder" : FormatSize(item.Size), item.Modified })
                {
                    Tag = item.Tag,
                    ImageKey = item.IsDirectory ? "folder" : "file"
                });
            list.EndUpdate();
        }

        private static bool Confirm(string text) =>
            MessageBox.Show(text, "FTP Client", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        private static string? AskName(string title, string current = "")
        {
            string name = current;
            if (InputDialogs.InputBox(title, "Name", ref name) != DialogResult.OK) return null;
            name = name.Trim();
            if (name.Length == 0 || name == current) return null;
            if (name.IndexOfAny(new[] { '/', '\\' }) < 0) return name;
            MessageBox.Show("The name cannot contain / or \\.", title);
            return null;
        }

        // ---- Lokal side ----

        private List<FileSystemInfo> SelectedLocal => listLocal.SelectedItems.Cast<ListViewItem>().Select(i => (FileSystemInfo)i.Tag!).ToList();

        private void ShowLocal(DirectoryInfo folder)
        {
            try
            {
                var items = folder.GetFileSystemInfos()
                    .Where(i => !i.Attributes.HasFlag(FileAttributes.Hidden))
                    .Select(i => (i.Name, i is DirectoryInfo, (i as FileInfo)?.Length ?? 0, i.LastWriteTime.ToString("g"), (object)i))
                    .ToList();
                _localFolder = folder;
                Fill(listLocal, items);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { SetStatus(ex.Message); }
            textBoxLocal.Text = _localFolder.FullName;
        }

        private void buttonLocalUp_Click(object? sender, EventArgs e)
        {
            if (_localFolder.Parent != null) ShowLocal(_localFolder.Parent);
        }

        private void buttonLocalRefresh_Click(object? sender, EventArgs e) => ShowLocal(_localFolder);

        private void buttonLocalBrowse_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog { SelectedPath = _localFolder.FullName };
            if (dialog.ShowDialog(this) == DialogResult.OK) ShowLocal(new DirectoryInfo(dialog.SelectedPath));
        }

        private void textBoxLocal_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (Directory.Exists(textBoxLocal.Text)) ShowLocal(new DirectoryInfo(textBoxLocal.Text));
            else SetStatus($"Folder not found: {textBoxLocal.Text}");
        }

        private async void listLocal_ItemActivate(object? sender, EventArgs e)
        {
            if (_running != null) return;
            if (SelectedLocal is [DirectoryInfo folder]) ShowLocal(folder);
            else await UploadAsync(SelectedLocal);
        }

        private void listLocal_KeyDown(object? sender, KeyEventArgs e)
        {
            if (_running != null) return;
            if (e.KeyCode == Keys.Back) buttonLocalUp_Click(sender, e);
            else if (e.KeyCode == Keys.F5) buttonLocalRefresh_Click(sender, e);
            else if (e.KeyCode == Keys.Delete) menuLocalDelete_Click(sender, e);
        }

        private void contextMenuLocal_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            menuLocalOpen.Enabled = SelectedLocal.Count == 1;
            menuLocalDelete.Enabled = SelectedLocal.Count > 0 && _running == null;
        }

        /// <summary>Åpner mappen i Windows Utforsker, med den valgte filen merket.</summary>
        private void menuLocalExplorer_Click(object? sender, EventArgs e) =>
            StartLocal(new ProcessStartInfo("explorer.exe", SelectedLocal is [var item] ? $"/select,\"{item.FullName}\"" : $"\"{_localFolder.FullName}\""));

        /// <summary>Mapper åpnes i listen, og filer i programmet Windows bruker for filtypen.</summary>
        private void menuLocalOpen_Click(object? sender, EventArgs e)
        {
            if (SelectedLocal is not [var item]) return;
            if (item is DirectoryInfo folder) ShowLocal(folder);
            else StartLocal(new ProcessStartInfo(item.FullName) { UseShellExecute = true });
        }

        private void StartLocal(ProcessStartInfo info)
        {
            try { Process.Start(info)?.Dispose(); }
            catch (Exception ex) { SetStatus(ex.Message); }
        }

        private void menuLocalDelete_Click(object? sender, EventArgs e)
        {
            var items = SelectedLocal;
            if (items.Count == 0 || _running != null) return;

            // Papirkurven finnes bare på faste disker, andre steder slettes filene for godt
            bool recycles = !_localFolder.FullName.StartsWith(@"\\") && new DriveInfo(_localFolder.Root.FullName).DriveType == DriveType.Fixed;
            string names = string.Join(Environment.NewLine, items.Take(10).Select(i => i is DirectoryInfo ? $"{i.Name}  (folder with all its contents)" : i.Name));
            if (items.Count > 10) names += $"{Environment.NewLine}... and {items.Count - 10} more";
            string question = recycles ? "Move to the Recycle Bin?" : "Delete permanently? This drive has no Recycle Bin.";
            if (!Confirm($"{question}{Environment.NewLine}{Environment.NewLine}{names}")) return;

            string status = $"Deleted {items.Count} item(s)";
            try
            {
                foreach (var item in items)
                {
                    if (item is DirectoryInfo) FileSystem.DeleteDirectory(item.FullName, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
                    else FileSystem.DeleteFile(item.FullName, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
                }
            }
            catch (Exception ex) { status = ex.Message; }
            ShowLocal(_localFolder);
            SetStatus(status);
        }

        // ---- FTP-siden ----

        private List<FtpItemDetail> SelectedRemote => listRemote.SelectedItems.Cast<ListViewItem>().Select(i => (FtpItemDetail)i.Tag!).ToList();

        private async void buttonConnect_Click(object? sender, EventArgs e) =>
            await RunAsync($"Connecting to {textBoxHost.Text} ...", async token =>
            {
                _client = null;
                listRemote.Items.Clear();
                var client = new FTPControllerC64(textBoxHost.Text, textBoxUser.Text, textBoxPassword.Text);
                await ShowRemoteAsync(client, "/", token);
                _client = client;
                SetStatus($"Connected to {textBoxHost.Text}");
            });

        private async Task ShowRemoteAsync(FTPControllerC64 client, string path, CancellationToken token)
        {
            var items = await client.ListAsync(path, token);
            if (IsDisposed) return;
            _remotePath = path;
            textBoxRemote.Text = path;
            Fill(listRemote, items.Select(i => (i.Name, i.IsDirectory, i.Size, i.Modified, (object)i)));
            SetStatus($"{path}: {items.Count} item(s)");
        }

        private async Task OpenRemoteAsync(string path)
        {
            if (_client is not { } client) return;
            await RunAsync($"Opening {path} ...", token => ShowRemoteAsync(client, path, token));
            textBoxRemote.Text = _remotePath;
        }

        private async void buttonRemoteUp_Click(object? sender, EventArgs e) => await OpenRemoteAsync(FTPControllerC64.Parent(_remotePath));

        private async void buttonRemoteRefresh_Click(object? sender, EventArgs e) => await OpenRemoteAsync(_remotePath);

        private async void textBoxRemote_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await OpenRemoteAsync("/" + textBoxRemote.Text.Trim().Trim('/'));
        }

        private async void listRemote_ItemActivate(object? sender, EventArgs e)
        {
            if (SelectedRemote is [{ IsDirectory: true } folder]) await OpenRemoteAsync(FTPControllerC64.Combine(_remotePath, folder.Name));
            else await DownloadAsync(SelectedRemote);
        }

        private void listRemote_KeyDown(object? sender, KeyEventArgs e)
        {
            if (_running != null || _client == null) return;
            if (e.KeyCode == Keys.Back) buttonRemoteUp_Click(sender, e);
            else if (e.KeyCode == Keys.F5) buttonRemoteRefresh_Click(sender, e);
            else if (e.KeyCode == Keys.F2) buttonRename_Click(sender, e);
            else if (e.KeyCode == Keys.Delete) buttonDelete_Click(sender, e);
        }

        private async void buttonNewFolder_Click(object? sender, EventArgs e)
        {
            if (_client is not { } client || AskName("New folder") is not { } name) return;
            await RunAsync($"Creating {name} ...", async token =>
            {
                await client.CreateDirectoryAsync(FTPControllerC64.Combine(_remotePath, name), token);
                await ShowRemoteAsync(client, _remotePath, token);
            });
        }

        private async void buttonRename_Click(object? sender, EventArgs e)
        {
            if (_client is not { } client || SelectedRemote is not [var item] || AskName("Rename", item.Name) is not { } name) return;
            await RunAsync($"Renaming {item.Name} ...", async token =>
            {
                await client.RenameAsync(FTPControllerC64.Combine(_remotePath, item.Name), name, token);
                await ShowRemoteAsync(client, _remotePath, token);
            });
        }

        private async void buttonDelete_Click(object? sender, EventArgs e)
        {
            var items = SelectedRemote;
            if (_client is not { } client || items.Count == 0) return;
            string names = string.Join(Environment.NewLine, items.Take(10).Select(i => i.IsDirectory ? $"{i.Name}  (folder with all its contents)" : i.Name));
            if (items.Count > 10) names += $"{Environment.NewLine}... and {items.Count - 10} more";
            if (!Confirm($"Delete from {textBoxHost.Text}{_remotePath}? This cannot be undone.{Environment.NewLine}{Environment.NewLine}{names}")) return;

            await RunAsync("Deleting ...", async token =>
            {
                try
                {
                    foreach (var item in items)
                    {
                        SetStatus($"Deleting {item.Name} ...");
                        await client.DeleteAsync(FTPControllerC64.Combine(_remotePath, item.Name), item.IsDirectory, token);
                    }
                }
                finally { await ShowRemoteAsync(client, _remotePath, CancellationToken.None); }
            });
        }

        /// <summary>Henter en kopi av diskbildet til en midlertidig mappe, og viser geoWrite-dokumentene på det.</summary>
        private async void buttonGeos_Click(object? sender, EventArgs e)
        {
            if (_client is not { } client) return;
            if (SelectedRemote is not [{ IsDirectory: false } item] || !GeosDiskImage.Extensions.Contains(Path.GetExtension(item.Name).ToLowerInvariant()))
            {
                SetStatus("Select one D64, D71 or D81 file first.");
                return;
            }
            await RunAsync($"Reading {item.Name} ...", async token =>
            {
                var folder = Directory.CreateTempSubdirectory("C64Sorter");
                try
                {
                    var copy = new FileInfo(Path.Combine(folder.FullName, LocalName(item.Name)));
                    await client.DownloadAsync(FTPControllerC64.Combine(_remotePath, item.Name), copy, null, token);
                    if (IsDisposed) return;
                    new GeosDocumentForm(copy, _localFolder) { MdiParent = MdiParent }.Show();
                    SetStatus($"Opened {item.Name}");
                }
                finally { folder.Delete(true); }
            });
        }

        // ---- Overføring ----

        private async void buttonDownload_Click(object? sender, EventArgs e) => await DownloadAsync(SelectedRemote);

        private async void buttonUpload_Click(object? sender, EventArgs e) => await UploadAsync(SelectedLocal);

        private void buttonCancel_Click(object? sender, EventArgs e) => _running?.Cancel();

        private async Task DownloadAsync(List<FtpItemDetail> items)
        {
            if (_client is not { } client || items.Count == 0) return;
            string remote = _remotePath;
            var local = _localFolder;
            string? result = null;
            await RunAsync("Preparing download ...", async token =>
            {
                var plan = new List<Transfer>();
                async Task Add(IEnumerable<FtpItemDetail> list, string from, string to)
                {
                    foreach (var item in list)
                    {
                        string source = FTPControllerC64.Combine(from, item.Name), target = Path.Combine(to, LocalName(item.Name));
                        if (item.IsDirectory)
                        {
                            Directory.CreateDirectory(target);
                            await Add(await client.ListAsync(source, token), source, target);
                        }
                        else plan.Add(new Transfer(item.Name, item.Size, source, new FileInfo(target), File.Exists(target)));
                    }
                }
                await Add(items, remote, local.FullName);
                result = await TransferAsync("Downloading", plan, (t, progress) => client.DownloadAsync(t.Remote, t.Local, progress, token));
            });
            if (IsDisposed) return;
            ShowLocal(_localFolder);
            if (result != null) SetStatus(result);
        }

        private async Task UploadAsync(List<FileSystemInfo> items)
        {
            if (_client is not { } client || items.Count == 0) return;
            string remote = _remotePath;
            string? result = null;
            await RunAsync("Preparing upload ...", async token =>
            {
                var plan = new List<Transfer>();
                try
                {
                    async Task Add(IEnumerable<FileSystemInfo> list, string to)
                    {
                        // Filsystemet på C64-siden skiller ikke mellom store og små bokstaver
                        var existing = (await client.ListAsync(to, token)).ToLookup(i => i.Name, StringComparer.OrdinalIgnoreCase);
                        foreach (var item in list)
                        {
                            string target = FTPControllerC64.Combine(to, item.Name);
                            if (item is DirectoryInfo folder)
                            {
                                if (!existing.Contains(item.Name)) await client.CreateDirectoryAsync(target, token);
                                await Add(folder.GetFileSystemInfos(), target);
                            }
                            else if (item is FileInfo file) plan.Add(new Transfer(file.Name, file.Length, target, file, existing.Contains(file.Name)));
                        }
                    }
                    await Add(items, remote);
                    result = await TransferAsync("Uploading", plan, (t, progress) => client.UploadAsync(t.Local, t.Remote, progress, token));
                }
                finally { await ShowRemoteAsync(client, _remotePath, CancellationToken.None); }
            });
            if (result != null) SetStatus(result);
        }

        private async Task<string> TransferAsync(string verb, List<Transfer> plan, Func<Transfer, IProgress<long>, Task> send)
        {
            var existing = plan.Where(t => t.Exists).ToList();
            if (existing.Count > 0)
            {
                string names = string.Join(Environment.NewLine, existing.Take(10).Select(t => t.Name));
                var answer = MessageBox.Show($"{existing.Count} file(s) already exist:{Environment.NewLine}{Environment.NewLine}{names}{Environment.NewLine}{Environment.NewLine}" +
                    "Yes = replace them, No = skip them", "FTP Client", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (answer == DialogResult.Cancel) throw new OperationCanceledException();
                if (answer == DialogResult.No) plan = plan.Where(t => !t.Exists).ToList();
            }

            long total = Math.Max(1, plan.Sum(t => t.Size)), done = 0;
            for (int i = 0; i < plan.Count; i++)
            {
                var item = plan[i];
                long before = done;
                SetStatus($"{verb} {item.Name} ({i + 1}/{plan.Count}, {FormatSize(item.Size)})");
                await send(item, new Progress<long>(bytes =>
                {
                    if (!IsDisposed && _running != null) progressBar.Value = (int)Math.Min(100, 100 * (before + bytes) / total);
                }));
                done += item.Size;
            }
            return $"{verb} finished: {plan.Count} file(s), {FormatSize(done)}";
        }

        // Navn på C64-siden kan ha tegn som ikke er lov i Windows
        private static string LocalName(string name)
        {
            name = string.Join('_', name.Split(Path.GetInvalidFileNameChars())).TrimEnd(' ', '.');
            return name.Length == 0 ? "_" : name;
        }

        // ---- Dra og slipp ----

        private void listLocal_ItemDrag(object? sender, ItemDragEventArgs e) =>
            listLocal.DoDragDrop(new DataObject(DataFormats.FileDrop, SelectedLocal.Select(i => i.FullName).ToArray()), DragDropEffects.Copy);

        private void listRemote_ItemDrag(object? sender, ItemDragEventArgs e) =>
            listRemote.DoDragDrop(new DataObject(RemoteDragFormat, "remote"), DragDropEffects.Copy);

        private void listLocal_DragEnter(object? sender, DragEventArgs e) =>
            e.Effect = _running == null && e.Data?.GetDataPresent(RemoteDragFormat) == true ? DragDropEffects.Copy : DragDropEffects.None;

        private void listRemote_DragEnter(object? sender, DragEventArgs e) =>
            e.Effect = _running == null && _client != null && e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;

        // BeginInvoke slipper programmet det dras fra, før eventuelle spørsmål vises
        private void listLocal_DragDrop(object? sender, DragEventArgs e) => BeginInvoke(async () => await DownloadAsync(SelectedRemote));

        private void listRemote_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is not string[] paths) return;
            var items = paths.Select(p => Directory.Exists(p) ? (FileSystemInfo)new DirectoryInfo(p) : new FileInfo(p)).ToList();
            BeginInvoke(async () => await UploadAsync(items));
        }
    }
}
