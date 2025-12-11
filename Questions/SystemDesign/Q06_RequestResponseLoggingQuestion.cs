// File: Questions/SystemDesign/Q06_RequestResponseLoggingQuestion.cs
using System;
using System.Threading.Tasks;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.SystemDesign
{
    public class Q06_RequestResponseLoggingQuestion : ICodingQuestion
    {
        public void Execute()
        {
            Console.WriteLine("Question 6: Middleware-style request/response logging demo");

            var pipeline = new SimplePipeline()
                .Use(next => async (req, res) =>
                {
                    var logger = new LoggingMiddleware(next);
                    await logger.Invoke(req, res);
                });

            SimpleRequestDelegate terminal = async (req, res) =>
            {
                // Simulate some processing
                await Task.Delay(500);
                res.StatusCode = 200;
                res.Body = $"Hello from {req.Path}";
            };

            var app = pipeline.Build(terminal);

            var request = new SimpleRequest { Path = "/api/data", Body = "{ \"id\": 1 }" };
            var response = new SimpleResponse();

            app(request, response).GetAwaiter().GetResult();
        }
    }
}
