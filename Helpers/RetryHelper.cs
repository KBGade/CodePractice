// file: Helpers/RetryHelper.cs
using System;
using System.Threading.Tasks;

namespace CodingPractice.Helpers
{
    /*  Q04 Question: 4️⃣ Retry with exponential backoff
    Gracefull retry with backoff
    Scenario:
        You call a 3rd-party API that fails sometimes.

    Question:
        Write a method that retries:
        max 5 attempts
        exponential backoff (1s, 2s, 4s, 8s, ...)
        stops if response is success
    */
    public static class RetryHelper
    {
        public static async Task<T> ExecuteWithRetryAsync<T>(
            Func<Task<T>> action,
            int maxAttempts = 5,
            TimeSpan? initialDelay = null)
        {
            var delay = initialDelay ?? TimeSpan.FromSeconds(1);
            var attempt = 0;
            Exception? lastException = null;

            while(attempt < maxAttempts)
            {
                try
                {
                    return await action();
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    attempt++;

                    Console.WriteLine($"Attempt {attempt} failed: {ex.Message}");

                    if(attempt >= maxAttempts)
                    throw;

                    Console.WriteLine($"Waiting {delay.TotalSeconds} seconds before retry...");
                    await Task.Delay(delay);
                    delay = TimeSpan.FromSeconds(delay.TotalSeconds * 2);
                }
            }
            throw lastException ?? new Exception("Unknow error in retry");
        }
    }
}