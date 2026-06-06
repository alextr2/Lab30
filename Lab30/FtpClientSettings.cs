using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Lab30
{
        public class FtpClientSettings // Клас для збереження налаштувань FTP клієнта
    {
            public string Host { get; set; } = "ftp://127.0.0.1/";
            public string UserName { get; set; } = "user";
            public string Password { get; set; } = "1234";
            public bool UsePassive { get; set; } = true;
            public bool UseBinary { get; set; } = true;
            public bool FullView { get; set; } = true;
            public string DefaultRemotePath { get; set; } = "/";
            public string DownloadFolder { get; set; } = "Downloads";

            public static string SettingsFile => "ftp_settings.txt";

            public void Save() // Метод для збереження налаштувань у файл
        {
                File.WriteAllLines(SettingsFile, new string[]
                {
                Host,
                UserName,
                Password,
                UsePassive.ToString(),
                UseBinary.ToString(),
                FullView.ToString(),
                DefaultRemotePath,
                DownloadFolder
                });
            }

            public static FtpClientSettings Load() // Метод для завантаження налаштувань з файлу
        {
                FtpClientSettings s = new FtpClientSettings();

                if (!File.Exists(SettingsFile))
                    return s;

                string[] lines = File.ReadAllLines(SettingsFile);
                if (lines.Length > 0) s.Host = lines[0];
                if (lines.Length > 1) s.UserName = lines[1];
                if (lines.Length > 2) s.Password = lines[2];
                if (lines.Length > 3) bool.TryParse(lines[3], out bool p1);
                if (lines.Length > 4) bool.TryParse(lines[4], out bool p2);
                if (lines.Length > 5) bool.TryParse(lines[5], out bool p3);
                if (lines.Length > 6) s.DefaultRemotePath = lines[6];
                if (lines.Length > 7) s.DownloadFolder = lines[7];

                if (lines.Length > 3) s.UsePassive = bool.Parse(lines[3]);
                if (lines.Length > 4) s.UseBinary = bool.Parse(lines[4]);
                if (lines.Length > 5) s.FullView = bool.Parse(lines[5]);

                return s;
            }
        }
    }
