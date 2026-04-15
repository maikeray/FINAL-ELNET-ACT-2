namespace Activity_2.Models
{
    public class DashboardViewModel
    {
        public string Role { get; set; } = "Guest";
        public string UserName { get; set; } = string.Empty;

        // Stats
        public int TotalUsers { get; set; }
        public int TotalTransactions { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal TotalDebits { get; set; }
        public decimal Balance => TotalCredits - TotalDebits;

        // Admin sees all; Guest sees their own
        public List<Transaction> RecentTransactions { get; set; } = new();

        // Admin only
        public List<UserRegistration> AllUsers { get; set; } = new();
    }
}