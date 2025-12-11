using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.Arrays
{
    public class FindDuplicateUsingDictionary : ICodingQuestion
    {
        public void Execute()
        {
            int[] input = { 2, 5, 2, 12, 34, 32, 4, 67, 86, 43, 2, 11, 22, 33, 64,32,5,3,43,43,22,11,56,67 };

            ConsoleHelper.WriteHeader("Duplicates Using Dictionary:");
            Console.WriteLine("Input Array: " + string.Join(", ", input));
            Dictionary<int, int> dict = new Dictionary<int, int>();
            List<int> duplicateList = new List<int>();
            for (int i = 0; i < input.Length; i++)
            {
                if (dict.TryGetValue(input[i], out int currentCount))
                {
                    dict[input[i]] = currentCount + 1;

                    if (dict[input[i]] == 2)
                    {
                        duplicateList.Add(input[i]);
                    }
                }
                else
                {
                    dict.Add(input[i], 1);
                }
            }
            ConsoleHelper.WriteSuccess("Duplicates Using Dictionary:");

            ConsoleHelper.WriteDivider();
            ConsoleHelper.WriteSuccess("Duplicates are : " + string.Join(", ", duplicateList));
            ConsoleHelper.WriteDivider();
            foreach (KeyValuePair<int, int> kvp in dict)
            {
                ConsoleHelper.WriteSuccess($"Key: {kvp.Key,-5} | Value: {kvp.Value}");

            }
            ConsoleHelper.WriteDivider();
            foreach (KeyValuePair<int, int> kvp in dict)
            {
                //Console.WriteLine($"Key: {kvp.Key,-5} | Value: {kvp.Value}");
                if (kvp.Value >= 2)
                {
                    ConsoleHelper.WriteSuccess($"Number:{kvp.Key} repeated: {kvp.Value} times ");
                }
            }

            Logger.WriteLog("FindDuplicates using Dictionary executed successfully.");
        }
    }
}