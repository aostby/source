namespace Kolibri.net.C64Sorter.Forms
{
    partial class EditLinks
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            listBoxLinks = new ListBox();
            labelTitle = new Label();
            textBoxTitle = new TextBox();
            labelDescription = new Label();
            textBoxDescription = new TextBox();
            labelLink = new Label();
            textBoxLink = new TextBox();
            buttonOpen = new Button();
            buttonAdd = new Button();
            buttonDelete = new Button();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // listBoxLinks
            // 
            listBoxLinks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBoxLinks.Location = new Point(12, 12);
            listBoxLinks.Name = "listBoxLinks";
            listBoxLinks.Size = new Size(220, 319);
            listBoxLinks.TabIndex = 0;
            listBoxLinks.FormattingEnabled = true;
            listBoxLinks.IntegralHeight = false;
            listBoxLinks.ItemHeight = 15;
            listBoxLinks.SelectedIndexChanged += listBoxLinks_SelectedIndexChanged;
            listBoxLinks.Format += listBoxLinks_Format;
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelTitle.Location = new Point(248, 12);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(39, 15);
            labelTitle.TabIndex = 20;
            labelTitle.AutoSize = true;
            labelTitle.Text = "Title";
            // 
            // textBoxTitle
            // 
            textBoxTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxTitle.Location = new Point(248, 30);
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new Size(424, 23);
            textBoxTitle.TabIndex = 3;
            textBoxTitle.TextChanged += textBox_TextChanged;
            // 
            // labelDescription
            // 
            labelDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelDescription.Location = new Point(248, 64);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(67, 15);
            labelDescription.TabIndex = 21;
            labelDescription.AutoSize = true;
            labelDescription.Text = "Description";
            // 
            // textBoxDescription
            // 
            textBoxDescription.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxDescription.Location = new Point(248, 82);
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(424, 179);
            textBoxDescription.TabIndex = 4;
            textBoxDescription.Multiline = true;
            textBoxDescription.ScrollBars = ScrollBars.Vertical;
            textBoxDescription.TextChanged += textBox_TextChanged;
            // 
            // labelLink
            // 
            labelLink.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelLink.Location = new Point(248, 272);
            labelLink.Name = "labelLink";
            labelLink.Size = new Size(52, 15);
            labelLink.TabIndex = 22;
            labelLink.AutoSize = true;
            labelLink.Text = "Link";
            // 
            // textBoxLink
            // 
            textBoxLink.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxLink.Location = new Point(248, 290);
            textBoxLink.Name = "textBoxLink";
            textBoxLink.Size = new Size(340, 23);
            textBoxLink.TabIndex = 5;
            textBoxLink.TextChanged += textBox_TextChanged;
            // 
            // buttonOpen
            // 
            buttonOpen.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonOpen.Location = new Point(594, 289);
            buttonOpen.Name = "buttonOpen";
            buttonOpen.Size = new Size(78, 25);
            buttonOpen.TabIndex = 6;
            buttonOpen.Text = "Open";
            buttonOpen.UseVisualStyleBackColor = true;
            buttonOpen.Click += buttonOpen_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAdd.Location = new Point(12, 341);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(107, 32);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Add new";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDelete.Location = new Point(125, 341);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(107, 32);
            buttonDelete.TabIndex = 2;
            buttonDelete.BackColor = Color.Firebrick;
            buttonDelete.FlatStyle = FlatStyle.Flat;
            buttonDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonDelete.ForeColor = Color.White;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonSave.Location = new Point(478, 341);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 32);
            buttonSave.TabIndex = 7;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Location = new Point(578, 341);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 32);
            buttonCancel.TabIndex = 8;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // EditLinks
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(684, 385);
            Controls.Add(listBoxLinks);
            Controls.Add(labelTitle);
            Controls.Add(textBoxTitle);
            Controls.Add(labelDescription);
            Controls.Add(textBoxDescription);
            Controls.Add(labelLink);
            Controls.Add(textBoxLink);
            Controls.Add(buttonOpen);
            Controls.Add(buttonAdd);
            Controls.Add(buttonDelete);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            MinimumSize = new Size(560, 340);
            Name = "EditLinks";
            ShowIcon = false;
            Text = "Edit links";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxLinks;
        private Label labelTitle;
        private TextBox textBoxTitle;
        private Label labelDescription;
        private TextBox textBoxDescription;
        private Label labelLink;
        private TextBox textBoxLink;
        private Button buttonOpen;
        private Button buttonAdd;
        private Button buttonDelete;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
