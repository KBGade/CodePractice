// File: Helpers/SimpleCircuitBreaker.cs
using System;
using System.Threading.Tasks;

namespace CodingPractice.Helpers
{

    /* Q08 Question: 8️⃣ Implement a retry + circuit breaker manually
    Scenario:
        A DB is slow/flaky.
    Question:
        Implement a simple circuit breaker with:

        Closed → calls allowed
        Open → all calls blocked for 30 sec
        Half-open → allow 1 test call
    */
    public class SimpleCircuitBreaker
    {
        private readonly int _failureThreshold;
        private readonly TimeSpan _openDuration;

        private int _failureCount;
        private CircuitState _state = CircuitState.Closed;
        private DateTime _lastOpenedTime;

        private enum CircuitState
        {
            Closed,
            Open,
            HalfOpen
        }

        public SimpleCircuitBreaker(int failureThreshold, TimeSpan openDuration)
        {
            _failureThreshold = failureThreshold;
            _openDuration = openDuration;
        }

        public async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
        {
            if (_state == CircuitState.Open)
            {
                if (DateTime.UtcNow - _lastOpenedTime > _openDuration)
                {
                    _state = CircuitState.HalfOpen;
                }
                else
                {
                    throw new Exception("Circuit is open");
                }
            }

            try
            {
                var result = await action();

                _failureCount = 0;
                _state = CircuitState.Closed;

                return result;
            }
            catch
            {
                _failureCount++;

                if (_state == CircuitState.HalfOpen || _failureCount >= _failureThreshold)
                {
                    _state = CircuitState.Open;
                    _lastOpenedTime = DateTime.UtcNow;
                }

                throw;
            }
        }
    }
}
