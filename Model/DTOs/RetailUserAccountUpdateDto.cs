namespace AppSupportDashboard1.Model.DTOs
{
    public class RetailUserAccountUpdateDto
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string? AccountName { get; set; }
        public string? admin_limit { get; set; }
        public string? user_limit { get; set; }
    }
}
