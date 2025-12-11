// File: Helpers/AppLoggerSingleton.cs
using System;

namespace CodingPractice.Helpers
{
    /* Q09 Question: 9️⃣ Thread-safe Singleton logger
    Scenario:
        Only one logger instance allowed.
    Question:
        Implement thread-safe singleton using:
        Lazy<T>
        Double-check locking
    */
    public sealed class AppLogger
    {
        private static readonly Lazy<AppLogger> _instance =
            new Lazy<AppLogger>(() => new AppLogger());

        public static AppLogger Instance => _instance.Value;

        private AppLogger() { }

        public void Log(string message)
        {
            Console.WriteLine($"{DateTime.Now:O} [AppLogger] {message}");
        }
    }
}
