using AppSupportDashboard1.Interface;
using AppSupportDashboard1.Model.DTOs;
using AppSupportDashboard1.Model.Entities;
using AppSupportDashboard1.RepositoryLayer;

namespace AppSupportDashboard1.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _repo;
        private readonly ILogger<AccountService> _log;

        public AccountService(IAccountRepository repo, ILogger<AccountService> log)
        {
            _repo = repo;
            _log = log;
        }

        public async Task<QueryResultDto> DisableAccountAsync(AccountDisableDto request)
        {
            if (request == null)
                return new QueryResultDto { Success = false, Message = "Request cannot be null." };

            int affectedProfile = 0;
            int affectedAccounts = 0;

            try
            {
                var resolveResult = await ResolveCusNumAsync(request.accountnumber);
                if (!resolveResult.Success)
                    return resolveResult;

                var cusNum = resolveResult.Data?.ToString();
                if (string.IsNullOrWhiteSpace(cusNum))
                    return new QueryResultDto { Success = false, Message = "Unable to resolve cusNum." };

                if (!string.IsNullOrWhiteSpace(cusNum) && !string.IsNullOrWhiteSpace(request.Username))
                    affectedProfile = await _repo.DisableUserProfileAsync(cusNum, request.Username);

                if (request.AccountIds != null && request.AccountIds.Any())
                    affectedAccounts = await _repo.DisableUserAccountsAsync(request.AccountIds, 99, "_Active", "_Active");

                return new QueryResultDto
                {
                    Success = true,
                    Message = $"Accounts disabled successfully. Profiles affected={affectedProfile}, UserAccounts affected={affectedAccounts}",
                    Data = new { cusNum, affectedProfile, affectedAccounts }
                };
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error disabling accounts for AccountNumber={AccountNumber}", request.accountnumber);
                return new QueryResultDto { Success = false, Message = ex.Message };
            }
           
        }
        public async Task<QueryResultDto> EnableAccountAsync(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                return new QueryResultDto { Success = false, Message = "AccountNumber is required." };

            var resolveResult = await ResolveCusNumAsync(accountNumber);
            if (!resolveResult.Success)
                return resolveResult; 

            var cusNum = resolveResult.Data?.ToString();
            if (string.IsNullOrWhiteSpace(cusNum))
                return new QueryResultDto { Success = false, Message = "Resolved cusNum is empty." };

            try
            {
                int affected = await _repo.EnableUserProfileAsync(cusNum);

                return new QueryResultDto
                {
                    Success = true,
                    Message = $"Account enabled successfully. Rows affected = {affected}",
                    Data = new { cusNum, affected }
                };
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error enabling account for cusNum={CusNum}", cusNum);
                return new QueryResultDto { Success = false, Message = ex.Message };
            }
        }
        private async Task<QueryResultDto> ResolveCusNumAsync(string accountNumber)
        {
            try
            {
                using var client = new HttpClient();

                var payload = new { nuban = accountNumber };

                var response = await client.PostAsJsonAsync(
                    "http://10.11.200.98/stbmiddleware/information/enquirybynuban",
                    payload
                );

                if (!response.IsSuccessStatusCode)
                {
                    return new QueryResultDto
                    {
                        Success = false,
                        Message = "Failed to retrieve customer number from external service."
                    };
                }

                var apiResult = await response.Content.ReadFromJsonAsync<NubanEnquiryResponse>();

                if (apiResult?.ResponseCode != "00"
                    || apiResult.Items == null
                    || !apiResult.Items.Any())
                {
                    return new QueryResultDto
                    {
                        Success = false,
                        Message = "Customer number not found for this account."
                    };
                }

                var cusNum = apiResult.Items.First().CustomerNumber;

                if (string.IsNullOrWhiteSpace(cusNum))
                {
                    return new QueryResultDto
                    {
                        Success = false,
                        Message = "Customer number is empty for this account."
                    };
                }

                return new QueryResultDto
                {
                    Success = true,
                    Data = cusNum
                };
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error resolving cus_num for accountNumber={AccountNumber}", accountNumber);

                return new QueryResultDto
                {
                    Success = false,
                    Message = "Error: " + ex.Message
                };
            }
        }


    }

}
