using AppSupportDashboard1.Model.DTOs;

namespace AppSupportDashboard1.Interface
{
    public interface IRexceptionLimitService
    {
        Task<QueryResultDto> UpdateLimitAsync(RexceptionLimitUpdateDto request);
    }
}
