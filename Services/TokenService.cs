using AppSupportDashboard1.Interface;
using AppSupportDashboard1.Model.DTOs;
using AppSupportDashboard1.RepositoryLayer;

namespace AppSupportDashboard1.Services
{
    public class TokenService : ITokenService
    {
        private readonly ITokenRepository _repo;
        private readonly ILogger<TokenService> _log;

        public TokenService(ITokenRepository repo, ILogger<TokenService> log)
        {
            _repo = repo;
            _log = log;
        }

        public async Task<QueryResultDto> DeleteTokenByAccountAsync(string account)
        {
            if (string.IsNullOrWhiteSpace(account))
                return new QueryResultDto { Success = false, Message = "Account is required." };

            int affected = await _repo.DeleteByAccountAsync(account);

            return new QueryResultDto
            {
                Success = true,
                Message = $"Deleted token(s) for account {account}. Rows affected = {affected}",
                Data = new { affected }
            };
        }

        public async Task<QueryResultDto> ResetTryCountAsync(string account, string? username = null)
        {
            if (string.IsNullOrWhiteSpace(account) && string.IsNullOrWhiteSpace(username))
                return new QueryResultDto { Success = false, Message = "Account or username must be provided." };

            int affected = 0;

            if (!string.IsNullOrWhiteSpace(account))
                affected += await _repo.ResetTryCountByAccountAsync(account);

            if (!string.IsNullOrWhiteSpace(username))
                affected += await _repo.ResetTryCountByUsernameAsync(username);

            return new QueryResultDto
            {
                Success = true,
                Message = $"TryCount reset successfully. Rows affected = {affected}",
                Data = new { affected }
            };
        }
    }

}
