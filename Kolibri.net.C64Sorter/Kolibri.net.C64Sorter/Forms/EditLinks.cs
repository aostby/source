using Kolibri.net.C64Sorter.Controllers;
using Kolibri.net.C64Sorter.Entities;
using Kolibri.net.Common.Utilities;
using System.Diagnostics;

namespace Kolibri.net.C64Sorter.Forms
{
    /// <summary>
    /// Legger til, endrer og sletter lenkene i Links-vinduet (Resources\links.rss).
    /// Ingenting skrives til fil før Save trykkes.
    /// </summary>
    public partial class EditLinks : Form
    {
        /// <summary>
        /// Utløses når links.rss er lagret
        /// </summary>
        public event EventHandler? Saved;

        private bool _loading = false;
        private bool _dirty = false;
        private readonly Dictionary<string, bool> _urlExists = new Dictionary<string, bool>();

        private LinkItemDetail? Current => listBoxLinks.SelectedItem as LinkItemDetail;

        public EditLinks()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                foreach (var item in LinksFile.Load())
                    listBoxLinks.Items.Add(item);
            }
            catch (Exception ex)
            {
                // Avslutter i stedet for å vise en tom liste, som ville overskrevet filen ved lagring
                MessageBox.Show(this, $"Could not read {LinksFile.FilePath}:\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                BeginInvoke(Close);
                return;
            }

            if (listBoxLinks.Items.Count > 0)
                listBoxLinks.SelectedIndex = 0;
            ShowCurrent();
        }

        private void ShowCurrent()
        {
            _loading = true;
            textBoxTitle.Text = Current?.Title;
            textBoxDescription.Text = Current?.Description;
            textBoxLink.Text = Current?.Link;
            _loading = false;

            bool hasItem = Current != null;
            textBoxTitle.Enabled = hasItem;
            textBoxDescription.Enabled = hasItem;
            textBoxLink.Enabled = hasItem;
            buttonDelete.Enabled = hasItem;
            // En deaktivert knapp skal ikke se ut som om den kan brukes
            buttonDelete.BackColor = hasItem ? Color.Firebrick : Color.LightGray;
            UpdateLinkState();
        }

        /// <summary>
        /// Farger Link lakserød når adressen er ugyldig eller ikke finnes. Nettsjekken går i bakgrunnen.
        /// </summary>
        private async void UpdateLinkState()
        {
            string? link = Current?.Link;
            bool valid = LinksFile.IsValidLink(link);
            buttonOpen.Enabled = valid;

            // Viser forrige resultat mens adressen sjekkes. En ukjent adresse er hvit til svaret kommer.
            bool known = _urlExists.TryGetValue(link ?? "", out bool exists);
            SetLinkColor(Current == null || (valid && (!known || exists)));
            if (!valid || exists)
                return;

            await Task.Delay(500);      // venter til brukeren har skrevet ferdig
            if (IsDisposed || Current?.Link != link)
                return;

            exists = await Task.Run(() => HTMLUtilities.DoesUrlExists(link!, acceptForbidden: true));
            _urlExists[link!] = exists;
            if (!IsDisposed && Current?.Link == link)
                SetLinkColor(exists);
        }

        private void SetLinkColor(bool ok)
        {
            textBoxLink.BackColor = ok ? SystemColors.Window : Color.LightSalmon;
        }

        private void listBoxLinks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loading)
                ShowCurrent();
        }

        private void listBoxLinks_Format(object sender, ListControlConvertEventArgs e)
        {
            string? title = (e.ListItem as LinkItemDetail)?.Title;
            e.Value = string.IsNullOrWhiteSpace(title) ? "(no title)" : title;
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            var item = Current;
            if (_loading || item == null)
                return;

            _dirty = true;
            item.Title = textBoxTitle.Text.Trim();
            item.Description = textBoxDescription.Text.Trim();
            item.Link = textBoxLink.Text.Trim();

            if (sender == textBoxTitle)
            {
                _loading = true;
                listBoxLinks.Items[listBoxLinks.SelectedIndex] = item;  // oppdaterer tittelen i listen
                _loading = false;
            }
            else if (sender == textBoxLink)
                UpdateLinkState();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            _dirty = true;
            listBoxLinks.SelectedIndex = listBoxLinks.Items.Add(new LinkItemDetail { Title = "New link", Link = "https://" });
            textBoxTitle.Focus();
            textBoxTitle.SelectAll();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            var item = Current;
            if (item == null)
                return;

            if (MessageBox.Show(this, $"Delete \"{item.Title}\" from the links?", "Delete link",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            RemoveCurrent();
        }

        private void RemoveCurrent()
        {
            _dirty = true;
            int index = listBoxLinks.SelectedIndex;
            listBoxLinks.Items.RemoveAt(index);
            listBoxLinks.SelectedIndex = Math.Min(index, listBoxLinks.Items.Count - 1);
            ShowCurrent();
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            // Bare http og https åpnes, slik at feltet ikke kan starte programmer
            if (Current == null || !LinksFile.IsValidLink(Current.Link))
                return;

            try
            {
                Process.Start(new ProcessStartInfo(Current.Link) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            var items = listBoxLinks.Items.Cast<LinkItemDetail>().ToList();
            // Links-vinduet klarer ikke å vise lenker uten gyldig adresse
            var invalid = items.FirstOrDefault(i => string.IsNullOrWhiteSpace(i.Title) || !LinksFile.IsValidLink(i.Link));
            if (invalid != null)
            {
                listBoxLinks.SelectedItem = invalid;
                bool noTitle = string.IsNullOrWhiteSpace(invalid.Title);
                (noTitle ? textBoxTitle : textBoxLink).Focus();
                MessageBox.Show(this, noTitle ? "Title is required." : "The link must be a full http or https address.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                LinksFile.Save(items);
                _dirty = false;
                Saved?.Invoke(this, EventArgs.Empty);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not save {LinksFile.FilePath}:\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
