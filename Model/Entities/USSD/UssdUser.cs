namespace AppSupportDashboard1.Model.Entities.USSD
{
    public class UssdUser
    {
        public string Id { get; set; } = null!; 
        public string Cusnum { get; set; } = null!;
        public string AccountNo { get; set; } = null!;
        public string FullName { get; set; } = string.Empty;
        public string Gsm { get; set; } = string.Empty;
        public string GsmWithoutCode { get; set; } = string.Empty;
        public string Ussd_Status { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        
    }
}
