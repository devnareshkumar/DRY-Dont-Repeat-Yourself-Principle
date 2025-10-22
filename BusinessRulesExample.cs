using System;

namespace DRY_Principle.BusinessRulesExample
{
    public class Order
    {
        public int Id { get; set; }
        public decimal Total { get; set; }
        public string CustomerType { get; set; } = "";
        public DateTime OrderDate { get; set; }
    }

    // ❌ BAD: Business rules duplicated across services
    namespace BadExample
    {
        public class OrderService
        {
            public decimal CalculateDiscount(Order order)
            {
                Console.WriteLine("→ OrderService.CalculateDiscount()");

                // Discount logic duplicated
                decimal discount = 0;

                if (order.CustomerType == "Premium")
                {
                    discount = order.Total * 0.15m; // 15% for premium
                }
                else if (order.CustomerType == "Gold")
                {
                    discount = order.Total * 0.10m; // 10% for gold
                }
                else if (order.CustomerType == "Silver")
                {
                    discount = order.Total * 0.05m; // 5% for silver
                }

                // Weekend bonus - duplicated logic
                if (order.OrderDate.DayOfWeek == DayOfWeek.Saturday || 
                    order.OrderDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    discount += order.Total * 0.02m; // Extra 2% on weekends
                }

                Console.WriteLine($"  Calculated discount: ${discount:F2}");
                return discount;
            }
        }

        public class InvoiceService
        {
            public decimal CalculateFinalAmount(Order order)
            {
                Console.WriteLine("→ InvoiceService.CalculateFinalAmount()");

                // Same discount logic repeated
                decimal discount = 0;

                if (order.CustomerType == "Premium")
                {
                    discount = order.Total * 0.15m; // 15% for premium
                }
                else if (order.CustomerType == "Gold")
                {
                    discount = order.Total * 0.10m; // 10% for gold
                }
                else if (order.CustomerType == "Silver")
                {
                    discount = order.Total * 0.05m; // 5% for silver
                }

                // Weekend bonus duplicated
                if (order.OrderDate.DayOfWeek == DayOfWeek.Saturday || 
                    order.OrderDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    discount += order.Total * 0.02m; // Extra 2% on weekends
                }

                var finalAmount = order.Total - discount;
                Console.WriteLine($"  Final amount: ${finalAmount:F2}");
                return finalAmount;
            }
        }

        public class ReportService
        {
            public void GenerateDiscountReport(Order order)
            {
                Console.WriteLine("→ ReportService.GenerateDiscountReport()");

                // Same discount calculation repeated again
                decimal discount = 0;

                if (order.CustomerType == "Premium")
                {
                    discount = order.Total * 0.15m; // 15% for premium
                }
                else if (order.CustomerType == "Gold")
                {
                    discount = order.Total * 0.10m; // 10% for gold
                }
                else if (order.CustomerType == "Silver")
                {
                    discount = order.Total * 0.05m; // 5% for silver
                }

                // Weekend bonus repeated
                if (order.OrderDate.DayOfWeek == DayOfWeek.Saturday || 
                    order.OrderDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    discount += order.Total * 0.02m; // Extra 2% on weekends
                }

                Console.WriteLine($"  Report: Customer {order.CustomerType} saved ${discount:F2}");
            }
        }
    }

    // ✅ GOOD: Centralized business rules
    namespace GoodExample
    {
        public static class DiscountCalculator
        {
            private static readonly Dictionary<string, decimal> CustomerDiscounts = new()
            {
                { "Premium", 0.15m },
                { "Gold", 0.10m },
                { "Silver", 0.05m }
            };

            private const decimal WeekendBonusRate = 0.02m;

            public static decimal CalculateCustomerDiscount(Order order)
            {
                var customerType = order.CustomerType ?? "";

                if (CustomerDiscounts.TryGetValue(customerType, out var discountRate))
                {
                    return order.Total * discountRate;
                }

                return 0; // No discount for regular customers
            }

            public static decimal CalculateWeekendBonus(Order order)
            {
                if (IsWeekend(order.OrderDate))
                {
                    return order.Total * WeekendBonusRate;
                }

                return 0;
            }

