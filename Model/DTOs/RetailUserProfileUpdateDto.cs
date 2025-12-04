namespace AppSupportDashboard1.Model.DTOs
{
    public class RetailUserProfileUpdateDto
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string? Username { get; set; }

        public string? CustomerName { get; set; }
        public string? DefaultPhone { get; set; }
        public string? DeviceId { get; set; }
        public string? TokenStatus { get; set; }
    }
}
