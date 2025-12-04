using AppSupportDashboard1.Interface;
using AppSupportDashboard1.Model.DTOs;
using AppSupportDashboard1.RepositoryLayer;

namespace AppSupportDashboard1.Services
{
    public class RexceptionLimitService : IRexceptionLimitService
    {
        private readonly IRexceptionLimitRepository _repo;
        private readonly ILogger<RexceptionLimitService> _log;

        public RexceptionLimitService(IRexceptionLimitRepository repo, ILogger<RexceptionLimitService> log)
        {
            _repo = repo;
            _log = log;
        }

        public async Task<QueryResultDto> UpdateLimitAsync(RexceptionLimitUpdateDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username))
                return new QueryResultDto { Success = false, Message = "Username is required." };

            int affected = 0;

            try
            {
                affected = await _repo.UpdateLimitAsync(request.Username, request.LimitAmount);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to update limit for Username={Username}", request.Username);
                return new QueryResultDto { Success = false, Message = ex.Message };
            }

            return new QueryResultDto
            {
                Success = true,
                Message = $"Rexception limit updated successfully. Rows affected = {affected}",
                Data = new { affected }
            };
        }
    }

}
