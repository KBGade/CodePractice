using System;

namespace CodingPractice.Helpers
{
    public enum OrderStatus { None, Created, Cancelled}
    public enum PaymentStatus { None, Debited, Refunded}
    public enum InventoryStatus {None, Reserved, Released}

    public class OrderContext
    {
        public Guid OrderId {get; set;}
        public OrderStatus OrderStatus {get; set;}
        public PaymentStatus PaymentStatus {get; set;}
        public InventoryStatus InventoryStatus {get; set;}
    }

    public class OrderService
    {
        public void CreateOrder(OrderContext ctx)
        {
            ctx.OrderId = Guid.NewGuid();
            ctx.OrderStatus = OrderStatus.Created;
            Console.WriteLine($"[OrderService] Order created with Id = {ctx.OrderId}");
        }

        public void CancelOrder(OrderContext ctx)
        {
            if(ctx.OrderStatus == OrderStatus.Created)
            {
                ctx.OrderStatus = OrderStatus.Cancelled;
                Console.WriteLine($"[OrderService] Order {ctx.OrderId} cancelled as compensation.");
            }
        }
    }

    public class PaymentService
    {
        public void Debit(OrderContext ctx, bool fail)
        {
            if(fail)
            {
                Console.WriteLine("[PaymentService] Debit failed (simulated).");
                throw new Exception("Payment debit failed.");
            }

            ctx.PaymentStatus = PaymentStatus.Debited;
            Console.WriteLine("[PaymentService] Payment debited.");
        }

        public void Refund(OrderContext ctx)
        {
            if (ctx.PaymentStatus == PaymentStatus.Debited)
            {
                ctx.PaymentStatus = PaymentStatus.Refunded;
                Console.WriteLine("[PaymentService] Ppayment refunded as compensation.");
            }
        }
    }

    public class InventoryService
    {
        public void Reserve(OrderContext ctx, bool fail)
        {
            if (fail)
            {
                Console.WriteLine("[InventoryService] Reserve failed (simulated).");
                throw new Exception("Inventory reservation failed.");
            }

            ctx.InventoryStatus = InventoryStatus.Reserved;
            Console.WriteLine("[InventoryService] Inventory reserved.");
        }

        public void Release(OrderContext ctx)
        {
            if(ctx.InventoryStatus == InventoryStatus.Reserved)
            {
                ctx.InventoryStatus = InventoryStatus.Released;
                Console.WriteLine("[InventoryService] Invenroty released as compensation.");
            }
        }
    }

/// <summery>
/// Simple Saga coordinator for Order -> Payment -> Inventory.
/// </summery>
   public class OrderSagaCoordinator
    {
        private readonly OrderService _orderService;
        private readonly PaymentService _paymentService;
        private readonly InventoryService _inventoryService;

        public OrderSagaCoordinator(
            OrderService orderService,
            PaymentService paymentService,
            InventoryService inventoryService)
        {
            _orderService = orderService; _paymentService = paymentService; _inventoryService = inventoryService;
        }

        public void ExecuteSaga(bool failPayment, bool failInventory)
        {
            var ctx = new OrderContext();
            try
            {
                Console.WriteLine("===Saga Start ===");

                // Step 1: Create order
                _orderService.CreateOrder(ctx);

                // Step 2: Debit payment
                _paymentService.Debit(ctx, failPayment);

                // Step 3: Reserve inventory
                _inventoryService.Reserve(ctx, failInventory);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Saga] Failure: {ex.Message}");
                Console.WriteLine($"[Saga] Starting compensation steps...");

                // Compensation in reserse order
                _inventoryService.Release(ctx);
                _paymentService.Refund(ctx);
                _orderService.CancelOrder(ctx);

                Console.WriteLine("=== Saga Completed with Compensation ===");
            }

            Console.WriteLine();
            Console.WriteLine($"Final OrderStatus     :{ctx.OrderStatus}");
            Console.WriteLine($"Final PaymentStatus   :{ctx.PaymentStatus}");
            Console.WriteLine($"Final InventoryStatus :{ctx.InventoryStatus}");
            Console.WriteLine($"=== Saga End ===");
        }
    }


}