using AppSupportDashboard1.Model.DTOs;

namespace AppSupportDashboard1.Interface
{
    public interface ITokenService
    {
        Task<QueryResultDto> DeleteTokenByAccountAsync(string account);
        Task<QueryResultDto> ResetTryCountAsync(string account, string? username = null);
    }
}
