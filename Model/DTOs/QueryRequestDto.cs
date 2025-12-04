namespace AppSupportDashboard1.Model.DTOs
{
    public class QueryRequestDto
    {
        public string Entity { get; set; } = null!;  // e.g. "UssdUser" or "UserActivity"
        public List<FilterDto>? Filters { get; set; }
        public List<string>? Select { get; set; }   // optional: fields to return
        public SortDto? Sort { get; set; }
        public PaginationDto? Pagination { get; set; }
    }
}
