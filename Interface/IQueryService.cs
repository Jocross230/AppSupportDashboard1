using AppSupportDashboard1.Model.DTOs;

namespace AppSupportDashboard1.Interface
{
    public interface IQueryService
    {
        Task<QueryResultDto> QueryAsync(QueryRequestDto request);
    }
}
