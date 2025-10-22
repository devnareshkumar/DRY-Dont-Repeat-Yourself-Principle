using System;
using DRY_Principle.ValidationExample;
using DRY_Principle.ConfigurationExample;
using DRY_Principle.DataAccessExample;
using DRY_Principle.BusinessRulesExample;

namespace DRY_Principle
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================");
            Console.WriteLine("DRY - Don't Repeat Yourself Principle");
            Console.WriteLine("Every Piece of Knowledge Must Have a Single,");
            Console.WriteLine("Unambiguous, Authoritative Representation");
            Console.WriteLine("============================================");

            Console.WriteLine("\n\n=== Example 1: Validation Logic Duplication ===");
            ValidationDemo.RunBadExample();
            ValidationDemo.RunGoodExample();

            Console.WriteLine("\n\n=== Example 2: Configuration Management ===");
            ConfigurationDemo.RunBadExample();
            ConfigurationDemo.RunGoodExample();

            Console.WriteLine("\n\n=== Example 3: Data Access Layer Patterns ===");
            DataAccessDemo.RunBadExample();
            DataAccessDemo.RunGoodExample();

            Console.WriteLine("\n\n=== Example 4: Business Rules Duplication ===");
            BusinessRulesDemo.RunBadExample();
            BusinessRulesDemo.RunGoodExample();

            Console.WriteLine("\n\n============================================");
            Console.WriteLine("DRY Principle Summary:");
            Console.WriteLine("============================================");
            Console.WriteLine("✓ Don't copy-paste code - extract and reuse");
            Console.WriteLine("✓ Single Source of Truth for all knowledge");
            Console.WriteLine("✓ Centralize configuration and constants");
            Console.WriteLine("✓ Extract common patterns into base classes");
            Console.WriteLine("✓ Use helper classes for repeated logic");
            Console.WriteLine("✓ Change once, affect everywhere");
            Console.WriteLine("============================================\n");
        }
    }
}
