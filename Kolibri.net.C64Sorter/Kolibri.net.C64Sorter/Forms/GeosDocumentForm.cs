using Kolibri.net.C64Sorter.Controllers;
using Kolibri.net.Common.Utilities;
using System.Text;

namespace Kolibri.net.C64Sorter.Forms
{
    /// <summary>
    /// Viser geoWrite-dokumentene på et diskbilde, og lagrer dem som TXT eller RTF.
    /// Diskbildet blir bare lest.
    /// </summary>
    public partial class GeosDocumentForm : Form
    {
        private readonly DirectoryInfo _saveFolder;
        private GeosDiskImage? _disk;
        private GeoWriteDocument? _document;

        public GeosDocumentForm(FileInfo diskImage, DirectoryInfo saveFolder)
        {
            GeosFonts.Load();
            InitializeComponent();
            _saveFolder = saveFolder;
            OpenDisk(diskImage);
        }

        private void OpenDisk(FileInfo diskImage)
        {
            _disk = new GeosDiskImage(diskImage.FullName);
            Text = $"geoWrite - {diskImage.Name} ({_disk.DiskName})";
            var documents = _disk.Files.Where(f => f.IsGeoWrite).ToList();
            foreach (var file in documents)
                listDocuments.Items.Add(new ListViewItem(new[] { file.Name, file.Modified?.ToString("yyyy-MM-dd HH:mm") ?? "" }) { Tag = file });

            if (documents.Count > 0) listDocuments.Items[0].Selected = true;
            else labelStatus.Text = $"No geoWrite documents among the {_disk.Files.Count} file(s) on this disk.";
            UpdateButtons();
        }

        private void UpdateButtons() => checkNorwegian.Enabled = buttonSaveTxt.Enabled = buttonSaveRtf.Enabled = buttonPrintPreview.Enabled = _document != null;

        private void listDocuments_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_disk == null || listDocuments.SelectedItems.Count == 0) return;
            _document = null;
            textPreview.Clear();
            try
            {
                _document = new GeoWriteDocument(_disk, (GeosFile)listDocuments.SelectedItems[0].Tag!);
                checkNorwegian.Checked = _document.LooksNorwegian;
                ShowPreview();
                labelStatus.Text = _document.Name;
            }
            catch (Exception ex)
            {
                labelStatus.Text = ex.Message;
            }
            UpdateButtons();
        }

        private void checkNorwegian_CheckedChanged(object? sender, EventArgs e) => ShowPreview();

        private void ShowPreview()
        {
            if (_document != null) textPreview.Rtf = _document.ToRtf(checkNorwegian.Checked);
        }

        private void textPreview_LinkClicked(object? sender, LinkClickedEventArgs e)
        {
            if (GeoWriteRtf.FindLink(e.LinkText) is not { } uri) return;
            labelStatus.Text = $"Opening {uri}";
            HTMLUtilities.OpenURLInBrowser(uri);
        }

        private void buttonSaveTxt_Click(object? sender, EventArgs e) =>
            Save("txt", "Text files (*.txt)|*.txt", (d, norwegian) => d.ToText(norwegian), new UTF8Encoding(true));

        private void buttonSaveRtf_Click(object? sender, EventArgs e) =>
            Save("rtf", "Rich text (*.rtf)|*.rtf", (d, norwegian) => d.ToRtf(norwegian), Encoding.ASCII);

        private void buttonPrintPreview_Click(object? sender, EventArgs e)
        {
            if (_document == null) return;
            try
            {
                using var document = new GeoWritePrintDocument(_document, checkNorwegian.Checked);
                using var preview = new PrintPreviewDialog
                {
                    Document = document,
                    Text = $"Print preview - {_document.Name}",
                    UseAntiAlias = true,
                    ShowIcon = false,
                    StartPosition = FormStartPosition.CenterParent
                };
                var area = Screen.FromControl(this).WorkingArea;
                preview.ClientSize = new Size(Math.Min(900, area.Width - 50), Math.Min(1000, area.Height - 80));
                LetUserChoosePrinter(preview, document);
                preview.ShowDialog(this);
            }
            catch (Exception ex)
            {
                labelStatus.Text = ex.Message;
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
        }

        /// <summary>Utskriftsknappen i dialogen fra Windows skriver rett til standardskriveren. Her får brukeren velge skriver først.</summary>
        private void LetUserChoosePrinter(PrintPreviewDialog preview, GeoWritePrintDocument document)
        {
            var toolbar = preview.Controls.OfType<ToolStrip>().First();
            var original = toolbar.Items[0];
            var print = new ToolStripButton("Print...", original.Image) { Name = "buttonPrint" };
            print.Click += (_, _) =>
            {
                try
                {
                    using var dialog = new PrintDialog { Document = document, UseEXDialog = true };
                    if (dialog.ShowDialog(preview) != DialogResult.OK) return;
                    document.Print();
                    labelStatus.Text = $"Sent {document.DocumentName} to {document.PrinterSettings.PrinterName}";
                }
                catch (Exception ex)
                {
                    labelStatus.Text = ex.Message;
                    MessageBox.Show(preview, ex.Message, ex.GetType().Name);
                }
            };
            original.Visible = false;
            toolbar.Items.Insert(0, print);
        }

        private void buttonInstallFonts_Click(object? sender, EventArgs e)
        {
            const string question = "Install the GEOS fonts in Windows for your user?\n\nWord needs this to show saved RTF files with the right fonts.";
            if (MessageBox.Show(question, "Install fonts", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                labelStatus.Text = $"Installed {GeosFonts.Install()} fonts. Restart Word if it is open.";
            }
            catch (Exception ex)
            {
                labelStatus.Text = ex.Message;
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
        }

        private void Save(string extension, string filter, Func<GeoWriteDocument, bool, string> create, Encoding encoding)
        {
            if (_document == null) return;
            try
            {
                using var dialog = new SaveFileDialog
                {
                    Filter = filter,
                    DefaultExt = extension,
                    FileName = $"{string.Join('_', _document.Name.Split(Path.GetInvalidFileNameChars()))}.{extension}"
                };
                if (_saveFolder.Exists) dialog.InitialDirectory = _saveFolder.FullName;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                File.WriteAllText(dialog.FileName, create(_document, checkNorwegian.Checked), encoding);
                labelStatus.Text = $"Saved {dialog.FileName}";
                FileUtilities.Start(new FileInfo(dialog.FileName));
            }
            catch (Exception ex)
            {
                labelStatus.Text = ex.Message;
                MessageBox.Show(ex.Message, ex.GetType().Name);
            }
        }
    }
}
