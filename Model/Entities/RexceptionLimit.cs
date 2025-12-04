namespace AppSupportDashboard1.Model.Entities
{
    public class RexceptionLimit
    {
        public string? id { get; set; }
        public string? username { get; set; }

        public decimal? limit_amount { get; set; }

        public string? source { get; set; }
        public string? auth_type { get; set; }

        public DateTime? datelogged { get; set; }
        public DateTime? datetimelogged { get; set; }

        public string request_by { get; set; }

        public DateTime? appr_datelogged { get; set; }
        public DateTime? appr_datetimelogged { get; set; }

        public string approved_by { get; set; }
        public string status { get; set; }
    }
}
