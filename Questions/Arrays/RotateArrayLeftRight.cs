using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.Arrays
{
    public class RotateArrayLeftright : ICodingQuestion
    {
        public void Execute()
        {
            int[] input = { 2, 5, 2, 12, 34, 32, 4, 67, 86, 43, 2, 11, 22, 33, 64 };
            ConsoleHelper.WriteHeader("RotateArrayLeft Right");
            Console.WriteLine("Input Array: " + string.Join(", ", input));
            int len = input.Length;
            int k = 3;
            int[] output = new int[len * 2];
            for (int i = 0; i < len; i++) 
            {
                output[i] = output[i + len] = input[i];
            }
            RotateArrayByN(output, k, len);

        }
        private static void RotateArrayByN(int[] arr, int k, int len)
        {
            ConsoleHelper.WriteHeader($"Rotating Array left by {k}");
            for (int i = k; i < k + len; i++)
            {
                Console.Write($"{arr[i]}, ");
            }

            ConsoleHelper.WriteHeader($"Rotating Array Right by {k}");
            int start = len - k;
            for (int i = len - k ; i < start + len; i++)
            {
                Console.Write($"{arr[i]}, ");
            }
        }
    }
}