using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.Arrays
{
    public class ReversArrayInPlace : ICodingQuestion
    {
        public void Execute()
        {
            int[] input = { 2, 5, 2, 12, 34, 32, 4, 67, 86, 43, 2, 11, 22, 33, 64 };
            int left = 0, right = input.Length - 1;
            ConsoleHelper.WriteHeader("Revers Array in Place");
            ConsoleHelper.WriteSuccess("Input Array :");
            Console.WriteLine("Input array:" + string.Join(", ", input));
            int temp = 0;
            while (left < right)
            {
                temp = input[left];
                input[left] = input[right];
                input[right] = temp;
                left++; right--;
            }
            ConsoleHelper.WriteHeader("OutPut Revers Array in Place");
            Console.WriteLine("output array:" + string.Join(", ", input));
            Logger.WriteLog("Revers Array in Place executed successfully.");
        }
    }
}