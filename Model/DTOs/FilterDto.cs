namespace AppSupportDashboard1.Model.DTOs
{
    public class FilterDto
    {
        public string Field { get; set; } = null!;     // e.g. "AccountNo", "Cusnum", "LogDateTime"
        public string Operator { get; set; } = "eq";   // eq, neq, in, contains, startswith, endswith, gt, gte, lt, lte, between
        public object? Value { get; set; }
    }
}
