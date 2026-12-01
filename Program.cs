using FLOSSLOOP.Views;
using FLOSSLOOP.Database;

namespace FLOSSLOOP
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Load environment variables dari file .env
            LoadEnvironmentVariables();

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new FormUtama());
        }

        /// <summary>
        /// Cari .env di working directory, lalu naik dari folder .exe (bin/Debug/...) ke root project.
        /// </summary>
        private static string? CariFileEnv()
        {
            if (File.Exists(".env"))
                return ".env";

            DirectoryInfo? folder = new DirectoryInfo(AppContext.BaseDirectory);
            for (int tingkat = 0; tingkat < 5 && folder != null; tingkat++)
            {
                string calon = Path.Combine(folder.FullName, ".env");
                if (File.Exists(calon))
                    return calon;
                folder = folder.Parent;
            }

            return null;
        }

        /// <summary>
        /// Load .env file dan set sebagai environment variables
        /// </summary>
        private static void LoadEnvironmentVariables()
        {
            string? envFilePath = CariFileEnv();

            if (envFilePath != null)
            {
                string[] lines = File.ReadAllLines(envFilePath);
                foreach (string line in lines)
                {
                    // Skip empty lines dan comments
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    string[] parts = line.Split('=', 2);
                    if (parts.Length == 2)
                    {
                        string key = parts[0].Trim();
                        string value = parts[1].Trim();
                        Environment.SetEnvironmentVariable(key, value);
                    }
                }
            }
        }
    }
}