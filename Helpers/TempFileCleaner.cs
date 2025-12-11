// File: Helpers/TempFileCleaner.cs
using System;
using System.IO;

namespace CodingPractice.Helpers
{

    /* Q07 Question: 7️⃣ Temp file cleaner.Clean up temp files older than X days
    Scenario:
        Application stores uploaded files in a temp folder.
    Question:
        Write a function that:
        Reads folder
        Deletes files older than 3 days
        Logs deleted files
        Runs safely in a background thread
    */
    public static class TempFileCleaner
    {
        public static void Clean(string folderPath, int days)
        {
            if (!Directory.Exists(folderPath))
                return;

            var cutoff = DateTime.Now.AddDays(-days);
            var files = Directory.GetFiles(folderPath);

            foreach (var file in files)
            {
                try
                {
                    var created = File.GetCreationTime(file);
                    if (created < cutoff)
                    {
                        File.Delete(file);
                        Console.WriteLine($"Deleted temp file: {file}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting {file}: {ex.Message}");
                }
            }
        }
    }
}