            public static decimal CalculateTotalDiscount(Order order)
            {
                var customerDiscount = CalculateCustomerDiscount(order);
                var weekendBonus = CalculateWeekendBonus(order);

                return customerDiscount + weekendBonus;
            }

            private static bool IsWeekend(DateTime date)
            {
                return date.DayOfWeek == DayOfWeek.Saturday || 
                       date.DayOfWeek == DayOfWeek.Sunday;
            }

            public static string GetDiscountBreakdown(Order order)
            {
                var customerDiscount = CalculateCustomerDiscount(order);
                var weekendBonus = CalculateWeekendBonus(order);
                var total = customerDiscount + weekendBonus;

                return $"Customer ({order.CustomerType}): ${customerDiscount:F2}, " +
                       $"Weekend: ${weekendBonus:F2}, Total: ${total:F2}";
            }
        }

        public class OrderService
        {
            public decimal CalculateDiscount(Order order)
            {
                Console.WriteLine("→ OrderService.CalculateDiscount()");

                var discount = DiscountCalculator.CalculateTotalDiscount(order);
                Console.WriteLine($"  {DiscountCalculator.GetDiscountBreakdown(order)}");

                return discount;
            }
        }

        public class InvoiceService
        {
            public decimal CalculateFinalAmount(Order order)
            {
                Console.WriteLine("→ InvoiceService.CalculateFinalAmount()");

                var discount = DiscountCalculator.CalculateTotalDiscount(order);
                var finalAmount = order.Total - discount;

                Console.WriteLine($"  Original: ${order.Total:F2}");
                Console.WriteLine($"  {DiscountCalculator.GetDiscountBreakdown(order)}");
                Console.WriteLine($"  Final: ${finalAmount:F2}");

                return finalAmount;
            }
        }

        public class ReportService
        {
            public void GenerateDiscountReport(Order order)
            {
                Console.WriteLine("→ ReportService.GenerateDiscountReport()");

                var discount = DiscountCalculator.CalculateTotalDiscount(order);
                Console.WriteLine($"  Report: {DiscountCalculator.GetDiscountBreakdown(order)}");
            }
        }
    }

    public static class BusinessRulesDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - Duplicated Business Rules:");
            Console.WriteLine("Discount calculation repeated in 3 services\n");

            var order = new Order
            {
                Id = 1,
                Total = 1000m,
                CustomerType = "Premium",
                OrderDate = DateTime.Now.Date.AddDays(-(int)DateTime.Now.DayOfWeek + 6) // Saturday
            };

            var orderService = new BadExample.OrderService();
            var invoiceService = new BadExample.InvoiceService();
            var reportService = new BadExample.ReportService();

            orderService.CalculateDiscount(order);
            invoiceService.CalculateFinalAmount(order);
            reportService.GenerateDiscountReport(order);

            Console.WriteLine("\n⚠️  Problems:");
            Console.WriteLine("  • Discount logic duplicated 3 times");
            Console.WriteLine("  • Customer types hard-coded everywhere");
            Console.WriteLine("  • Weekend logic repeated");
            Console.WriteLine("  • Change discount rates = update 3 classes");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - Centralized Business Rules:");
            Console.WriteLine("Single DiscountCalculator with all business logic\n");

            var order = new Order
            {
                Id = 1,
                Total = 1000m,
                CustomerType = "Premium",
                OrderDate = DateTime.Now.Date.AddDays(-(int)DateTime.Now.DayOfWeek + 6) // Saturday
            };

            var orderService = new GoodExample.OrderService();
            var invoiceService = new GoodExample.InvoiceService();
            var reportService = new GoodExample.ReportService();

            orderService.CalculateDiscount(order);
            invoiceService.CalculateFinalAmount(order);
            reportService.GenerateDiscountReport(order);

            Console.WriteLine("\n✓ Benefits:");
            Console.WriteLine("  • Single DiscountCalculator class");
            Console.WriteLine("  • Customer discounts in dictionary");
            Console.WriteLine("  • Centralized weekend logic");
            Console.WriteLine("  • Change rates once = affects all services");
        }
    }
}
