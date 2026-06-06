namespace Lab30
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblRemotePath;
        private System.Windows.Forms.Label lblDownloadFolder;

        private System.Windows.Forms.TextBox tbHost;
        private System.Windows.Forms.TextBox tbUser;
        private System.Windows.Forms.TextBox tbPass;
        private System.Windows.Forms.TextBox tbRemotePath;
        private System.Windows.Forms.TextBox tbDownloadFolder;

        private System.Windows.Forms.CheckBox chkPassive;
        private System.Windows.Forms.CheckBox chkBinary;
        private System.Windows.Forms.CheckBox chkFullView;

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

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
            this.lblDownloadFolder = new System.Windows.Forms.Label();
            this.tbHost = new System.Windows.Forms.TextBox();
            this.tbUser = new System.Windows.Forms.TextBox();
            this.tbPass = new System.Windows.Forms.TextBox();
            this.tbRemotePath = new System.Windows.Forms.TextBox();
            this.tbDownloadFolder = new System.Windows.Forms.TextBox();
            this.chkPassive = new System.Windows.Forms.CheckBox();
            this.chkBinary = new System.Windows.Forms.CheckBox();
            this.chkFullView = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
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
            this.lblUser.Location = new System.Drawing.Point(15, 45);
            this.lblUser.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(68, 13);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "Користувач:";
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Location = new System.Drawing.Point(15, 73);
            this.lblPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(48, 13);
            this.lblPass.TabIndex = 4;
            this.lblPass.Text = "Пароль:";
            // 
            // lblRemotePath
            // 
            this.lblRemotePath.AutoSize = true;
            this.lblRemotePath.Location = new System.Drawing.Point(8, 150);
            this.lblRemotePath.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRemotePath.Name = "lblRemotePath";
            this.lblRemotePath.Size = new System.Drawing.Size(95, 13);
            this.lblRemotePath.TabIndex = 9;
            this.lblRemotePath.Text = "Віддалений шлях:";
            // 
            // lblDownloadFolder
            // 
            this.lblDownloadFolder.AutoSize = true;
            this.lblDownloadFolder.Location = new System.Drawing.Point(9, 187);
            this.lblDownloadFolder.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDownloadFolder.Name = "lblDownloadFolder";
            this.lblDownloadFolder.Size = new System.Drawing.Size(118, 13);
            this.lblDownloadFolder.TabIndex = 11;
            this.lblDownloadFolder.Text = "Папка завантаження:";
            // 
            // tbHost
            // 
            this.tbHost.Location = new System.Drawing.Point(120, 14);
            this.tbHost.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbHost.Name = "tbHost";
            this.tbHost.Size = new System.Drawing.Size(188, 20);
            this.tbHost.TabIndex = 1;
            // 
            // tbUser
            // 
            this.tbUser.Location = new System.Drawing.Point(120, 42);
            this.tbUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbUser.Name = "tbUser";
            this.tbUser.Size = new System.Drawing.Size(188, 20);
            this.tbUser.TabIndex = 3;
            // 
            // tbPass
            // 
            this.tbPass.Location = new System.Drawing.Point(120, 71);
            this.tbPass.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbPass.Name = "tbPass";
            this.tbPass.Size = new System.Drawing.Size(188, 20);
            this.tbPass.TabIndex = 5;
            this.tbPass.UseSystemPasswordChar = true;
            // 
            // tbRemotePath
            // 
            this.tbRemotePath.Location = new System.Drawing.Point(11, 165);
            this.tbRemotePath.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbRemotePath.Name = "tbRemotePath";
            this.tbRemotePath.Size = new System.Drawing.Size(188, 20);
            this.tbRemotePath.TabIndex = 10;
            // 
            // tbDownloadFolder
            // 
            this.tbDownloadFolder.Location = new System.Drawing.Point(12, 202);
            this.tbDownloadFolder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbDownloadFolder.Name = "tbDownloadFolder";
            this.tbDownloadFolder.Size = new System.Drawing.Size(188, 20);
            this.tbDownloadFolder.TabIndex = 12;
            // 
            // chkPassive
            // 
            this.chkPassive.AutoSize = true;
            this.chkPassive.Location = new System.Drawing.Point(120, 102);
            this.chkPassive.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkPassive.Name = "chkPassive";
            this.chkPassive.Size = new System.Drawing.Size(63, 17);
            this.chkPassive.TabIndex = 6;
            this.chkPassive.Text = "Passive";
            this.chkPassive.UseVisualStyleBackColor = true;
            // 
            // chkBinary
            // 
            this.chkBinary.AutoSize = true;
            this.chkBinary.Location = new System.Drawing.Point(195, 102);
            this.chkBinary.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkBinary.Name = "chkBinary";
            this.chkBinary.Size = new System.Drawing.Size(55, 17);
            this.chkBinary.TabIndex = 7;
            this.chkBinary.Text = "Binary";
            this.chkBinary.UseVisualStyleBackColor = true;
            // 
            // chkFullView
            // 
            this.chkFullView.AutoSize = true;
            this.chkFullView.Location = new System.Drawing.Point(120, 123);
            this.chkFullView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkFullView.Name = "chkFullView";
            this.chkFullView.Size = new System.Drawing.Size(102, 17);
            this.chkFullView.TabIndex = 8;
            this.chkFullView.Text = "Повний вигляд";
            this.chkFullView.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(165, 226);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(72, 23);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Зберегти";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(240, 226);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(68, 23);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Скасувати";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(330, 260);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tbDownloadFolder);
            this.Controls.Add(this.lblDownloadFolder);
            this.Controls.Add(this.tbRemotePath);
            this.Controls.Add(this.lblRemotePath);
            this.Controls.Add(this.chkFullView);
            this.Controls.Add(this.chkBinary);
            this.Controls.Add(this.chkPassive);
            this.Controls.Add(this.tbPass);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.tbUser);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.tbHost);
            this.Controls.Add(this.lblHost);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Налаштування FTP клієнта";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}