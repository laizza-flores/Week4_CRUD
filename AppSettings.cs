using System.IO;

namespace Week4_CRUD
{
    public static class AppSettings
    {
        public static string SettingsPath =>
            Path.Combine(
                AppLogger.FolderPath,
                "lastcourse.txt");

        public static void SaveCourse(string course)
        {
            Directory.CreateDirectory(
                AppLogger.FolderPath);

            File.WriteAllText(SettingsPath, course);
        }

        public static string LoadCourse()
        {
            if (File.Exists(SettingsPath))
            {
                return File.ReadAllText(SettingsPath);
            }

            return "";
        }
    }
}