using Kolibri.net.C64Sorter.Controllers;
using Kolibri.net.C64Sorter.Entities;

namespace Kolibri.net.C64Sorter.Forms
{
    /// <summary>
    /// Legger til, endrer og sletter menypunkter i Tools-menyen (Resources\tools.json).
    /// Ingenting skrives til fil før Save trykkes.
    /// </summary>
    public partial class EditTools : Form
    {
        /// <summary>
        /// Utløses når tools.json er lagret
        /// </summary>
        public event EventHandler? Saved;

        private bool _loading = false;
        private bool _dirty = false;

        private FileItemDetail? Current => listBoxTools.SelectedItem as FileItemDetail;

        public EditTools()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                foreach (var item in ToolsFile.Load())
                    listBoxTools.Items.Add(item);
            }
            catch (Exception ex)
            {
                // Avslutter i stedet for å vise en tom liste, som ville overskrevet filen ved lagring
                MessageBox.Show(this, $"Could not read {ToolsFile.FilePath}:\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                BeginInvoke(Close);
                return;
            }

            if (listBoxTools.Items.Count > 0)
                listBoxTools.SelectedIndex = 0;
            ShowCurrent();
        }

        private void ShowCurrent()
        {
            _loading = true;
            textBoxName.Text = Current?.Name;
            textBoxDescription.Text = Current?.Description;
            textBoxFullPath.Text = Current?.FullPath;
            _loading = false;

            bool hasItem = Current != null;
            textBoxName.Enabled = hasItem;
            textBoxDescription.Enabled = hasItem;
            textBoxFullPath.Enabled = hasItem;
            buttonBrowse.Enabled = hasItem;
            buttonDelete.Enabled = hasItem;
            // En deaktivert knapp skal ikke se ut som om den kan brukes
            buttonDelete.BackColor = hasItem ? Color.Firebrick : Color.LightGray;
            UpdatePathColor();
        }

        private void UpdatePathColor()
        {
            textBoxFullPath.BackColor = Current == null || File.Exists(Current.FullPath)
                ? SystemColors.Window
                : Color.LightSalmon;
        }

        private void listBoxTools_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loading)
                ShowCurrent();
        }

        private void listBoxTools_Format(object sender, ListControlConvertEventArgs e)
        {
            string? name = (e.ListItem as FileItemDetail)?.Name;
            e.Value = string.IsNullOrWhiteSpace(name) ? "(no name)" : name;
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            var item = Current;
            if (_loading || item == null)
                return;

            _dirty = true;
            item.Name = textBoxName.Text.Trim();
            item.Description = textBoxDescription.Text.Trim();
            // «Kopier som bane» i Utforsker gir anførselstegn rundt stien
            item.FullPath = textBoxFullPath.Text.Trim().Trim('"');

            if (sender == textBoxName)
            {
                _loading = true;
                listBoxTools.Items[listBoxTools.SelectedIndex] = item;  // oppdaterer navnet i listen
                _loading = false;
            }
            UpdatePathColor();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            _dirty = true;
            listBoxTools.SelectedIndex = listBoxTools.Items.Add(new FileItemDetail { Name = "New tool", Description = "", FullPath = "" });
            textBoxName.Focus();
            textBoxName.SelectAll();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            var item = Current;
            if (item == null)
                return;

            if (MessageBox.Show(this, $"Delete \"{item.Name}\" from the Tools menu?", "Delete tool",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            RemoveCurrent();
        }

        private void RemoveCurrent()
        {
            _dirty = true;
            int index = listBoxTools.SelectedIndex;
            listBoxTools.Items.RemoveAt(index);
            listBoxTools.SelectedIndex = Math.Min(index, listBoxTools.Items.Count - 1);
            ShowCurrent();
        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select program",
                Filter = "Programs (*.exe;*.bat;*.cmd;*.lnk)|*.exe;*.bat;*.cmd;*.lnk|All files (*.*)|*.*",
                RestoreDirectory = true
            };
            string? folder = Path.GetDirectoryName(Current?.FullPath);
            if (Directory.Exists(folder))
                dialog.InitialDirectory = folder;

            if (dialog.ShowDialog(this) == DialogResult.OK)
                textBoxFullPath.Text = dialog.FileName;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            var items = listBoxTools.Items.Cast<FileItemDetail>().ToList();
            var unnamed = items.FirstOrDefault(i => string.IsNullOrWhiteSpace(i.Name));
            if (unnamed != null)
            {
                listBoxTools.SelectedItem = unnamed;
                textBoxName.Focus();
                MessageBox.Show(this, "Name is required.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                ToolsFile.Save(items);
                _dirty = false;
                Saved?.Invoke(this, EventArgs.Empty);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not save {ToolsFile.FilePath}:\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_dirty && e.CloseReason != CloseReason.WindowsShutDown
                && MessageBox.Show(this, "Discard unsaved changes?", Text, MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
