namespace Kolibri.net.C64Sorter.Forms
{
    partial class GeosDocumentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer = new SplitContainer();
            listDocuments = new ListView();
            columnName = new ColumnHeader();
            columnModified = new ColumnHeader();
            textPreview = new RichTextBox();
            panelButtons = new FlowLayoutPanel();
            checkNorwegian = new CheckBox();
            buttonSaveTxt = new Button();
            buttonSaveRtf = new Button();
            buttonPrintPreview = new Button();
            buttonInstallFonts = new Button();
            statusStrip = new StatusStrip();
            labelStatus = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            panelButtons.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Name = "splitContainer";
            splitContainer.Panel1.Controls.Add(listDocuments);
            splitContainer.Panel2.Controls.Add(textPreview);
            splitContainer.Size = new Size(1000, 450);
            splitContainer.SplitterDistance = 290;
            // 
            // listDocuments
            // 
            listDocuments.Columns.AddRange(new ColumnHeader[] { columnName, columnModified });
            listDocuments.Dock = DockStyle.Fill;
            listDocuments.FullRowSelect = true;
            listDocuments.HideSelection = false;
            listDocuments.MultiSelect = false;
            listDocuments.Name = "listDocuments";
            listDocuments.UseCompatibleStateImageBehavior = false;
            listDocuments.View = View.Details;
            listDocuments.SelectedIndexChanged += listDocuments_SelectedIndexChanged;
            // 
            // columnName
            // 
            columnName.Text = "Document";
            columnName.Width = 160;
            // 
            // columnModified
            // 
            columnModified.Text = "Modified";
            columnModified.Width = 115;
            // 
            // textPreview
            // 
            textPreview.BackColor = SystemColors.Window;
            textPreview.Dock = DockStyle.Fill;
            textPreview.Name = "textPreview";
            textPreview.ReadOnly = true;
            textPreview.DetectUrls = false;
            textPreview.LinkClicked += textPreview_LinkClicked;
            // 
            // panelButtons
            // 
            panelButtons.AutoSize = true;
            panelButtons.Controls.Add(buttonSaveTxt);
            panelButtons.Controls.Add(buttonSaveRtf);
            panelButtons.Controls.Add(buttonPrintPreview);
            panelButtons.Controls.Add(buttonInstallFonts);
            panelButtons.Controls.Add(checkNorwegian);
            panelButtons.Dock = DockStyle.Top;
            panelButtons.Name = "panelButtons";
            panelButtons.Padding = new Padding(4);
            // 
            // buttonSaveTxt
            // 
            buttonSaveTxt.AutoSize = true;
            buttonSaveTxt.Name = "buttonSaveTxt";
            buttonSaveTxt.Text = "Save as TXT...";
            buttonSaveTxt.UseVisualStyleBackColor = true;
            buttonSaveTxt.Click += buttonSaveTxt_Click;
            // 
            // buttonSaveRtf
            // 
            buttonSaveRtf.AutoSize = true;
            buttonSaveRtf.Name = "buttonSaveRtf";
            buttonSaveRtf.Text = "Save as RTF...";
            buttonSaveRtf.UseVisualStyleBackColor = true;
            buttonSaveRtf.Click += buttonSaveRtf_Click;
            // 
            // buttonPrintPreview
            // 
            buttonPrintPreview.AutoSize = true;
            buttonPrintPreview.Name = "buttonPrintPreview";
            buttonPrintPreview.Text = "Print preview...";
            buttonPrintPreview.UseVisualStyleBackColor = true;
            buttonPrintPreview.Click += buttonPrintPreview_Click;
            // 
            // buttonInstallFonts
            // 
            buttonInstallFonts.AutoSize = true;
            buttonInstallFonts.Name = "buttonInstallFonts";
            buttonInstallFonts.Text = "Install fonts...";
            buttonInstallFonts.UseVisualStyleBackColor = true;
            buttonInstallFonts.Click += buttonInstallFonts_Click;
            // 
            // checkNorwegian
            // 
            checkNorwegian.Anchor = AnchorStyles.Left;
            checkNorwegian.AutoSize = true;
            checkNorwegian.Name = "checkNorwegian";
            checkNorwegian.Text = "Norwegian letters (æ ø å)";
            checkNorwegian.UseVisualStyleBackColor = true;
            checkNorwegian.CheckedChanged += checkNorwegian_CheckedChanged;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { labelStatus });
            statusStrip.Name = "statusStrip";
            // 
            // labelStatus
            // 
            labelStatus.Name = "labelStatus";
            labelStatus.Spring = true;
            labelStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // GeosDocumentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 510);
            Controls.Add(splitContainer);
            Controls.Add(panelButtons);
            Controls.Add(statusStrip);
            MinimumSize = new Size(560, 300);
            Name = "GeosDocumentForm";
            Text = "geoWrite";
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            panelButtons.ResumeLayout(false);
            panelButtons.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SplitContainer splitContainer;
        private ListView listDocuments;
        private ColumnHeader columnName;
        private ColumnHeader columnModified;
        private RichTextBox textPreview;
        private FlowLayoutPanel panelButtons;
        private CheckBox checkNorwegian;
        private Button buttonSaveTxt;
        private Button buttonSaveRtf;
        private Button buttonPrintPreview;
        private Button buttonInstallFonts;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel labelStatus;
    }
}
