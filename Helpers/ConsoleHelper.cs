using System;
using System.Diagnostics;

namespace CodingPractice.Helpers
{
    public static class ConsoleHelper
    {
        // existing methods...
        public static void WriteHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n=== {title.ToUpper()} ===");
            Console.ResetColor();
        }
        public static void WriteSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public static void WriteDivider()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('-', 50));
            Console.ResetColor();
        }

        public static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {message}");
            Console.ResetColor();
        }

        // ✅ New timing utility
        public static IDisposable MeasureTime(string label)
        {
            return new TimerScope(label);
        }

        private class TimerScope : IDisposable
        {
            private readonly Stopwatch _sw;
            private readonly string _label;

            public TimerScope(string label)
            {
                _label = label;
                _sw = Stopwatch.StartNew();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n▶ Started: {_label}");
                Console.ResetColor();
            }

            public void Dispose()
            {
                _sw.Stop();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✔ Completed {_label} in {_sw.ElapsedMilliseconds} ms");
                Console.ResetColor();
                ConsoleHelper.WriteDivider();
            }
        }
    }
}
