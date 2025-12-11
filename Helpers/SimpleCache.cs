using System;
using System.Collections.Concurrent;

namespace CodingPractice.Helpers
{   

    /* Q01 Question: 1️⃣ In-memory cache with expiration1️⃣ Implement a in-memory cache with expiration

    Scenario:
        You need to cache results of expensive operations (API/weather/DB etc.).
        Cache should auto-expire entries after X minutes.

    Question:
        Write a class SimpleCache in C# that:
        Stores key/value pairs
        Has expiration per key
        Returns fresh value if key expired
        Is thread-safe
    */    
    
    public class CacheItem<T>
    {
        public T Value {get;}
        public DateTime Expiry {get;}

        public CacheItem(T value, TimeSpan ttl)
        {
            Value = value;
            Expiry = DateTime.UtcNow.Add(ttl);
        }
        public bool IsExpired => DateTime.UtcNow > Expiry;
    }

    public class SimpleCache<TKey, TValue>
    {
        private readonly ConcurrentDictionary<TKey, CacheItem<TValue>> _store = 
        new ConcurrentDictionary<TKey, CacheItem<TValue>>();

        public void Set(TKey key, TValue value, TimeSpan ttl)
        {
            var item = new CacheItem<TValue>(value, ttl);
            _store[key] = item;
        }

        public bool TryGet(TKey key, out TValue value)
        {
            value = default!;
            if (_store.TryGetValue(key, out var item))
            {
                if(!item.IsExpired)
                {
                    value = item.Value;
                    return true;
                }
                _store.TryRemove(key, out _); //remove expired
            }
            return false;
        }
        public void Remove(TKey key) => _store.TryRemove(key, out _);
    }
}