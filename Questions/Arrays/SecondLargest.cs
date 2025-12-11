using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.Arrays
{
    public class SecondLargest : ICodingQuestion
    {
        public void Execute()
        {
            ConsoleHelper.WriteHeader("Second Largest number");
            int[] input = {3,2,5,12,3,45,21,2,32,23,5,3,56};
            int second = 0, large = 0;

            using (ConsoleHelper.MeasureTime("Second Largest"))
            {
                 for (int i = 0; i < input.Length; i++)
            {
                if (input[i] > large)
                {
                    second = large; large = input[i];
                }
                else if ((input[i] > second && input[i] < large) || input[i]> second)
                {
                    second = input[i];
                }
            }
            }

            ConsoleHelper.WriteHeader("Input Array");
            Console.WriteLine(string.Join(", ", input));
            ConsoleHelper.WriteSuccess($"Second largest number is : {second}");
            ConsoleHelper.WriteDivider();
        }
       
    }
}