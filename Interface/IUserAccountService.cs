using AppSupportDashboard1.Model.DTOs;

namespace AppSupportDashboard1.Interface
{
    public interface IUserAccountService
    {
        Task<QueryResultDto> UpdateAccountAsync(RetailUserAccountUpdateDto request);
    }
}
