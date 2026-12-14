using System;
using System.IO;
using System.Windows.Forms;

namespace Week4_CRUD
{
    public static class AppLogger
    {
        public static string FolderPath =>
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                "CampusStudentRecords");

        public static string LogPath =>
            Path.Combine(FolderPath, "app.log");

        public static void Log(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(FolderPath);

                message = message.Replace("\r", " ")
                                 .Replace("\n", " ");

                string entry =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | " +
                    $"{level} | " +
                    $"Version {Application.ProductVersion} | " +
                    $"{message}{Environment.NewLine}";

                File.AppendAllText(LogPath, entry);
            }
            catch (IOException)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Unable to write the log file.");
            }
            catch (UnauthorizedAccessException)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Log file access denied.");
            }
        }
    }
}