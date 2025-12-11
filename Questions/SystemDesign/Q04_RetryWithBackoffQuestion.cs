// File: Question/SystemDesign/Q04_RetryWithBackoffQuestion.cs
using System;
using System.Threading.Tasks;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.SystemDesign
{
    public class Q04_RetryWithBackoffQuestion : ICodingQuestion
    {
        private int _counter = 0;

        public void Execute()
        {
            Console.WriteLine("Question 4: Retry with exponential backoff demo");

            Task.Run(async () =>
            {
                try
                {
                    var result = await RetryHelper.ExecuteWithRetryAsync<string>(UnstableOperation);
                    Console.WriteLine($"Final result {result}");
                }
                catch(Exception ex)
                {
                    Console.WriteLine($"Operation failed after retries: {ex.Message}");
                }
            }).GetAwaiter().GetResult();
        }

        private Task<string> UnstableOperation()
        {
            _counter++;
            if(_counter < 3)
            {
                throw new Exception ("Simulated transient failure");
            }
            return Task.FromResult("Success on attempt" + _counter);
        }
    }
}
