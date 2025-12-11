// File: Helpers/SlidingWindowRateLimiter.cs
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace CodingPractice.Helpers
{
    /* Q03 Question: 3️⃣ Rate limiter per user
    Rate Limiter (API safe-gaurd)
    Scenario:
        Your API should allow a maximum of 5 requests per user per 10 seconds.

    Question:
        Write a method AllowRequest(userId) that returns:
        true → allowed
        false → rate limit hit
    */
    public class SlidingWindowRateLimiter
    {
        private readonly int _maxRequests;
        private readonly TimeSpan _window;
        private readonly ConcurrentDictionary<string, List<DateTime>> _userHits =
           new ConcurrentDictionary<string, List<DateTime>>();

        public  SlidingWindowRateLimiter(int maxRequests, TimeSpan window)
        {
            _maxRequests = maxRequests;
            _window = window;
        }

        public bool AllowRequest(string userId)
        {
            var now = DateTime.UtcNow;
            var list = _userHits.GetOrAdd(userId, _ => new List<DateTime>());

            lock (list)
            {
                list.RemoveAll(t => (now - t) > _window);

                if (list.Count >= _maxRequests)
                return false;

                list.Add(now);
                return true;
            }
        }
    }
}