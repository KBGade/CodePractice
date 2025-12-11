using System;
using CodingPractice.Interface;
using CodingPractice.Helpers;

namespace CodingPractice.Questions.AdvancedDesign
{
    public class Q13_SagaPatternQuestion : ICodingQuestion
    {
        public void Execute()
        {
            Console.WriteLine("Question 13: Saga Pattern - Order / Payment / Inventory\n");

            var orderService = new OrderService();
            var paymentService = new PaymentService();
            var inventoryService = new InventoryService();

            var saga = new OrderSagaCoordinator(orderService, paymentService, inventoryService);

            Console.WriteLine("Scenario 1: All steps succeed (no failurer)");
            saga.ExecuteSaga(failPayment: false, failInventory: false);

            Console.WriteLine();
            Console.WriteLine("Press any key for scenario 2 (Inventory fails)...");
            Console.ReadKey();
            Console.WriteLine();

            Console.WriteLine("Scenario 2: Inventory reservation fails - triggers compensation");
            saga.ExecuteSaga(failPayment: false, failInventory: true);

            Console.WriteLine();
            Console.WriteLine("Press any key for scenario 3 (Payment fails)...");
            Console.ReadKey();
            Console.WriteLine();

            Console.WriteLine("Scenario 2: Payment fails - triggers compensaion (order cancelled).");
            saga.ExecuteSaga(failPayment: true, failInventory: false);

        }
    }
}