using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO; 
using System.Linq;
using System.Xml.Linq;

namespace CodingPractice.Helpers
{
    public static class Logger
    {
        private static readonly string ConfigPath = @"F:\Codex\CodingPractice\log.xml";

        public static void WriteLog(string message)
        {
            //1. Read settings from log.xml
            var doc = XDocument.Load(ConfigPath);
            string fileNameFormat = doc.Root.Element("fileNameFormat")!.Value;
            string logFolder       = doc.Root.Element("logFolder")!.Value;

            Directory.CreateDirectory(logFolder); // ensure folder exists

            //2. Build todays file name using the format from log.xml

            string todayFileName = string.Format(fileNameFormat, DateTime.Today);
            string todayFilePath = Path.Combine(logFolder, todayFileName);

            //3. Check if file exists and its creation date
            if(File.Exists(todayFilePath))
            {
                string fileName = Path.GetFileNameWithoutExtension(todayFilePath);

                //fileName = "MyAppLog_20251118"
                string datePart = fileName.Split('_')[1];   // "20251118"

                //Convert to DateTime
                DateTime fileDate = DateTime.ParseExact(datePart, "yyyyMMdd", null);

                if ((DateTime.Now - fileDate).TotalDays > 1)
                {
                    using (var writer = new StreamWriter(todayFilePath, false)) // override
                    {
                        writer.WriteLine(BuildLogLine(message));
                    }
                }
                else
                {
                    //created today -> append to same file
                    using( var writer = new StreamWriter(todayFilePath, true)) //append
                    {
                        writer.WriteLine(BuildLogLine(message));
                    }
                }
            }
            else
            {
                // No file yet -> create new and write
                using(var writer = new StreamWriter(todayFilePath, false))
                {
                    writer.WriteLine(BuildLogLine(message));
                }
            }
        }

        private static string BuildLogLine(string message)
        {
            return $"{DateTime.Now:yyyy-MM-dd HH:ss:fff} {message}";
        }
    }
}