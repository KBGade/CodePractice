// File : Questions/SystemDesign/Q05_EventBusQuestion.cs
using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.SystemDesign
{
    public class Q05_EventBusQuestion : ICodingQuestion
    {
        public void Execute()
        {
            Console.WriteLine("Question 05 : In-memory event bus demo");

            var bus = new EventBus();
            bus.Subscribe("OrderCreated", payload =>
            {
                Console.WriteLine($"Handler 1 received: {payload}");
            });

            bus.Subscribe("OrderCreated", payload =>
            {
                Console.WriteLine($"Handler 2 received: {payload}");
            });

            bus.Publish("OrderCreated", "Order #123 created ");
        }
    }
}