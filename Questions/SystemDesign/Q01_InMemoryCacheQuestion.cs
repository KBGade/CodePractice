
using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.SystemDesign
{
    public class Q01_InMemoryCacheQuestion : ICodingQuestion
    {
        public void Execute()
        {
            Console.WriteLine("Question 1 : In-memory cache with expiration demo");

            var cache = new SimpleCache<string, string>();
            cache.Set("user_1", "Kiran", TimeSpan.FromSeconds(3));

            if(cache.TryGet("user_1", out var value1))
            {
                Console.WriteLine($"Cache hit: {value1}");
            }

            Console.WriteLine("Waiting 4 seconds for expiry....");
            System.Threading.Thread.Sleep(4000);

            if(!cache.TryGet("user_1", out var value2))
            {
                Console.WriteLine("Cache miss after expiry (as expected).");
            }
        }
    }
}