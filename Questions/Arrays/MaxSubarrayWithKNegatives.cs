using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.Arrays
{
    /// summery
    /// 3️⃣ Maximum Sum Subarray With At Most K Negatives

    /// Sliding window + counting negatives.

    public class MaxiSubarrayWithKNegatives : ICodingQuestion
    {
        public void Execute()
        {
            ConsoleHelper.WriteHeader("Q3 - Max Sum Subarray With At Most K Negatives");

            int[] arr = { -2, 1, -3, 4, -1, 2, 1, -5, 4 };
            int k = 2; // At most 2 negatives allowed
            // Example with K=2: Subarray [4, -1, 2, 1] has 1 negative, sum is 6.
            // Another subarray [1, -3, 4, -1, 2, 1] has 2 negatives, sum is 4.
            // The overall max sum is 6 for this input with K=2.
     
            int maxSum = MaxSumWithAtMostKNegatives(arr, k);

            Console.WriteLine("Array: " + string.Join(", ", arr));
            Console.WriteLine("K (max negatives): " + K);
            Console.WriteLine("Max Sum: " + maxSum);
        }

        private static int MaxSumWithAtMostKNegatives(int[] arr, int k)
        {
            int n = arr.Length;
            if (n == 0) return 0;

            long maxSum = long.MinValue;
            long currentSum = 0;
            int negCount = 0;
            int left = 0;

            for (int right = 0; right < n; right ++)
            {
                currentSum += arr[right];

                if (arr[right] < 0)   // If current number is negative increase the negative count.
                {
                    negCount ++;
                }

                // if negative count exceed K, shrink the windows from Left, and remove number from currentSum
                while(negCount > k)
                {
                    currentSum -= arr[left];
                    if (arr[left] < 0)
                    {
                        negCount --;
                    }
                    left ++;    
                }
                // Update the maximum sum so far
                if (currentSum > maxSum)
                {
                    maxSum = currentSum;
                }
            }
            return maxSum;
        }
    }
}