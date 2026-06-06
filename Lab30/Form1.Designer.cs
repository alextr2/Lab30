namespace Lab30
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblRemotePath;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblNewName;
        private System.Windows.Forms.Label lblDownloadFolder;

        private System.Windows.Forms.TextBox tbHost;
        private System.Windows.Forms.TextBox tbUser;
        private System.Windows.Forms.TextBox tbPass;
        private System.Windows.Forms.TextBox tbRemotePath;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.TextBox tbNewName;
        private System.Windows.Forms.TextBox tbDownloadFolder;

        private System.Windows.Forms.CheckBox chkPassive;
        private System.Windows.Forms.CheckBox chkBinary;
        private System.Windows.Forms.CheckBox chkFullView;

        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnListShort;
        private System.Windows.Forms.Button btnListFull;
        private System.Windows.Forms.Button btnCreateDir;
        private System.Windows.Forms.Button btnDeleteDir;
        private System.Windows.Forms.Button btnDeleteFile;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.Button btnUploadMany;
        private System.Windows.Forms.Button btnUploadFolder;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.Button btnAppend;
        private System.Windows.Forms.Button btnRename;
        private System.Windows.Forms.Button btnSize;
        private System.Windows.Forms.Button btnDate;
        private System.Windows.Forms.Button btnSettings;

        private System.Windows.Forms.ListBox lbItems;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;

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
            this.lblHost = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblPass = new System.Windows.Forms.Label();
            this.lblRemotePath = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblNewName = new System.Windows.Forms.Label();
            this.lblDownloadFolder = new System.Windows.Forms.Label();
            this.tbHost = new System.Windows.Forms.TextBox();
            this.tbUser = new System.Windows.Forms.TextBox();
            this.tbPass = new System.Windows.Forms.TextBox();
            this.tbRemotePath = new System.Windows.Forms.TextBox();
            this.tbName = new System.Windows.Forms.TextBox();
            this.tbNewName = new System.Windows.Forms.TextBox();
            this.tbDownloadFolder = new System.Windows.Forms.TextBox();
            this.chkPassive = new System.Windows.Forms.CheckBox();
            this.chkBinary = new System.Windows.Forms.CheckBox();
            this.chkFullView = new System.Windows.Forms.CheckBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnListShort = new System.Windows.Forms.Button();
            this.btnListFull = new System.Windows.Forms.Button();
            this.btnCreateDir = new System.Windows.Forms.Button();
            this.btnDeleteDir = new System.Windows.Forms.Button();
            this.btnDeleteFile = new System.Windows.Forms.Button();
            this.btnUpload = new System.Windows.Forms.Button();
            this.btnUploadMany = new System.Windows.Forms.Button();
            this.btnUploadFolder = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnAppend = new System.Windows.Forms.Button();
            this.btnRename = new System.Windows.Forms.Button();
            this.btnSize = new System.Windows.Forms.Button();
            this.btnDate = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.lbItems = new System.Windows.Forms.ListBox();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // lblHost
            // 
            this.lblHost.AutoSize = true;
            this.lblHost.Location = new System.Drawing.Point(15, 16);
            this.lblHost.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHost.Name = "lblHost";
            this.lblHost.Size = new System.Drawing.Size(32, 13);
            this.lblHost.TabIndex = 0;
            this.lblHost.Text = "Host:";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(15, 41);
            this.lblUser.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(68, 13);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "Користувач:";
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Location = new System.Drawing.Point(15, 65);
            this.lblPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(48, 13);
            this.lblPass.TabIndex = 4;
            this.lblPass.Text = "Пароль:";
            // 
            // lblRemotePath
            // 
            this.lblRemotePath.AutoSize = true;
            this.lblRemotePath.Location = new System.Drawing.Point(15, 98);
            this.lblRemotePath.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRemotePath.Name = "lblRemotePath";
            this.lblRemotePath.Size = new System.Drawing.Size(95, 13);
            this.lblRemotePath.TabIndex = 10;
            this.lblRemotePath.Text = "Віддалений шлях:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 122);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(84, 13);
            this.lblName.TabIndex = 12;
            this.lblName.Text = "Файл/каталог:";
            // 
            // lblNewName
            // 
            this.lblNewName.AutoSize = true;
            this.lblNewName.Location = new System.Drawing.Point(15, 146);
            this.lblNewName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNewName.Name = "lblNewName";
            this.lblNewName.Size = new System.Drawing.Size(57, 13);
            this.lblNewName.TabIndex = 14;
            this.lblNewName.Text = "Нове ім\'я:";
            // 
            // lblDownloadFolder
            // 
            this.lblDownloadFolder.AutoSize = true;
            this.lblDownloadFolder.Location = new System.Drawing.Point(15, 171);
            this.lblDownloadFolder.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDownloadFolder.Name = "lblDownloadFolder";
            this.lblDownloadFolder.Size = new System.Drawing.Size(118, 13);
            this.lblDownloadFolder.TabIndex = 16;
            this.lblDownloadFolder.Text = "Папка завантаження:";
            // 
            // tbHost
            // 
            this.tbHost.Location = new System.Drawing.Point(105, 14);
            this.tbHost.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbHost.Name = "tbHost";
            this.tbHost.Size = new System.Drawing.Size(226, 20);
            this.tbHost.TabIndex = 1;
            this.tbHost.Text = "ftp://127.0.0.1/";
            // 
            // tbUser
            // 
            this.tbUser.Location = new System.Drawing.Point(105, 38);
            this.tbUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbUser.Name = "tbUser";
            this.tbUser.Size = new System.Drawing.Size(226, 20);
            this.tbUser.TabIndex = 3;
            // 
            // tbPass
            // 
            this.tbPass.Location = new System.Drawing.Point(105, 63);
            this.tbPass.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbPass.Name = "tbPass";
            this.tbPass.Size = new System.Drawing.Size(226, 20);
            this.tbPass.TabIndex = 5;
            this.tbPass.UseSystemPasswordChar = true;
            // 
            // tbRemotePath
            // 
            this.tbRemotePath.Location = new System.Drawing.Point(105, 95);
            this.tbRemotePath.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbRemotePath.Name = "tbRemotePath";
            this.tbRemotePath.Size = new System.Drawing.Size(226, 20);
            this.tbRemotePath.TabIndex = 11;
            this.tbRemotePath.Text = "/";
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(105, 119);
            this.tbName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(226, 20);
            this.tbName.TabIndex = 13;
            // 
            // tbNewName
            // 
            this.tbNewName.Location = new System.Drawing.Point(105, 144);
            this.tbNewName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbNewName.Name = "tbNewName";
            this.tbNewName.Size = new System.Drawing.Size(226, 20);
            this.tbNewName.TabIndex = 15;
            // 
            // tbDownloadFolder
            // 
            this.tbDownloadFolder.Location = new System.Drawing.Point(137, 168);
            this.tbDownloadFolder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbDownloadFolder.Name = "tbDownloadFolder";
            this.tbDownloadFolder.Size = new System.Drawing.Size(194, 20);
            this.tbDownloadFolder.TabIndex = 17;
            this.tbDownloadFolder.Text = "Downloads";
            // 
            // chkPassive
            // 
            this.chkPassive.AutoSize = true;
            this.chkPassive.Location = new System.Drawing.Point(345, 49);
            this.chkPassive.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkPassive.Name = "chkPassive";
            this.chkPassive.Size = new System.Drawing.Size(63, 17);
            this.chkPassive.TabIndex = 7;
            this.chkPassive.Text = "Passive";
            this.chkPassive.UseVisualStyleBackColor = true;
            // 
            // chkBinary
            // 
            this.chkBinary.AutoSize = true;
            this.chkBinary.Location = new System.Drawing.Point(420, 49);
            this.chkBinary.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkBinary.Name = "chkBinary";
            this.chkBinary.Size = new System.Drawing.Size(55, 17);
            this.chkBinary.TabIndex = 8;
            this.chkBinary.Text = "Binary";
            this.chkBinary.UseVisualStyleBackColor = true;
            // 
            // chkFullView
            // 
            this.chkFullView.AutoSize = true;
            this.chkFullView.Location = new System.Drawing.Point(345, 70);
            this.chkFullView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkFullView.Name = "chkFullView";
            this.chkFullView.Size = new System.Drawing.Size(102, 17);
            this.chkFullView.TabIndex = 9;
            this.chkFullView.Text = "Повний вигляд";
            this.chkFullView.UseVisualStyleBackColor = true;
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(345, 14);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(135, 28);
            this.btnConnect.TabIndex = 6;
            this.btnConnect.Text = "Підключитися";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnListShort
            // 
            this.btnListShort.Location = new System.Drawing.Point(345, 95);
            this.btnListShort.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnListShort.Name = "btnListShort";
            this.btnListShort.Size = new System.Drawing.Size(135, 24);
            this.btnListShort.TabIndex = 18;
            this.btnListShort.Text = "NLIST";
            this.btnListShort.UseVisualStyleBackColor = true;
            this.btnListShort.Click += new System.EventHandler(this.btnListShort_Click);
            // 
            // btnListFull
            // 
            this.btnListFull.Location = new System.Drawing.Point(345, 124);
            this.btnListFull.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnListFull.Name = "btnListFull";
            this.btnListFull.Size = new System.Drawing.Size(135, 24);
            this.btnListFull.TabIndex = 19;
            this.btnListFull.Text = "LIST";
            this.btnListFull.UseVisualStyleBackColor = true;
            this.btnListFull.Click += new System.EventHandler(this.btnListFull_Click);
            // 
            // btnCreateDir
            // 
            this.btnCreateDir.Location = new System.Drawing.Point(15, 203);
            this.btnCreateDir.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCreateDir.Name = "btnCreateDir";
            this.btnCreateDir.Size = new System.Drawing.Size(90, 24);
            this.btnCreateDir.TabIndex = 20;
            this.btnCreateDir.Text = "MKD";
            this.btnCreateDir.UseVisualStyleBackColor = true;
            this.btnCreateDir.Click += new System.EventHandler(this.btnCreateDir_Click);
            // 
            // btnDeleteDir
            // 
            this.btnDeleteDir.Location = new System.Drawing.Point(112, 203);
            this.btnDeleteDir.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeleteDir.Name = "btnDeleteDir";
            this.btnDeleteDir.Size = new System.Drawing.Size(90, 24);
            this.btnDeleteDir.TabIndex = 21;
            this.btnDeleteDir.Text = "RMD";
            this.btnDeleteDir.UseVisualStyleBackColor = true;
            this.btnDeleteDir.Click += new System.EventHandler(this.btnDeleteDir_Click);
            // 
            // btnDeleteFile
            // 
            this.btnDeleteFile.Location = new System.Drawing.Point(210, 203);
            this.btnDeleteFile.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeleteFile.Name = "btnDeleteFile";
            this.btnDeleteFile.Size = new System.Drawing.Size(90, 24);
            this.btnDeleteFile.TabIndex = 22;
            this.btnDeleteFile.Text = "DELE";
            this.btnDeleteFile.UseVisualStyleBackColor = true;
            this.btnDeleteFile.Click += new System.EventHandler(this.btnDeleteFile_Click);
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(308, 203);
            this.btnUpload.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(82, 24);
            this.btnUpload.TabIndex = 23;
            this.btnUpload.Text = "STOR";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // btnUploadMany
            // 
            this.btnUploadMany.Location = new System.Drawing.Point(308, 232);
            this.btnUploadMany.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUploadMany.Name = "btnUploadMany";
            this.btnUploadMany.Size = new System.Drawing.Size(128, 24);
            this.btnUploadMany.TabIndex = 29;
            this.btnUploadMany.Text = "Група файлів";
            this.btnUploadMany.UseVisualStyleBackColor = true;
            this.btnUploadMany.Click += new System.EventHandler(this.btnUploadMany_Click);
            // 
            // btnUploadFolder
            // 
            this.btnUploadFolder.Location = new System.Drawing.Point(442, 232);
            this.btnUploadFolder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUploadFolder.Name = "btnUploadFolder";
            this.btnUploadFolder.Size = new System.Drawing.Size(128, 24);
            this.btnUploadFolder.TabIndex = 30;
            this.btnUploadFolder.Text = "Каталог з файлами";
            this.btnUploadFolder.UseVisualStyleBackColor = true;
            this.btnUploadFolder.Click += new System.EventHandler(this.btnUploadFolder_Click);
            // 
            // btnDownload
            // 
            this.btnDownload.Location = new System.Drawing.Point(488, 203);
            this.btnDownload.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(82, 24);
            this.btnDownload.TabIndex = 25;
            this.btnDownload.Text = "RETR";
            this.btnDownload.UseVisualStyleBackColor = true;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // btnAppend
            // 
            this.btnAppend.Location = new System.Drawing.Point(398, 203);
            this.btnAppend.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAppend.Name = "btnAppend";
            this.btnAppend.Size = new System.Drawing.Size(82, 24);
            this.btnAppend.TabIndex = 24;
            this.btnAppend.Text = "APPE";
            this.btnAppend.UseVisualStyleBackColor = true;
            this.btnAppend.Click += new System.EventHandler(this.btnAppend_Click);
            // 
            // btnRename
            // 
            this.btnRename.Location = new System.Drawing.Point(15, 232);
            this.btnRename.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRename.Name = "btnRename";
            this.btnRename.Size = new System.Drawing.Size(90, 24);
            this.btnRename.TabIndex = 26;
            this.btnRename.Text = "RENAME";
            this.btnRename.UseVisualStyleBackColor = true;
            this.btnRename.Click += new System.EventHandler(this.btnRename_Click);
            // 
            // btnSize
            // 
            this.btnSize.Location = new System.Drawing.Point(112, 232);
            this.btnSize.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSize.Name = "btnSize";
            this.btnSize.Size = new System.Drawing.Size(90, 24);
            this.btnSize.TabIndex = 27;
            this.btnSize.Text = "SIZE";
            this.btnSize.UseVisualStyleBackColor = true;
            this.btnSize.Click += new System.EventHandler(this.btnSize_Click);
            // 
            // btnDate
            // 
            this.btnDate.Location = new System.Drawing.Point(210, 232);
            this.btnDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDate.Name = "btnDate";
            this.btnDate.Size = new System.Drawing.Size(90, 24);
            this.btnDate.TabIndex = 28;
            this.btnDate.Text = "MDTM";
            this.btnDate.UseVisualStyleBackColor = true;
            this.btnDate.Click += new System.EventHandler(this.btnDate_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.Location = new System.Drawing.Point(15, 262);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(135, 24);
            this.btnSettings.TabIndex = 31;
            this.btnSettings.Text = "Налаштування";
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // lbItems
            // 
            this.lbItems.FormattingEnabled = true;
            this.lbItems.Location = new System.Drawing.Point(15, 301);
            this.lbItems.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lbItems.Name = "lbItems";
            this.lbItems.Size = new System.Drawing.Size(271, 147);
            this.lbItems.TabIndex = 32;
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(300, 301);
            this.treeView1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(271, 147);
            this.treeView1.TabIndex = 33;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 464);
            this.Controls.Add(this.treeView1);
            this.Controls.Add(this.lbItems);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnUploadFolder);
            this.Controls.Add(this.btnUploadMany);
            this.Controls.Add(this.btnDate);
            this.Controls.Add(this.btnSize);
            this.Controls.Add(this.btnRename);
            this.Controls.Add(this.btnDownload);
            this.Controls.Add(this.btnAppend);
            this.Controls.Add(this.btnUpload);
            this.Controls.Add(this.btnDeleteFile);
            this.Controls.Add(this.btnDeleteDir);
            this.Controls.Add(this.btnCreateDir);
            this.Controls.Add(this.btnListFull);
            this.Controls.Add(this.btnListShort);
            this.Controls.Add(this.tbDownloadFolder);
            this.Controls.Add(this.lblDownloadFolder);
            this.Controls.Add(this.tbNewName);
            this.Controls.Add(this.lblNewName);
            this.Controls.Add(this.tbName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.tbRemotePath);
            this.Controls.Add(this.lblRemotePath);
            this.Controls.Add(this.chkFullView);
            this.Controls.Add(this.chkBinary);
            this.Controls.Add(this.chkPassive);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.tbPass);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.tbUser);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.tbHost);
            this.Controls.Add(this.lblHost);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FTP Client";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}