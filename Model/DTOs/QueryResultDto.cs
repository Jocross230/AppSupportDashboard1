namespace AppSupportDashboard1.Model.DTOs
{
    public class QueryResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public object? Data { get; set; }
        public PaginationInfo? Pagination { get; set; }
    }
}
