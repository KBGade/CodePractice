using System;
using System.IO;

namespace CodingPractice.Helpers
{

    /*  Q02 Question : 2️⃣ File watcher for config reload
    Scenario:
        There is a settings.json file in your app.
        Whenever developer edits the file → app should auto-reload settings.

    Question:
        Write a class using FileSystemWatcher that detects:
        Change
        Create
        Delete
        Renamed
        And reloads the config automatically.
    */
    public class ConfigReloader : IDisposable
    {
        private readonly FileSystemWatcher _watcher;
        private readonly string _filePath;

        public event Action<string>? OnConfigReloaded;
        public ConfigReloader(string filePath)
        {
            _filePath = filePath;
            _watcher = new FileSystemWatcher
            {
                Path = Path.GetDirectoryName(filePath)!,
                Filter = Path.GetFileName(filePath),
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName
            };

            _watcher.Changed += OnChanged;
            _watcher.Renamed += OnChanged;
            _watcher.Created += OnChanged;

            _watcher.EnableRaisingEvents = true;
            LoadConfig();
        }

        private void OnChanged(Object sender, FileSystemEventArgs e)
        {
            // small debouce to avoid double events
            System.Threading.Thread.Sleep(100);
            LoadConfig();
        }
        private void LoadConfig()
        {
            if (!File.Exists(_filePath))
            return;

            string json = File.ReadAllText(_filePath);
            OnConfigReloaded?.Invoke(json);
        }

        public void Dispose()
        {
            _watcher.Dispose();
        }
    }
}