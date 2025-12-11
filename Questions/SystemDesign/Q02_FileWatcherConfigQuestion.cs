
using System;
using System.IO;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.SystemDesign
{
    public class Q02_FileWatcherConfigQuestion : ICodingQuestion
    {
        public void Execute()
        {
            Console.WriteLine("Question 2: File watcher for config reload demo");

            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

            Console.WriteLine($"Watching file: {configPath}");
            Console.WriteLine("Edit the file while this is running to see reload events. \n");

            using var reloader = new ConfigReloader(configPath);
            reloader.OnConfigReloaded += json =>
            {
                Console.WriteLine("Config reloaded:");
                Console.WriteLine(json);
                Console.WriteLine("-----");
            };

            Console.WriteLine("Press any key to stop watching...");
            Console.ReadKey();
        }
    }
}