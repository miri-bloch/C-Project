using System;
using System.Collections.Generic;
using System.Text;

namespace Tools
{
    public static class LogManager
    {
        private static readonly string log = "Log";
        private const int MonthsToKeep = 2;


        //פונקציה 1
        public static string GetCurrentFolderPath()
            {
                return Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    log,
                    DateTime.Now.Month.ToString());
            }

            //פונקציה 2
            public static string GetCurrentFilePath()
            {
                return Path.Combine(
                    GetCurrentFolderPath(),
                    $"{DateTime.Now:yyyy-MM-dd}.log");
            }

        public static void WriteToLog(string project, string funcName, string message)
        {
            string folder = GetCurrentFolderPath();

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string filePath = GetCurrentFilePath();

            string line = $"{DateTime.Now}\t{project}.{funcName}:\t{message}";

            File.AppendAllText(filePath, line + Environment.NewLine);
        }



        public static void CleanOldLogs()
        {
            string logRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, log);

            if (!Directory.Exists(logRoot))
                return;

            int currentMonth = DateTime.Now.Month;

            foreach (string dir in Directory.GetDirectories(logRoot))
            {
                string name = Path.GetFileName(dir);
                if (!int.TryParse(name, out int folderMonth))
                    continue; 

                int monthsAgo = (currentMonth - folderMonth + 12) % 12;

                if (monthsAgo >= MonthsToKeep)
                    Directory.Delete(dir, true);
            }
        }





    

    }
}

    
