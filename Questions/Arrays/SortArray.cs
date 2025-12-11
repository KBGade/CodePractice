using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;
namespace CodingPractice.Questions.Arrays
{
    public class SortArray : ICodingQuestion
    {
        //Sort the given unsorted array without using inbuilt function.
        public void Execute()
        {
            ConsoleHelper.WriteHeader("Sort given array without using inbuilt functions");
            int[] input = { 3, 2, 5, 12, 3, 45, 21, 2, 32, 23, 5, 3, 56 };

            ConsoleHelper.WriteHeader("Quick Sort- Unsorted Array");
            Console.WriteLine("Unsorted: " + string.Join(", ", input));

            QuickSortArray(input, 0, input.Length - 1);
            ConsoleHelper.WriteHeader("Sorted Array with QuickSort"); 
            ConsoleHelper.WriteSuccess("Sorted array: " + string.Join(", ", input));

        }
        // Main Logic for quicksort

        public static void QuickSortArray(int[] arr, int low, int high)
        {
            if (low < high)
            {

                int pivoteIndex = Partition(arr, low, high);

                QuickSortArray(arr, low, pivoteIndex - 1);   // Left side
                QuickSortArray(arr, pivoteIndex + 1, high);  // Right side
            }
        }
        // partition function
        private static int Partition(int[] arr, int low, int high)
        {
            int pivote = arr[high];    // Last element as Pivote
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (arr[j] <= pivote)
                {
                    i++;
                    Swap(arr, i, j);
                }
            }

            // Place pivote in correct position

            Swap(arr, i + 1, high);

            return i + 1;
        }

        private static void Swap(int[] arr, int i, int j)
        {
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }
    }
}