namespace Kolibri.net.C64Sorter.Forms
{
    partial class EditTools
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
            listBoxTools = new ListBox();
            labelName = new Label();
            textBoxName = new TextBox();
            labelDescription = new Label();
            textBoxDescription = new TextBox();
            labelFullPath = new Label();
            textBoxFullPath = new TextBox();
            buttonBrowse = new Button();
            buttonAdd = new Button();
            buttonDelete = new Button();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // listBoxTools
            // 
            listBoxTools.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBoxTools.Location = new Point(12, 12);
            listBoxTools.Name = "listBoxTools";
            listBoxTools.Size = new Size(220, 319);
            listBoxTools.TabIndex = 0;
            listBoxTools.FormattingEnabled = true;
            listBoxTools.IntegralHeight = false;
            listBoxTools.ItemHeight = 15;
            listBoxTools.SelectedIndexChanged += listBoxTools_SelectedIndexChanged;
            listBoxTools.Format += listBoxTools_Format;
            // 
            // labelName
            // 
            labelName.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelName.Location = new Point(248, 12);
            labelName.Name = "labelName";
            labelName.Size = new Size(39, 15);
            labelName.TabIndex = 20;
            labelName.AutoSize = true;
            labelName.Text = "Name";
            // 
            // textBoxName
            // 
            textBoxName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxName.Location = new Point(248, 30);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(424, 23);
            textBoxName.TabIndex = 3;
            textBoxName.TextChanged += textBox_TextChanged;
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
            // labelFullPath
            // 
            labelFullPath.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelFullPath.Location = new Point(248, 272);
            labelFullPath.Name = "labelFullPath";
            labelFullPath.Size = new Size(52, 15);
            labelFullPath.TabIndex = 22;
            labelFullPath.AutoSize = true;
            labelFullPath.Text = "Full path";
            // 
            // textBoxFullPath
            // 
            textBoxFullPath.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxFullPath.Location = new Point(248, 290);
            textBoxFullPath.Name = "textBoxFullPath";
            textBoxFullPath.Size = new Size(340, 23);
            textBoxFullPath.TabIndex = 5;
            textBoxFullPath.TextChanged += textBox_TextChanged;
            // 
            // buttonBrowse
            // 
            buttonBrowse.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonBrowse.Location = new Point(594, 289);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(78, 25);
            buttonBrowse.TabIndex = 6;
            buttonBrowse.Text = "Browse...";
            buttonBrowse.UseVisualStyleBackColor = true;
            buttonBrowse.Click += buttonBrowse_Click;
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
            // EditTools
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(684, 385);
            Controls.Add(listBoxTools);
            Controls.Add(labelName);
            Controls.Add(textBoxName);
            Controls.Add(labelDescription);
            Controls.Add(textBoxDescription);
            Controls.Add(labelFullPath);
            Controls.Add(textBoxFullPath);
            Controls.Add(buttonBrowse);
            Controls.Add(buttonAdd);
            Controls.Add(buttonDelete);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            MinimumSize = new Size(560, 340);
            Name = "EditTools";
            ShowIcon = false;
            Text = "Edit tools";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxTools;
        private Label labelName;
        private TextBox textBoxName;
        private Label labelDescription;
        private TextBox textBoxDescription;
        private Label labelFullPath;
        private TextBox textBoxFullPath;
        private Button buttonBrowse;
        private Button buttonAdd;
        private Button buttonDelete;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
