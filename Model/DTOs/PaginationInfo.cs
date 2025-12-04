namespace AppSupportDashboard1.Model.DTOs
{
    public class PaginationInfo
    {
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }
}
