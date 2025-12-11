// File: Helpers/SimpleMiddlewarePipeline.cs
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CodingPractice.Helpers
{ 
    /*  Q06 Question : 6️⃣ Middleware-style request/response logging (console simulation)
    Custome middleware that logs request/ request body
    Scenario:
        You must log all traffic for debugging.

    Question:
        Write a .NET middleware that:

        Logs request body
        Logs response body
        Does not break the body stream
        Handles large bodies safely
    */
    public class SimpleRequest
    {
        public string Path { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }

    public class SimpleResponse
    {
        public int StatusCode { get; set; } = 200;
        public string Body { get; set; } = string.Empty;
    }

    public delegate Task SimpleRequestDelegate(SimpleRequest request, SimpleResponse response);

    public class LoggingMiddleware
    {
        private readonly SimpleRequestDelegate _next;

        public LoggingMiddleware(SimpleRequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(SimpleRequest request, SimpleResponse response)
        {
            Console.WriteLine($"[Request] Path: {request.Path}, Body: {request.Body}");
            await _next(request, response);
            Console.WriteLine($"[Response] Status: {response.StatusCode}, Body: {response.Body}");
        }
    }

    public class SimplePipeline
    {
        private readonly List<Func<SimpleRequestDelegate, SimpleRequestDelegate>> _components =
            new List<Func<SimpleRequestDelegate, SimpleRequestDelegate>>();

        public SimplePipeline Use(Func<SimpleRequestDelegate, SimpleRequestDelegate> middleware)
        {
            _components.Add(middleware);
            return this;
        }

        public SimpleRequestDelegate Build(SimpleRequestDelegate terminal)
        {
            SimpleRequestDelegate app = terminal;

            for (int i = _components.Count - 1; i >= 0; i--)
            {
                app = _components[i](app);
            }

            return app;
        }
    }
}
