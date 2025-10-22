using System;
using System.Text.RegularExpressions;

namespace DRY_Principle.ValidationExample
{
    // ❌ BAD: Validation logic duplicated across multiple methods
    namespace BadExample
    {
        public class UserService
        {
            public void RegisterUser(string email, string phone, string password)
            {
                Console.WriteLine("→ RegisterUser called");

                // Email validation duplicated
                if (string.IsNullOrEmpty(email) || !email.Contains("@") || email.Length < 5)
                {
                    throw new ArgumentException("Invalid email format");
                }

                // Phone validation duplicated
                if (string.IsNullOrEmpty(phone) || phone.Length != 10 || !phone.All(char.IsDigit))
                {
                    throw new ArgumentException("Phone must be 10 digits");
                }

                // Password validation duplicated
                if (string.IsNullOrEmpty(password) || password.Length < 8 || 
                    !password.Any(char.IsUpper) || !password.Any(char.IsDigit))
                {
                    throw new ArgumentException("Password must be 8+ chars with uppercase and digit");
                }

                Console.WriteLine($"  ✓ User registered: {email}");
            }

            public void UpdateProfile(string email, string phone, string password)
            {
                Console.WriteLine("→ UpdateProfile called");

                // Same email validation repeated
                if (string.IsNullOrEmpty(email) || !email.Contains("@") || email.Length < 5)
                {
                    throw new ArgumentException("Invalid email format");
                }

                // Same phone validation repeated
                if (string.IsNullOrEmpty(phone) || phone.Length != 10 || !phone.All(char.IsDigit))
                {
                    throw new ArgumentException("Phone must be 10 digits");
                }

                // Same password validation repeated
                if (string.IsNullOrEmpty(password) || password.Length < 8 || 
                    !password.Any(char.IsUpper) || !password.Any(char.IsDigit))
                {
                    throw new ArgumentException("Password must be 8+ chars with uppercase and digit");
                }

                Console.WriteLine($"  ✓ Profile updated: {email}");
            }

            public void ChangePassword(string email, string newPassword)
            {
                Console.WriteLine("→ ChangePassword called");

                // Email validation repeated again
                if (string.IsNullOrEmpty(email) || !email.Contains("@") || email.Length < 5)
                {
                    throw new ArgumentException("Invalid email format");
                }

                // Password validation repeated again
                if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 8 || 
                    !newPassword.Any(char.IsUpper) || !newPassword.Any(char.IsDigit))
                {
                    throw new ArgumentException("Password must be 8+ chars with uppercase and digit");
                }

                Console.WriteLine($"  ✓ Password changed for: {email}");
            }
        }
    }

    // ✅ GOOD: Centralized validation with DRY principle
    namespace GoodExample
    {
        public static class ValidationHelper
        {
            public static void ValidateEmail(string email)
            {
                if (string.IsNullOrEmpty(email))
                    throw new ArgumentException("Email cannot be empty");

                var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (!emailRegex.IsMatch(email))
                    throw new ArgumentException("Invalid email format");
            }

            public static void ValidatePhone(string phone)
            {
                if (string.IsNullOrEmpty(phone))
                    throw new ArgumentException("Phone cannot be empty");

                if (phone.Length != 10 || !phone.All(char.IsDigit))
                    throw new ArgumentException("Phone must be exactly 10 digits");
            }

            public static void ValidatePassword(string password)
            {
                if (string.IsNullOrEmpty(password))
                    throw new ArgumentException("Password cannot be empty");

                if (password.Length < 8)
                    throw new ArgumentException("Password must be at least 8 characters");

                if (!password.Any(char.IsUpper))
                    throw new ArgumentException("Password must contain at least one uppercase letter");

                if (!password.Any(char.IsDigit))
                    throw new ArgumentException("Password must contain at least one digit");
            }
        }

        public class UserService
        {
            public void RegisterUser(string email, string phone, string password)
            {
                Console.WriteLine("→ RegisterUser called");

                // Single source of validation
                ValidationHelper.ValidateEmail(email);
                ValidationHelper.ValidatePhone(phone);
                ValidationHelper.ValidatePassword(password);

                Console.WriteLine($"  ✓ User registered: {email}");
            }

            public void UpdateProfile(string email, string phone, string password)
            {
                Console.WriteLine("→ UpdateProfile called");

                // Reuse same validation
                ValidationHelper.ValidateEmail(email);
                ValidationHelper.ValidatePhone(phone);
                ValidationHelper.ValidatePassword(password);

                Console.WriteLine($"  ✓ Profile updated: {email}");
            }

            public void ChangePassword(string email, string newPassword)
            {
                Console.WriteLine("→ ChangePassword called");

                // Reuse same validation
                ValidationHelper.ValidateEmail(email);
                ValidationHelper.ValidatePassword(newPassword);

                Console.WriteLine($"  ✓ Password changed for: {email}");
            }
        }
    }

    public static class ValidationDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - Duplicated Validation Logic:");
            Console.WriteLine("Same validation code repeated in multiple methods\n");

            var userService = new BadExample.UserService();

            try
            {
                userService.RegisterUser("john@example.com", "1234567890", "Password123");
                userService.UpdateProfile("jane@example.com", "0987654321", "NewPass456");
                userService.ChangePassword("bob@example.com", "ChangedPass789");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ Error: {ex.Message}");
            }

            Console.WriteLine("\n⚠️  Problem: Validation logic duplicated in 3 places!");
            Console.WriteLine("  • Change email validation = update 3 methods");
            Console.WriteLine("  • Bug in validation = fix in 3 places");
            Console.WriteLine("  • Inconsistent validation rules possible");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - DRY Validation:");
            Console.WriteLine("Centralized validation with single source of truth\n");

            var userService = new GoodExample.UserService();

            try
            {
                userService.RegisterUser("john@example.com", "1234567890", "Password123");
                userService.UpdateProfile("jane@example.com", "0987654321", "NewPass456");
                userService.ChangePassword("bob@example.com", "ChangedPass789");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ Error: {ex.Message}");
            }

            Console.WriteLine("\n✓ Benefits:");
            Console.WriteLine("  • Single ValidationHelper class");
            Console.WriteLine("  • Change validation rules in one place");
            Console.WriteLine("  • Consistent validation across all methods");
            Console.WriteLine("  • Easy to test validation separately");
        }
    }
}
