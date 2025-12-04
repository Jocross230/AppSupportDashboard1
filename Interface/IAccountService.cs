using AppSupportDashboard1.Model.DTOs;

namespace AppSupportDashboard1.Interface
{
    public interface IAccountService
    {
        Task<QueryResultDto> DisableAccountAsync(AccountDisableDto request);
        Task<QueryResultDto> EnableAccountAsync(string accountNumber);
    }
}
