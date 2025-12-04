namespace AppSupportDashboard1.Model.Entities.CoralPay
{
    public class SmsLog
    {
        public string Id { get; set; } = null!;
        public string CustomerId { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }
}
