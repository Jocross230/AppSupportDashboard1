namespace AppSupportDashboard1.Model.Entities
{
    public class Transaction
    {
        public int? Id { get; set; }
        public string? BillPaymentProductId { get; set; }
        public double Amount { get; set; }
        public string? TransactionRef { get; set; } = string.Empty;
        public string? Name { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public string? CustomerId { get; set; }
        public DateTime? Date { get; set; }
        public string? Status { get; set; } = string.Empty;

    }
}
