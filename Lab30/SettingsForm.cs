using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab30
{
    public partial class SettingsForm : Form
    {
        public FtpClientSettings Settings { get; private set; }

        public SettingsForm(FtpClientSettings settings)
        {
            InitializeComponent();

            Settings = new FtpClientSettings // Створюємо копію налаштувань, щоб не змінювати оригінал, поки користувач не натисне "Зберегти"
            {
                Host = settings.Host,
                UserName = settings.UserName,
                Password = settings.Password,
                UsePassive = settings.UsePassive,
                UseBinary = settings.UseBinary,
                FullView = settings.FullView,
                DefaultRemotePath = settings.DefaultRemotePath,
                DownloadFolder = settings.DownloadFolder
            };

            // Заповнюємо поля форми поточними налаштуваннями
            tbHost.Text = Settings.Host;
            tbUser.Text = Settings.UserName;
            tbPass.Text = Settings.Password;
            chkPassive.Checked = Settings.UsePassive;
            chkBinary.Checked = Settings.UseBinary;
            chkFullView.Checked = Settings.FullView;
            tbRemotePath.Text = Settings.DefaultRemotePath;
            tbDownloadFolder.Text = Settings.DownloadFolder;
        }

        private void btnSave_Click(object sender, EventArgs e) // Зберігаємо зміни в налаштуваннях та закриваємо форму
        {
            Settings.Host = tbHost.Text.Trim();
            Settings.UserName = tbUser.Text.Trim();
            Settings.Password = tbPass.Text;
            Settings.UsePassive = chkPassive.Checked;
            Settings.UseBinary = chkBinary.Checked;
            Settings.FullView = chkFullView.Checked;
            Settings.DefaultRemotePath = tbRemotePath.Text.Trim();
            Settings.DownloadFolder = tbDownloadFolder.Text.Trim();

            Settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}