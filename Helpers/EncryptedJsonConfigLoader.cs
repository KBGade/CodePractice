// File: Helpers/EncryptedJsonConfigLoader.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace CodingPractice.Helpers
{
    /* Q10 Question : 🔟 Custom configuration provider
    Scenario:
        Configuration needs to be read from an encrypted file.
    Question:
        Implement:
        ConfigurationBuilder.AddEncryptedJson("appsettings.enc");
    Meaning:
        Read encrypted file
        Decrypt JSON
        Inject into IConfiguration
    */
    public static class EncryptedJsonConfigLoader
    {
        // For demo: treat "encryption" as Base64. Real-world: AES, KMS, etc.
        public static Dictionary<string, string> Load(string path, string key)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Encrypted config file not found.", path);

            string encryptedText = File.ReadAllText(path);

            // "Decrypt" using Base64 just for example henced not using any key.
            byte[] bytes = Convert.FromBase64String(encryptedText);
            string json = Encoding.UTF8.GetString(bytes);

            var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                       ?? new Dictionary<string, string>();

            return dict;
        }

        // Helper to create encrypted file for testing
        public static void CreateEncryptedFile(string path, Dictionary<string, string> data, string key)
        {
            string json = JsonSerializer.Serialize(data);
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            string encrypted = Convert.ToBase64String(bytes);
            File.WriteAllText(path, encrypted);
        }
    }
}
