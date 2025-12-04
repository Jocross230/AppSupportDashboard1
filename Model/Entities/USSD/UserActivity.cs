namespace AppSupportDashboard1.Model.Entities.USSD
{
    public class UserActivity
    {
        public string Id { get; set; } = null!;
        public string SessionId { get; set; } = string.Empty;
        public string Cusnum { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public string AccountNo { get; set; } = string.Empty;
        public DateTime? LogDateTime { get; set; }
        public string? Status { get; set; }
        public string? StatusDesc { get; set; }
        public bool? IsRegisteredUser { get; set; }
        public string? Type { get; set; }
        public string? Msisdn { get; set; }
        public string? SelectedBank { get; set; }
        public string? SelectedBankCode { get; set; }
        //network,msg,trans_ex_limit,bills_ex_limit
    }
}
