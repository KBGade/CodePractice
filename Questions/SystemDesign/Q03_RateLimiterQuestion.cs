//File: Questions/SystemDesign/Q03_RatLimiterQuestion.cs
using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.SystemDesign
{
    public class Q03_RateLimiterQuestion : ICodingQuestion
    {
        public void Execute()
        {
            Console.WriteLine("Question 3: Rate limiter per user demo");

            var limiter = new SlidingWindowRateLimiter(5, TimeSpan.FromSeconds(10));
            string userId = "user_123";

            for(int i = 1; i <= 7; i++ )
            {
                bool allowed = limiter.AllowRequest(userId);
                Console.WriteLine($"Request {i}: {(allowed ? "Allowed" : "Blocked")}");
                System.Threading.Thread.Sleep(1000);
            }
        }
    }
}