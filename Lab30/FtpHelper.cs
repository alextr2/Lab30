using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace Lab30
{
    public static class FtpHelper
    {
        public static FtpWebRequest CreateRequest(string url, FtpClientSettings settings, string method) // Допоміжний метод для створення FTP-запиту з налаштуваннями
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
            request.Credentials = new NetworkCredential(settings.UserName, settings.Password);
            request.Method = method;
            request.UsePassive = settings.UsePassive;
            request.UseBinary = settings.UseBinary;
            request.KeepAlive = false;
            return request;
        }

        public static List<string> List(string url, FtpClientSettings settings, bool detailed) // Метод для отримання списку файлів та папок на FTP-сервері
        {
            List<string> result = new List<string>();
            string method = detailed
                ? WebRequestMethods.Ftp.ListDirectoryDetails
                : WebRequestMethods.Ftp.ListDirectory;

            FtpWebRequest request = CreateRequest(url, settings, method);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(responseStream))
            {
                while (!reader.EndOfStream)
                    result.Add(reader.ReadLine());
            }
            return result;
        }

        public static void UploadFile(string url, string localFile, FtpClientSettings settings, bool append = false) // Метод для завантаження файлу на FTP-сервер
        {
            FtpWebRequest request = CreateRequest(
                url,
                settings,
                append ? WebRequestMethods.Ftp.AppendFile : WebRequestMethods.Ftp.UploadFile);

            byte[] fileContents = File.ReadAllBytes(localFile);
            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(fileContents, 0, fileContents.Length);
            }

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
        }

        public static void DownloadFile(string url, string localPath, FtpClientSettings settings) // Метод для завантаження файлу з FTP-сервера
        {
            FtpWebRequest request = CreateRequest(url, settings, WebRequestMethods.Ftp.DownloadFile);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (FileStream fs = new FileStream(localPath, FileMode.Create))
            {
                responseStream.CopyTo(fs);
            }
        }

        public static void DeleteFile(string url, FtpClientSettings settings) // Метод для видалення файлу на FTP-сервері
        {
            FtpWebRequest request = CreateRequest(url, settings, WebRequestMethods.Ftp.DeleteFile);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
        }

        public static void CreateDirectory(string url, FtpClientSettings settings) // Метод для створення папки на FTP-сервері
        {
            FtpWebRequest request = CreateRequest(url, settings, WebRequestMethods.Ftp.MakeDirectory);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
        }

        public static void RemoveDirectory(string url, FtpClientSettings settings) // Метод для видалення папки на FTP-сервері
        {
            FtpWebRequest request = CreateRequest(url, settings, WebRequestMethods.Ftp.RemoveDirectory);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
        }

        public static void Rename(string url, string newName, FtpClientSettings settings)  // Метод для перейменування файлу або папки на FTP-сервері
        {
            FtpWebRequest request = CreateRequest(url, settings, WebRequestMethods.Ftp.Rename);
            request.RenameTo = newName;
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse()) { }
        }

        public static long GetFileSize(string url, FtpClientSettings settings) // Метод для отримання розміру файлу на FTP-сервері
        {
            FtpWebRequest request = CreateRequest(url, settings, WebRequestMethods.Ftp.GetFileSize);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                return response.ContentLength;
            }
        }

        public static DateTime GetDateTimestamp(string url, FtpClientSettings settings) // Метод для отримання дати та часу останньої модифікації файлу на FTP-сервері
        {
            FtpWebRequest request = CreateRequest(url, settings, WebRequestMethods.Ftp.GetDateTimestamp);
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                return response.LastModified;
            }
        }
    }
}