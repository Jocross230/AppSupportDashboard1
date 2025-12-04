using AppSupportDashboard1.Interface;
using AppSupportDashboard1.Model.DTOs;
using AppSupportDashboard1.Model.Entities;
using AppSupportDashboard1.RepositoryLayer;

namespace AppSupportDashboard1.Services
{
    public class UserAccountService : IUserAccountService
    {
        private readonly IUserAccountRepository _repo;
        private readonly ILogger<UserAccountService> _log;

        public UserAccountService(IUserAccountRepository repo, ILogger<UserAccountService> log)
        {
            _repo = repo;
            _log = log;
        }

        public async Task<QueryResultDto> UpdateAccountAsync(RetailUserAccountUpdateDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.AccountNumber))
                return new QueryResultDto { Success = false, Message = "AccountNumber is required." };

            int affected = 0;

            var cusNum = await GetCusNumFromAccountNumberAsync(request.AccountNumber);
            if (string.IsNullOrEmpty(cusNum))
                return new QueryResultDto { Success = false, Message = "Unable to resolve customer number." };

            if (!string.IsNullOrWhiteSpace(request.AccountName))
                affected += await _repo.UpdateAccountNameAsync(cusNum, request.AccountName);

            if (!string.IsNullOrWhiteSpace(request.admin_limit))
                affected += await _repo.Updateadmin_limitAsync(cusNum, request.admin_limit);

            if (!string.IsNullOrWhiteSpace(request.user_limit))
                affected += await _repo.Updateuser_limitAsync(cusNum, request.user_limit);

            return new QueryResultDto
            {
                Success = true,
                Message = $"Account updated successfully. Rows affected = {affected}",
                Data = new { cusNum, affected }
            };
        }

        private async Task<string?> GetCusNumFromAccountNumberAsync(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return null;

            try
            {
                using var client = new HttpClient();

                var payload = new { nuban = accountNumber };

                var response = await client.PostAsJsonAsync(
                    "http://10.11.200.98/stbmiddleware/information/enquirybynuban",
                    payload
                );

                if (!response.IsSuccessStatusCode)
                    return null;

                var apiResult = await response.Content.ReadFromJsonAsync<NubanEnquiryResponse>();

                if (apiResult?.ResponseCode != "00" || apiResult.Items == null || !apiResult.Items.Any())
                    return null;

                return apiResult.Items.First().CustomerNumber;
            }
            catch
            {
                return null;
            }
        }
    }

}
