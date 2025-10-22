using System;
using System.Collections.Generic;
using System.Linq;

namespace DRY_Principle.DataAccessExample
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string Category { get; set; } = "";
    }

    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
    }

    // ❌ BAD: Repeated database access patterns
    namespace BadExample
    {
        public class ProductRepository
        {
            private List<Product> _products = new()
            {
                new Product { Id = 1, Name = "Laptop", Price = 1200m, Category = "Electronics" },
                new Product { Id = 2, Name = "Book", Price = 25m, Category = "Education" }
            };

            public Product GetById(int id)
            {
                // Repeated connection and error handling pattern
                try
                {
                    Console.WriteLine("  → Opening database connection...");
                    Console.WriteLine("  → Executing query: SELECT * FROM Products WHERE Id = @id");

                    var product = _products.FirstOrDefault(p => p.Id == id);

                    Console.WriteLine("  → Closing database connection...");
                    return product ?? new Product();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ Database error: {ex.Message}");
                    Console.WriteLine("  → Rolling back transaction...");
                    Console.WriteLine("  → Closing database connection...");
                    throw;
                }
            }

            public IEnumerable<Product> GetAll()
            {
                // Same connection pattern repeated
                try
                {
                    Console.WriteLine("  → Opening database connection...");
                    Console.WriteLine("  → Executing query: SELECT * FROM Products");

                    var products = _products.ToList();

                    Console.WriteLine("  → Closing database connection...");
                    return products;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ Database error: {ex.Message}");
                    Console.WriteLine("  → Rolling back transaction...");
                    Console.WriteLine("  → Closing database connection...");
                    throw;
                }
            }

            public void Add(Product product)
            {
                // Same pattern again
                try
                {
                    Console.WriteLine("  → Opening database connection...");
                    Console.WriteLine("  → Starting transaction...");
                    Console.WriteLine("  → Executing query: INSERT INTO Products...");

                    _products.Add(product);

                    Console.WriteLine("  → Committing transaction...");
                    Console.WriteLine("  → Closing database connection...");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ Database error: {ex.Message}");
                    Console.WriteLine("  → Rolling back transaction...");
                    Console.WriteLine("  → Closing database connection...");
                    throw;
                }
            }
        }

        public class CustomerRepository
        {
            private List<Customer> _customers = new()
            {
                new Customer { Id = 1, Name = "John Doe", Email = "john@example.com" }
            };

            public Customer GetById(int id)
            {
                // Same connection pattern duplicated
                try
                {
                    Console.WriteLine("  → Opening database connection...");
                    Console.WriteLine("  → Executing query: SELECT * FROM Customers WHERE Id = @id");

                    var customer = _customers.FirstOrDefault(c => c.Id == id);

                    Console.WriteLine("  → Closing database connection...");
                    return customer ?? new Customer();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ Database error: {ex.Message}");
                    Console.WriteLine("  → Rolling back transaction...");
                    Console.WriteLine("  → Closing database connection...");
                    throw;
                }
            }

            public void Add(Customer customer)
            {
                // Duplicate pattern
                try
                {
                    Console.WriteLine("  → Opening database connection...");
                    Console.WriteLine("  → Starting transaction...");
                    Console.WriteLine("  → Executing query: INSERT INTO Customers...");

                    _customers.Add(customer);

                    Console.WriteLine("  → Committing transaction...");
                    Console.WriteLine("  → Closing database connection...");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ Database error: {ex.Message}");
                    Console.WriteLine("  → Rolling back transaction...");
                    Console.WriteLine("  → Closing database connection...");
                    throw;
                }
            }
        }
    }

    // ✅ GOOD: DRY data access with base repository
    namespace GoodExample
    {
        public abstract class BaseRepository<T>
        {
            protected abstract List<T> GetDataSource();
            protected abstract string GetTableName();

            protected TResult ExecuteWithConnection<TResult>(Func<TResult> operation, string operationName)
            {
                try
                {
                    Console.WriteLine("  → Opening database connection...");
                    Console.WriteLine($"  → Executing operation: {operationName}");

                    var result = operation();

                    Console.WriteLine("  → Closing database connection...");
                    return result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ Database error: {ex.Message}");
                    Console.WriteLine("  → Rolling back transaction...");
                    Console.WriteLine("  → Closing database connection...");
                    throw;
                }
            }

            protected void ExecuteWithTransaction(Action operation, string operationName)
            {
                try
                {
                    Console.WriteLine("  → Opening database connection...");
                    Console.WriteLine("  → Starting transaction...");
                    Console.WriteLine($"  → Executing operation: {operationName}");

                    operation();

                    Console.WriteLine("  → Committing transaction...");
                    Console.WriteLine("  → Closing database connection...");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ Database error: {ex.Message}");
                    Console.WriteLine("  → Rolling back transaction...");
                    Console.WriteLine("  → Closing database connection...");
                    throw;
                }
            }
        }

        public class ProductRepository : BaseRepository<Product>
        {
            private List<Product> _products = new()
            {
                new Product { Id = 1, Name = "Laptop", Price = 1200m, Category = "Electronics" },
                new Product { Id = 2, Name = "Book", Price = 25m, Category = "Education" }
            };

            protected override List<Product> GetDataSource() => _products;
            protected override string GetTableName() => "Products";

            public Product GetById(int id)
            {
                return ExecuteWithConnection(() =>
                {
                    return _products.FirstOrDefault(p => p.Id == id) ?? new Product();
                }, $"SELECT * FROM {GetTableName()} WHERE Id = {id}");
            }

            public IEnumerable<Product> GetAll()
            {
                return ExecuteWithConnection(() =>
                {
                    return _products.ToList();
                }, $"SELECT * FROM {GetTableName()}");
            }

            public void Add(Product product)
            {
                ExecuteWithTransaction(() =>
                {
                    _products.Add(product);
                }, $"INSERT INTO {GetTableName()}");
            }
        }

        public class CustomerRepository : BaseRepository<Customer>
        {
            private List<Customer> _customers = new()
            {
                new Customer { Id = 1, Name = "John Doe", Email = "john@example.com" }
            };

            protected override List<Customer> GetDataSource() => _customers;
            protected override string GetTableName() => "Customers";

            public Customer GetById(int id)
            {
                return ExecuteWithConnection(() =>
                {
                    return _customers.FirstOrDefault(c => c.Id == id) ?? new Customer();
                }, $"SELECT * FROM {GetTableName()} WHERE Id = {id}");
            }

            public void Add(Customer customer)
            {
                ExecuteWithTransaction(() =>
                {
                    _customers.Add(customer);
                }, $"INSERT INTO {GetTableName()}");
            }
        }
    }

    public static class DataAccessDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - Repeated Data Access Patterns:");
            Console.WriteLine("Connection handling duplicated in every method\n");

            var productRepo = new BadExample.ProductRepository();
            var customerRepo = new BadExample.CustomerRepository();

            Console.WriteLine("Product Repository:");
            var product = productRepo.GetById(1);
            Console.WriteLine($"  Found: {product.Name}");

            productRepo.Add(new Product { Id = 3, Name = "Phone", Price = 800m, Category = "Electronics" });

            Console.WriteLine("\nCustomer Repository:");
            var customer = customerRepo.GetById(1);
            Console.WriteLine($"  Found: {customer.Name}");

            Console.WriteLine("\n⚠️  Problems:");
            Console.WriteLine("  • Connection handling code repeated 6+ times");
            Console.WriteLine("  • Error handling duplicated everywhere");
            Console.WriteLine("  • Transaction logic copy-pasted");
            Console.WriteLine("  • Hard to change database connection logic");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - DRY Data Access:");
            Console.WriteLine("Centralized connection and transaction handling\n");

            var productRepo = new GoodExample.ProductRepository();
            var customerRepo = new GoodExample.CustomerRepository();

            Console.WriteLine("Product Repository:");
            var product = productRepo.GetById(1);
            Console.WriteLine($"  Found: {product.Name}");

            productRepo.Add(new Product { Id = 3, Name = "Phone", Price = 800m, Category = "Electronics" });

            Console.WriteLine("\nCustomer Repository:");
            var customer = customerRepo.GetById(1);
            Console.WriteLine($"  Found: {customer.Name}");

            Console.WriteLine("\n✓ Benefits:");
            Console.WriteLine("  • BaseRepository handles all connection logic");
            Console.WriteLine("  • Error handling centralized");
            Console.WriteLine("  • Transaction management reused");
            Console.WriteLine("  • Easy to modify database behavior globally");
        }
    }
}
