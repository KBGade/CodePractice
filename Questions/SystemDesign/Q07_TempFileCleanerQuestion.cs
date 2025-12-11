// File: Questions/SystemDesign/Q07_TempFileCleanerQuestion.cs
using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.SystemDesign
{
    public class Q07_TempFileCleanerQuestion : ICodingQuestion
    {
        public void Execute()
        {
            Console.WriteLine("Question 7: Temp file cleaner demo");

            string tempFolder = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "TempFiles");

            Console.WriteLine($"Cleaning folder: {tempFolder}");
            TempFileCleaner.Clean(tempFolder, days: 3);
        }
    }
}
