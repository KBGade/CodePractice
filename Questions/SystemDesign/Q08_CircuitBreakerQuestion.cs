// File: Questions/SystemDesign/Q08_CircuitBreakerQuestion.cs
using System;
using System.Threading.Tasks;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.SystemDesign
{
    public class Q08_CircuitBreakerQuestion : ICodingQuestion
    {
        private int _callCount = 0;

        public void Execute()
        {
            Console.WriteLine("Question 8: Simple circuit breaker demo");

            var breaker = new SimpleCircuitBreaker(failureThreshold: 2, openDuration: TimeSpan.FromSeconds(5));

            for (int i = 1; i <= 6; i++)
            {
                try
                {
                    Console.WriteLine($"Call {i}...");
                    var result = breaker.ExecuteAsync(UnstableService).GetAwaiter().GetResult();
                    Console.WriteLine($"Result: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Call {i} failed: {ex.Message}");
                }

                System.Threading.Thread.Sleep(1000);
            }
        }

        private Task<string> UnstableService()
        {
            _callCount++;
            if (_callCount <= 3)
            {
                throw new Exception("Simulated failure");
            }

            return Task.FromResult("Service OK on call " + _callCount);
        }
    }
}
