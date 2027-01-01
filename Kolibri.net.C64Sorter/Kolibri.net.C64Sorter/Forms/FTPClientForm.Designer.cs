namespace Kolibri.net.C64Sorter.Forms
{
    partial class FTPClientForm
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
            components = new System.ComponentModel.Container();
            panelConnect = new TableLayoutPanel();
            labelHost = new Label();
            labelUser = new Label();
            labelPassword = new Label();
            textBoxHost = new TextBox();
            textBoxUser = new TextBox();
            textBoxPassword = new TextBox();
            textBoxLocal = new TextBox();
            textBoxRemote = new TextBox();
            buttonConnect = new Button();
            splitContainer = new SplitContainer();
            imageList = new ImageList(components);
            contextMenuLocal = new ContextMenuStrip(components);
            menuLocalExplorer = new ToolStripMenuItem();
            menuLocalOpen = new ToolStripMenuItem();
            menuLocalDelete = new ToolStripMenuItem();
            menuLocalSeparator = new ToolStripSeparator();
            menuLocalGeos = new ToolStripMenuItem();
            menuLocalUploadCfg = new ToolStripMenuItem();
            toolStripLocal = new ToolStrip();
            listLocal = new ListView();
            columnLocalName = new ColumnHeader();
            columnLocalSize = new ColumnHeader();
            columnLocalModified = new ColumnHeader();
            toolStripRemote = new ToolStrip();
            listRemote = new ListView();
            columnRemoteName = new ColumnHeader();
            columnRemoteSize = new ColumnHeader();
            columnRemoteModified = new ColumnHeader();
            buttonLocalUp = new ToolStripButton();
            buttonLocalRefresh = new ToolStripButton();
            buttonLocalBrowse = new ToolStripButton();
            buttonUpload = new ToolStripButton();
            buttonDownload = new ToolStripButton();
            buttonRemoteUp = new ToolStripButton();
            buttonRemoteRefresh = new ToolStripButton();
            buttonNewFolder = new ToolStripButton();
            buttonRename = new ToolStripButton();
            buttonDelete = new ToolStripButton();
            buttonGeos = new ToolStripButton();
            statusStrip = new StatusStrip();
            labelStatus = new ToolStripStatusLabel();
            progressBar = new ToolStripProgressBar();
            buttonCancel = new ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            SuspendLayout();
            // 
            // panelConnect
            // 
            panelConnect.AutoSize = true;
            panelConnect.ColumnCount = 7;
            panelConnect.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelConnect.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panelConnect.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelConnect.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panelConnect.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelConnect.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panelConnect.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelConnect.RowCount = 1;
            panelConnect.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelConnect.Controls.Add(labelHost, 0, 0);
            panelConnect.Controls.Add(textBoxHost, 1, 0);
            panelConnect.Controls.Add(labelUser, 2, 0);
            panelConnect.Controls.Add(textBoxUser, 3, 0);
            panelConnect.Controls.Add(labelPassword, 4, 0);
            panelConnect.Controls.Add(textBoxPassword, 5, 0);
            panelConnect.Controls.Add(buttonConnect, 6, 0);
            panelConnect.Dock = DockStyle.Top;
            panelConnect.Name = "panelConnect";
            panelConnect.Padding = new Padding(4);
            // 
            // labelHost
            // 
            labelHost.Anchor = AnchorStyles.Left;
            labelHost.AutoSize = true;
            labelHost.Name = "labelHost";
            labelHost.Text = "Host";
            // 
            // labelUser
            // 
            labelUser.Anchor = AnchorStyles.Left;
            labelUser.AutoSize = true;
            labelUser.Name = "labelUser";
            labelUser.Text = "User";
            // 
            // labelPassword
            // 
            labelPassword.Anchor = AnchorStyles.Left;
            labelPassword.AutoSize = true;
            labelPassword.Name = "labelPassword";
            labelPassword.Text = "Password";
            // 
            // textBoxHost
            // 
            textBoxHost.Dock = DockStyle.Fill;
            textBoxHost.Name = "textBoxHost";
            textBoxHost.PlaceholderText = "192.168.1.64";
            textBoxHost.TabIndex = 0;
            // 
            // textBoxUser
            // 
            textBoxUser.Dock = DockStyle.Fill;
            textBoxUser.Name = "textBoxUser";
            textBoxUser.PlaceholderText = "anonymous";
            textBoxUser.TabIndex = 1;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Dock = DockStyle.Fill;
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PlaceholderText = "(blank)";
            textBoxPassword.TabIndex = 2;
            textBoxPassword.UseSystemPasswordChar = true;
            // 
            // buttonConnect
            // 
            buttonConnect.Name = "buttonConnect";
            buttonConnect.Text = "Connect";
            buttonConnect.AutoSize = true;
            buttonConnect.TabIndex = 3;
            buttonConnect.UseVisualStyleBackColor = true;
            buttonConnect.Click += buttonConnect_Click;
            // 
            // imageList
            // 
            imageList.ColorDepth = ColorDepth.Depth32Bit;
            imageList.ImageSize = new Size(16, 16);
            imageList.Images.Add("folder", SystemIcons.GetStockIcon(StockIconId.Folder, StockIconOptions.SmallIcon));
            imageList.Images.Add("file", SystemIcons.GetStockIcon(StockIconId.DocumentNoAssociation, StockIconOptions.SmallIcon));
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Name = "splitContainer";
            splitContainer.Panel2.AllowDrop = true;
            splitContainer.Panel2.DragEnter += panelRemote_DragEnter;
            splitContainer.Panel2.DragDrop += panelRemote_DragDrop;
            splitContainer.Size = new Size(1000, 450);
            splitContainer.SplitterDistance = 490;
            splitContainer.Panel1.Controls.Add(listLocal);
            splitContainer.Panel1.Controls.Add(textBoxLocal);
            splitContainer.Panel1.Controls.Add(toolStripLocal);
            splitContainer.Panel2.Controls.Add(listRemote);
            splitContainer.Panel2.Controls.Add(textBoxRemote);
            splitContainer.Panel2.Controls.Add(toolStripRemote);
            // 
            // toolStripLocal
            // 
            toolStripLocal.GripStyle = ToolStripGripStyle.Hidden;
            toolStripLocal.Items.AddRange(new ToolStripItem[] { buttonLocalUp, buttonLocalRefresh, buttonLocalBrowse, buttonUpload });
            toolStripLocal.Name = "toolStripLocal";
            // 
            // buttonLocalUp
            // 
            buttonLocalUp.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonLocalUp.Name = "buttonLocalUp";
            buttonLocalUp.Text = "Up";
            buttonLocalUp.ToolTipText = "Parent folder (Backspace)";
            buttonLocalUp.Click += buttonLocalUp_Click;
            // 
            // buttonLocalRefresh
            // 
            buttonLocalRefresh.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonLocalRefresh.Name = "buttonLocalRefresh";
            buttonLocalRefresh.Text = "Refresh";
            buttonLocalRefresh.ToolTipText = "F5";
            buttonLocalRefresh.Click += buttonLocalRefresh_Click;
            // 
            // buttonLocalBrowse
            // 
            buttonLocalBrowse.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonLocalBrowse.Name = "buttonLocalBrowse";
            buttonLocalBrowse.Text = "Browse...";
            buttonLocalBrowse.ToolTipText = "Choose local folder";
            buttonLocalBrowse.Click += buttonLocalBrowse_Click;
            // 
            // buttonUpload
            // 
            buttonUpload.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonUpload.Name = "buttonUpload";
            buttonUpload.Text = "Upload →";
            buttonUpload.ToolTipText = "Send the selected files and folders to the FTP server";
            buttonUpload.Click += buttonUpload_Click;
            // 
            // textBoxLocal
            // 
            textBoxLocal.Dock = DockStyle.Top;
            textBoxLocal.Name = "textBoxLocal";
            textBoxLocal.KeyDown += textBoxLocal_KeyDown;
            // 
            // contextMenuLocal
            // 
            contextMenuLocal.Items.AddRange(new ToolStripItem[] { menuLocalExplorer, menuLocalOpen, menuLocalDelete, menuLocalSeparator, menuLocalGeos, menuLocalUploadCfg });
            contextMenuLocal.Name = "contextMenuLocal";
            contextMenuLocal.Opening += contextMenuLocal_Opening;
            // 
            // menuLocalExplorer
            // 
            menuLocalExplorer.Name = "menuLocalExplorer";
            menuLocalExplorer.Text = "Explorer here";
            menuLocalExplorer.Click += menuLocalExplorer_Click;
            // 
            // menuLocalOpen
            // 
            menuLocalOpen.Name = "menuLocalOpen";
            menuLocalOpen.Text = "Open";
            menuLocalOpen.Click += menuLocalOpen_Click;
            // 
            // menuLocalSeparator
            // 
            menuLocalSeparator.Name = "menuLocalSeparator";
            // 
            // menuLocalGeos
            // 
            menuLocalGeos.Name = "menuLocalGeos";
            menuLocalGeos.Text = "GEOS disk as TXT/RTF";
            menuLocalGeos.Click += menuLocalGeos_Click;
            // 
            // menuLocalUploadCfg
            // 
            menuLocalUploadCfg.Name = "menuLocalUploadCfg";
            menuLocalUploadCfg.Text = "Upload local cfg file";
            menuLocalUploadCfg.ToolTipText = "Apply the settings in this file to the C64";
            menuLocalUploadCfg.Click += menuLocalUploadCfg_Click;
            // 
            // menuLocalDelete
            // 
            menuLocalDelete.Name = "menuLocalDelete";
            menuLocalDelete.Text = "Delete";
            menuLocalDelete.Click += menuLocalDelete_Click;
            // 
            // listLocal
            // 
            listLocal.ContextMenuStrip = contextMenuLocal;
            listLocal.AllowDrop = true;
            listLocal.Columns.AddRange(new ColumnHeader[] { columnLocalName, columnLocalSize, columnLocalModified });
            listLocal.Dock = DockStyle.Fill;
            listLocal.FullRowSelect = true;
            listLocal.HideSelection = false;
            listLocal.Name = "listLocal";
            listLocal.SmallImageList = imageList;
            listLocal.UseCompatibleStateImageBehavior = false;
            listLocal.View = View.Details;
            listLocal.ItemActivate += listLocal_ItemActivate;
            listLocal.KeyDown += listLocal_KeyDown;
            listLocal.ColumnClick += list_ColumnClick;
            listLocal.ItemDrag += listLocal_ItemDrag;
            listLocal.DragEnter += listLocal_DragEnter;
            listLocal.DragDrop += listLocal_DragDrop;
            columnLocalName.Text = "Name";
            columnLocalName.Width = 250;
            columnLocalSize.Text = "Size";
            columnLocalSize.Width = 80;
            columnLocalModified.Text = "Modified";
            columnLocalModified.Width = 125;
            columnLocalSize.TextAlign = HorizontalAlignment.Right;
            // 
            // toolStripRemote
            // 
            toolStripRemote.GripStyle = ToolStripGripStyle.Hidden;
            toolStripRemote.Items.AddRange(new ToolStripItem[] { buttonDownload, buttonRemoteUp, buttonRemoteRefresh, buttonNewFolder, buttonRename, buttonDelete, buttonGeos });
            toolStripRemote.Name = "toolStripRemote";
            // 
            // buttonDownload
            // 
            buttonDownload.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonDownload.Name = "buttonDownload";
            buttonDownload.Text = "← Download";
            buttonDownload.ToolTipText = "Fetch the selected files and folders";
            buttonDownload.Click += buttonDownload_Click;
            // 
            // buttonRemoteUp
            // 
            buttonRemoteUp.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonRemoteUp.Name = "buttonRemoteUp";
            buttonRemoteUp.Text = "Up";
            buttonRemoteUp.ToolTipText = "Parent folder (Backspace)";
            buttonRemoteUp.Click += buttonRemoteUp_Click;
            // 
            // buttonRemoteRefresh
            // 
            buttonRemoteRefresh.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonRemoteRefresh.Name = "buttonRemoteRefresh";
            buttonRemoteRefresh.Text = "Refresh";
            buttonRemoteRefresh.ToolTipText = "F5";
            buttonRemoteRefresh.Click += buttonRemoteRefresh_Click;
            // 
            // buttonNewFolder
            // 
            buttonNewFolder.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonNewFolder.Name = "buttonNewFolder";
            buttonNewFolder.Text = "New folder";
            buttonNewFolder.ToolTipText = "Create a folder on the FTP server";
            buttonNewFolder.Click += buttonNewFolder_Click;
            // 
            // buttonRename
            // 
            buttonRename.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonRename.Name = "buttonRename";
            buttonRename.Text = "Rename";
            buttonRename.ToolTipText = "F2";
            buttonRename.Click += buttonRename_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Text = "Delete";
            buttonDelete.ToolTipText = "Del";
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonGeos
            // 
            buttonGeos.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonGeos.Name = "buttonGeos";
            buttonGeos.Text = "GEOS text...";
            buttonGeos.ToolTipText = "Show the geoWrite documents on the selected disk image (D64, D71, D81)";
            buttonGeos.Click += buttonGeos_Click;
            // 
            // textBoxRemote
            // 
            textBoxRemote.Dock = DockStyle.Top;
            textBoxRemote.Name = "textBoxRemote";
            textBoxRemote.KeyDown += textBoxRemote_KeyDown;
            // 
            // listRemote
            // 
            listRemote.Columns.AddRange(new ColumnHeader[] { columnRemoteName, columnRemoteSize, columnRemoteModified });
            listRemote.Dock = DockStyle.Fill;
            listRemote.FullRowSelect = true;
            listRemote.HideSelection = false;
            listRemote.Name = "listRemote";
            listRemote.SmallImageList = imageList;
            listRemote.UseCompatibleStateImageBehavior = false;
            listRemote.View = View.Details;
            listRemote.ItemActivate += listRemote_ItemActivate;
            listRemote.KeyDown += listRemote_KeyDown;
            listRemote.ColumnClick += list_ColumnClick;
            listRemote.ItemDrag += listRemote_ItemDrag;
            columnRemoteName.Text = "Name";
            columnRemoteName.Width = 250;
            columnRemoteSize.Text = "Size";
            columnRemoteSize.Width = 80;
            columnRemoteModified.Text = "Modified";
            columnRemoteModified.Width = 125;
            columnRemoteSize.TextAlign = HorizontalAlignment.Right;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { labelStatus, progressBar, buttonCancel });
            statusStrip.Name = "statusStrip";
            labelStatus.Name = "labelStatus";
            labelStatus.Spring = true;
            labelStatus.TextAlign = ContentAlignment.MiddleLeft;
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(180, 16);
            buttonCancel.DisplayStyle = ToolStripItemDisplayStyle.Text;
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Text = "Cancel";
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FTPClientForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 510);
            Controls.Add(splitContainer);
            Controls.Add(panelConnect);
            Controls.Add(statusStrip);
            MinimumSize = new Size(640, 360);
            AllowDrop = true;
            DragEnter += FTPClientForm_DragEnter;
            Name = "FTPClientForm";
            Text = "FTP Client";
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel panelConnect;
        private Label labelHost;
        private Label labelUser;
        private Label labelPassword;
        private TextBox textBoxHost;
        private TextBox textBoxUser;
        private TextBox textBoxPassword;
        private TextBox textBoxLocal;
        private TextBox textBoxRemote;
        private Button buttonConnect;
        private SplitContainer splitContainer;
        private ImageList imageList;
        private ContextMenuStrip contextMenuLocal;
        private ToolStripMenuItem menuLocalExplorer;
        private ToolStripMenuItem menuLocalOpen;
        private ToolStripMenuItem menuLocalDelete;
        private ToolStripSeparator menuLocalSeparator;
        private ToolStripMenuItem menuLocalGeos;
        private ToolStripMenuItem menuLocalUploadCfg;
        private ToolStrip toolStripLocal;
        private ListView listLocal;
        private ColumnHeader columnLocalName;
        private ColumnHeader columnLocalSize;
        private ColumnHeader columnLocalModified;
        private ToolStrip toolStripRemote;
        private ListView listRemote;
        private ColumnHeader columnRemoteName;
        private ColumnHeader columnRemoteSize;
        private ColumnHeader columnRemoteModified;
        private ToolStripButton buttonLocalUp;
        private ToolStripButton buttonLocalRefresh;
        private ToolStripButton buttonLocalBrowse;
        private ToolStripButton buttonUpload;
        private ToolStripButton buttonDownload;
        private ToolStripButton buttonRemoteUp;
        private ToolStripButton buttonRemoteRefresh;
        private ToolStripButton buttonNewFolder;
        private ToolStripButton buttonRename;
        private ToolStripButton buttonDelete;
        private ToolStripButton buttonGeos;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel labelStatus;
        private ToolStripProgressBar progressBar;
        private ToolStripButton buttonCancel;
    }
}
