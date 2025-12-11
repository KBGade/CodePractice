using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.Arrays
{
    public class MinMaxInArray : ICodingQuestion
    {
        public void Execute()
        {
            int[] input = { 2, 5, 2, 12, 34, 32, 4, 67, 86, 43, 2, 11, 22, 33, 64 };
            int Min = input[0]; int Max = input[0];
            foreach (var num in input)
            {
                if (num >= Max)
                    Max = num;
                else if (num < Min && num < Max)
                    Min = num;
            }

            ConsoleHelper.WriteHeader("Min Max In Array");
            ConsoleHelper.WriteSuccess("Min Max from Array");
            Console.WriteLine("Input array:" + string.Join(", ", input));
            ConsoleHelper.WriteSuccess($"Min : {Min}, Max: {Max}");
        }
    }
}