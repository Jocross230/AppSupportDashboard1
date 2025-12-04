namespace AppSupportDashboard1.Model.Entities.CoralPay
{
    public class CoralTransaction
    {
        public string Id { get; set; } = null!;
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Narration { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string PackageName { get; set; } = string.Empty;
    }
}
