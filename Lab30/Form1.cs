using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab30
{
    public partial class Form1 : Form
    {
        private FtpClientSettings settings;

        public Form1()
        {
            InitializeComponent();
            settings = FtpClientSettings.Load();
            ApplySettingsToControls();
        }

        private void ApplySettingsToControls() // Заповнюємо поля на формі значеннями з налаштувань
        {
            tbHost.Text = settings.Host;
            tbUser.Text = settings.UserName;
            tbPass.Text = settings.Password;
            chkPassive.Checked = settings.UsePassive;
            chkBinary.Checked = settings.UseBinary;
            chkFullView.Checked = settings.FullView;
            tbRemotePath.Text = settings.DefaultRemotePath;
            tbDownloadFolder.Text = settings.DownloadFolder;
        }

        private void ReadSettingsFromControls() // Читаємо значення з полів на формі та оновлюємо налаштування
        {
            settings.Host = tbHost.Text.Trim();
            settings.UserName = tbUser.Text.Trim();
            settings.Password = tbPass.Text;
            settings.UsePassive = chkPassive.Checked;
            settings.UseBinary = chkBinary.Checked;
            settings.FullView = chkFullView.Checked;
            settings.DefaultRemotePath = tbRemotePath.Text.Trim();
            settings.DownloadFolder = tbDownloadFolder.Text.Trim();
        }

        private string BuildUrl(string extra = "") // Формуємо повний URL для FTP запитів, враховуючи базовий хост та віддалений шлях
        {
            string baseUrl = tbHost.Text.Trim();
            if (!baseUrl.EndsWith("/"))
                baseUrl += "/";

            string remote = tbRemotePath.Text.Trim();
            if (remote.StartsWith("/"))
                remote = remote.Substring(1);

            string url = baseUrl + remote;
            if (!url.EndsWith("/"))
                url += "/";

            return url + extra;
        }

        // Обробник кнопки "Підключитися" - зчитує налаштування, заповнює список та дерево, показує повідомлення про успішне підключення або помилку
        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                ReadSettingsFromControls();
                FillList();
                FillTree();
                MessageBox.Show("Підключення виконано успішно.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Заповнюємо ListBox елементами, отриманими з FTP сервера, використовуючи FtpHelper.List
        private void FillList() 
        {
            lbItems.Items.Clear();
            var items = FtpHelper.List(BuildUrl(), settings, chkFullView.Checked);
            foreach (var item in items)
                lbItems.Items.Add(item);
        }

        // Заповнюємо TreeView елементами, отриманими з FTP сервера, використовуючи FtpHelper.List, створюючи ієрархічну структуру
        private void FillTree()
        {
            treeView1.Nodes.Clear();
            TreeNode root = new TreeNode(tbRemotePath.Text);
            var items = FtpHelper.List(BuildUrl(), settings, chkFullView.Checked);

            foreach (var item in items)
            {
                root.Nodes.Add(new TreeNode(item));
            }

            treeView1.Nodes.Add(root);
            root.Expand();
        }

        private void btnListShort_Click(object sender, EventArgs e)
        {
            chkFullView.Checked = false;
            FillList();
            FillTree();
        }

        private void btnListFull_Click(object sender, EventArgs e)
        {
            chkFullView.Checked = true;
            FillList();
            FillTree();
        }

        private void btnCreateDir_Click(object sender, EventArgs e)
        {
            try
            {
                FtpHelper.CreateDirectory(BuildUrl(tbName.Text), settings);
                MessageBox.Show("Каталог створено.");
                FillList();
                FillTree();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteDir_Click(object sender, EventArgs e)
        {
            try
            {
                FtpHelper.RemoveDirectory(BuildUrl(tbName.Text), settings);
                MessageBox.Show("Каталог видалено.");
                FillList();
                FillTree();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteFile_Click(object sender, EventArgs e)
        {
            try
            {
                FtpHelper.DeleteFile(BuildUrl(tbName.Text), settings);
                MessageBox.Show("Файл видалено.");
                FillList();
                FillTree();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            openFileDialog1.Multiselect = false;
            openFileDialog1.Filter = "Всі файли|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    FtpHelper.UploadFile(BuildUrl(Path.GetFileName(openFileDialog1.FileName)), openFileDialog1.FileName, settings);
                    MessageBox.Show("Файл завантажено.");
                    FillList();
                    FillTree();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnUploadMany_Click(object sender, EventArgs e)
        {
            openFileDialog1.Multiselect = true;
            openFileDialog1.Filter = "Всі файли|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    foreach (string file in openFileDialog1.FileNames)
                    {
                        FtpHelper.UploadFile(BuildUrl(Path.GetFileName(file)), file, settings);
                    }

                    MessageBox.Show("Групу файлів завантажено.");
                    FillList();
                    FillTree();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnUploadFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string[] files = Directory.GetFiles(fbd.SelectedPath);
                        string folderName = new DirectoryInfo(fbd.SelectedPath).Name;

                        try
                        {
                            FtpHelper.CreateDirectory(BuildUrl(folderName), settings);
                        }
                        catch { }

                        foreach (string file in files)
                        {
                            string remote = folderName + "/" + Path.GetFileName(file);
                            FtpHelper.UploadFile(BuildUrl(remote), file, settings);
                        }

                        MessageBox.Show("Каталог із файлами завантажено.");
                        FillList();
                        FillTree();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(tbDownloadFolder.Text);
                string localPath = Path.Combine(tbDownloadFolder.Text, tbName.Text);
                FtpHelper.DownloadFile(BuildUrl(tbName.Text), localPath, settings);
                MessageBox.Show("Файл завантажено з сервера.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAppend_Click(object sender, EventArgs e)
        {
            openFileDialog1.Multiselect = false;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    FtpHelper.UploadFile(BuildUrl(tbName.Text), openFileDialog1.FileName, settings, true);
                    MessageBox.Show("Дані дописано у файл (APPE).");
                    FillList();
                    FillTree();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbNewName.Text))
                {
                    MessageBox.Show("Введіть нове ім'я.");
                    return;
                }

                FtpHelper.Rename(BuildUrl(tbName.Text), tbNewName.Text, settings);
                MessageBox.Show("Об'єкт перейменовано.");
                FillList();
                FillTree();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSize_Click(object sender, EventArgs e)
        {
            try
            {
                long size = FtpHelper.GetFileSize(BuildUrl(tbName.Text), settings);
                MessageBox.Show($"Розмір файлу: {size} байт");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDate_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime dt = FtpHelper.GetDateTimestamp(BuildUrl(tbName.Text), settings);
                MessageBox.Show($"Дата зміни: {dt}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            ReadSettingsFromControls();

            using (SettingsForm form = new SettingsForm(settings))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    settings = form.Settings;
                    settings.Save();
                    ApplySettingsToControls();
                    MessageBox.Show("Налаштування збережено.");
                }
            }
        }
    }
}
