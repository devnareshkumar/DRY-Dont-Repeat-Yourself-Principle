using System;
using System.Collections.Generic;

namespace DRY_Principle.ConfigurationExample
{
    // ❌ BAD: Hard-coded values scattered throughout code
    namespace BadExample
    {
        public class EmailService
        {
            public void SendEmail(string to, string subject, string body)
            {
                // Hard-coded SMTP settings
                string smtpServer = "smtp.gmail.com";
                int smtpPort = 587;
                string username = "app@company.com";
                int timeout = 30000;

                Console.WriteLine($"  → Sending email via {smtpServer}:{smtpPort}");
                Console.WriteLine($"  → From: {username}");
                Console.WriteLine($"  → To: {to}");
                Console.WriteLine($"  → Subject: {subject}");
                Console.WriteLine($"  → Timeout: {timeout}ms");
            }
        }

        public class DatabaseService
        {
            public void ConnectToDatabase()
            {
                // Hard-coded connection settings
                string server = "sql.company.com";
                string database = "AppDB";
                string username = "appuser";
                int timeout = 30000;
                int maxConnections = 100;

                Console.WriteLine($"  → Connecting to {server}/{database}");
                Console.WriteLine($"  → Username: {username}");
                Console.WriteLine($"  → Timeout: {timeout}ms");
                Console.WriteLine($"  → Max connections: {maxConnections}");
            }
        }

        public class ApiService
        {
            public void CallExternalApi()
            {
                // Hard-coded API settings
                string baseUrl = "https://api.external.com";
                string apiKey = "abc123def456";
                int timeout = 30000;
                int retryCount = 3;

                Console.WriteLine($"  → Calling API: {baseUrl}");
                Console.WriteLine($"  → API Key: {apiKey}");
                Console.WriteLine($"  → Timeout: {timeout}ms");
                Console.WriteLine($"  → Retry count: {retryCount}");
            }
        }
    }

    // ✅ GOOD: Centralized configuration management
    namespace GoodExample
    {
        public static class AppConfig
        {
            // Email Configuration
            public static class Email
            {
                public static string SmtpServer => "smtp.gmail.com";
                public static int SmtpPort => 587;
                public static string Username => "app@company.com";
                public static int TimeoutMs => 30000;
            }

            // Database Configuration
            public static class Database
            {
                public static string Server => "sql.company.com";
                public static string DatabaseName => "AppDB";
                public static string Username => "appuser";
                public static int TimeoutMs => 30000;
                public static int MaxConnections => 100;
            }

            // API Configuration
            public static class Api
            {
                public static string BaseUrl => "https://api.external.com";
                public static string ApiKey => "abc123def456";
                public static int TimeoutMs => 30000;
                public static int RetryCount => 3;
            }

            // Common settings
            public static class Common
            {
                public static int DefaultTimeoutMs => 30000;
                public static string CompanyName => "TechCorp";
                public static string Version => "1.0.0";
            }
        }

        public class EmailService
        {
            public void SendEmail(string to, string subject, string body)
            {
                Console.WriteLine($"  → Sending email via {AppConfig.Email.SmtpServer}:{AppConfig.Email.SmtpPort}");
                Console.WriteLine($"  → From: {AppConfig.Email.Username}");
                Console.WriteLine($"  → To: {to}");
                Console.WriteLine($"  → Subject: {subject}");
                Console.WriteLine($"  → Timeout: {AppConfig.Email.TimeoutMs}ms");
            }
        }

        public class DatabaseService
        {
            public void ConnectToDatabase()
            {
                Console.WriteLine($"  → Connecting to {AppConfig.Database.Server}/{AppConfig.Database.DatabaseName}");
                Console.WriteLine($"  → Username: {AppConfig.Database.Username}");
                Console.WriteLine($"  → Timeout: {AppConfig.Database.TimeoutMs}ms");
                Console.WriteLine($"  → Max connections: {AppConfig.Database.MaxConnections}");
            }
        }

        public class ApiService
        {
            public void CallExternalApi()
            {
                Console.WriteLine($"  → Calling API: {AppConfig.Api.BaseUrl}");
                Console.WriteLine($"  → API Key: {AppConfig.Api.ApiKey}");
                Console.WriteLine($"  → Timeout: {AppConfig.Api.TimeoutMs}ms");
                Console.WriteLine($"  → Retry count: {AppConfig.Api.RetryCount}");
            }
        }
    }

    public static class ConfigurationDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - Hard-coded Configuration:");
            Console.WriteLine("Settings scattered across multiple classes\n");

            var emailService = new BadExample.EmailService();
            var dbService = new BadExample.DatabaseService();
            var apiService = new BadExample.ApiService();

            Console.WriteLine("Email Service:");
            emailService.SendEmail("user@example.com", "Test", "Hello World");

            Console.WriteLine("\nDatabase Service:");
            dbService.ConnectToDatabase();

            Console.WriteLine("\nAPI Service:");
            apiService.CallExternalApi();

            Console.WriteLine("\n⚠️  Problems:");
            Console.WriteLine("  • Timeout duplicated in 3 classes (30000ms)");
            Console.WriteLine("  • Change server = update multiple files");
            Console.WriteLine("  • Hard to maintain different environments");
            Console.WriteLine("  • Magic numbers and strings everywhere");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - Centralized Configuration:");
            Console.WriteLine("Single source of truth for all settings\n");

            var emailService = new GoodExample.EmailService();
            var dbService = new GoodExample.DatabaseService();
            var apiService = new GoodExample.ApiService();

            Console.WriteLine("Email Service:");
            emailService.SendEmail("user@example.com", "Test", "Hello World");

            Console.WriteLine("\nDatabase Service:");
            dbService.ConnectToDatabase();

            Console.WriteLine("\nAPI Service:");
            apiService.CallExternalApi();

            Console.WriteLine("\n✓ Benefits:");
            Console.WriteLine("  • Single AppConfig class for all settings");
            Console.WriteLine("  • Change timeout once = affects all services");
            Console.WriteLine("  • Easy environment-specific configurations");
            Console.WriteLine("  • No magic numbers or hard-coded strings");
        }
    }
}
