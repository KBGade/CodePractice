using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;
namespace CodingPractice.Questions.Arrays
{
    public class FindDuplicate : ICodingQuestion
    {
        public void Execute()
        {
            ConsoleHelper.WriteHeader("Find Duplicate from array");
            int[] input = { 3, 2, 5, 12, 3, 45, 21, 2, 32, 23, 5, 3, 56 };
            Console.WriteLine("Input array:" + string.Join(", ", input));
            FindUsingDictionary(input);
            ConsoleHelper.WriteDivider();
            ConsoleHelper.WriteHeader("\n Using Hashset");

            FindUsingHashset(input);
            ConsoleHelper.WriteDivider();
        }

        public static void FindUsingDictionary(int[] arry)
        {
            var map = new Dictionary<int, int>();
            foreach (var num in arry)
            {
                if (map.ContainsKey(num))
                    map[num]++;
                else
                    map[num] = 1;
            }
            Console.Write("Duplicates: ");
            foreach (var kv in map)
            {
                if (kv.Value > 1)
                    Console.WriteLine($"{kv.Key}");
            }
            Logger.WriteLog("FindDuplicates using Dictionary executed successfully.");
        }

        public static void FindUsingHashset(int[] array)
        {
            var seen = new HashSet<int>();
            var duplicate = new HashSet<int>();

            foreach (var num in array)
            {
                if (!seen.Add(num))
                    duplicate.Add(num);
            }

            ConsoleHelper.WriteSuccess("Duplicates:" + string.Join(", ", duplicate));
            Logger.WriteLog("FindDuplicates using Hashset executed successfully.");
        }

    }
}