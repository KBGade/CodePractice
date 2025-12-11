// File: Questions/SystemDesign/Q10_EncryptedConfigQuestion.cs
using System;
using System.Collections.Generic;
using System.IO;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.SystemDesign
{
    public class Q10_EncryptedConfigQuestion : ICodingQuestion
    {
        public void Execute()
        {
            Console.WriteLine("Question 10: Encrypted JSON config loader demo");

            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.enc");
            string key = "dummy-key";

            if (!File.Exists(configPath))
            {
                Console.WriteLine("Encrypted file not found, creating demo file...");

                var data = new Dictionary<string, string>
                {
                    { "ConnectionString", "Server=localhost;Database=TestDb;" },
                    { "ApiKey", "12345-ABCDE" }
                };

                EncryptedJsonConfigLoader.CreateEncryptedFile(configPath, data, key);
            }

            var config = EncryptedJsonConfigLoader.Load(configPath, key);

            Console.WriteLine("Decrypted config values:");
            foreach (var kvp in config)
            {
                Console.WriteLine($"{kvp.Key} = {kvp.Value}");
            }
        }
    }
}
