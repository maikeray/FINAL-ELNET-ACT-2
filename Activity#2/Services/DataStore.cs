using Activity_2.Models;

namespace Activity_2.Services
{
    public class DataStore
    {
        public static List<UserRegistration> Users { get; set; } = new();
        public static List<Transaction> Transactions { get; set; } = new();
        public static int UserIdCounter { get; set; } = 1;
        public static int TransactionIdCounter { get; set; } = 1;

        static DataStore()
        {
            // Seed Admin user
            Users.Add(new UserRegistration
            {
                Id = UserIdCounter++,
                Name = "Admin User",
                Email = "admin@demo.com",
                Age = 30,
                Password = "Admin123",
                ConfirmPassword = "Admin123",
                Role = "Admin",
                RegisteredAt = DateTime.Now
            });

            // Seed Guest user
            Users.Add(new UserRegistration
            {
                Id = UserIdCounter++,
                Name = "Guest User",
                Email = "guest@demo.com",
                Age = 25,
                Password = "Guest123",
                ConfirmPassword = "Guest123",
                Role = "Guest",
                RegisteredAt = DateTime.Now
            });

            // Seed sample transactions
            Transactions.Add(new Transaction
            {
                Id = TransactionIdCounter++,
                Description = "Office Supplies",
                Amount = 1500.00m,
                Type = "Debit",
                Category = "Supplies",
                Date = DateTime.Now.AddDays(-2),
                CreatedBy = "admin@demo.com"
            });

            Transactions.Add(new Transaction
            {
                Id = TransactionIdCounter++,
                Description = "Product Sale",
                Amount = 5000.00m,
                Type = "Credit",
                Category = "Sales",
                Date = DateTime.Now.AddDays(-1),
                CreatedBy = "guest@demo.com"
            });
        }
    }
}