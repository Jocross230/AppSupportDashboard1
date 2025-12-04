namespace AppSupportDashboard1.Model.Entities.CoralPay
{
    public class PackageCommissionAndConvenience
    {
        public int Id { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public decimal CommissionFee { get; set; }
        public string? OtherInfo { get; set; }
    }
}
