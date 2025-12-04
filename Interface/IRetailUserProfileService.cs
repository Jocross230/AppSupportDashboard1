using AppSupportDashboard1.Model.DTOs;

namespace AppSupportDashboard1.Interface
{
    public interface IRetailUserProfileService
    {
        Task<QueryResultDto> ResetProfileAsync(RetailUserResetDto request);
        Task<QueryResultDto> ResetDeviceAsync(RetailUserResetDto request);
        Task<QueryResultDto> UpdateProfileAsync(RetailUserProfileUpdateDto request);
        Task<QueryResultDto> ResetTriesAsync(RetailUserResetDto request);
    }
}
