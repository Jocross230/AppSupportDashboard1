using AppSupportDashboard1.Data;
using AppSupportDashboard1.Interface;
using AppSupportDashboard1.Model.DTOs;
using AppSupportDashboard1.Model.Entities;
using AppSupportDashboard1.RepositoryLayer;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;

namespace AppSupportDashboard1.Services
{
    public class RetailUserProfileService : IRetailUserProfileService
    {
        private readonly MonitorDbContext _db;
        private readonly IUserProfileRepository _repo;
        private readonly ILogger<RetailUserProfileService> _log;

        public RetailUserProfileService(MonitorDbContext db, ILogger<RetailUserProfileService> log, IUserProfileRepository repo)
        {
            _repo = repo;
            _db = db;
            _log = log;
        }

        public async Task<QueryResultDto> ResetProfileAsync(RetailUserResetDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.AccountNumber))
                return new QueryResultDto { Success = false, Message = "AccountNumber is required" };

            var accountNumber = request.AccountNumber.Trim();
            _log.LogInformation("AskTrack:ResetProfile request for accountNumber={AccountNumber} reason={Reason}", accountNumber, request.Reason);

            string cusNum;

            try
            {
                using var client = new HttpClient();

                var payload = new { nuban = accountNumber };

                var response = await client.PostAsJsonAsync("http://10.11.200.98/stbmiddleware/information/enquirybynuban", payload);

                if (!response.IsSuccessStatusCode)
                    return new QueryResultDto { Success = false, Message = "Failed to retrieve customer number from external service." };

                var apiResult = await response.Content.ReadFromJsonAsync<NubanEnquiryResponse>();

                if (apiResult?.ResponseCode != "00" || apiResult.Items == null || !apiResult.Items.Any())
                    return new QueryResultDto { Success = false, Message = "Customer number not found for this account." };

                cusNum = apiResult.Items.First().CustomerNumber;

                if (string.IsNullOrWhiteSpace(cusNum))
                    return new QueryResultDto { Success = false, Message = "Customer number is empty for this account." };
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Error fetching cus_num for accountNumber={AccountNumber}", accountNumber);
                return new QueryResultDto { Success = false, Message = "Error fetching customer number: " + ex.Message };
            }
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var profile = await _db.UserProfiles
                    .FirstOrDefaultAsync(up => up.Cus_Num == cusNum);

                if (profile == null)
                    return new QueryResultDto { Success = false, Message = $"UserProfile with cus_num '{cusNum}' not found." };

                profile.Pwd_Reset_Date = null;
                profile.Pwd_Reset_DateTime = null;
                profile.Reset_DropLimit = null;
                profile.Pin_Reset_Date = null;
                profile.Pin_Reset_DateTime = null;

                _db.UserProfiles.Update(profile);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                _log.LogInformation("AskTrack:ResetProfile SUCCESS for cusnum={Cusnum}", cusNum);
                return new QueryResultDto { Success = true, Message = "Profile reset successful", Data = new { cusNum } };
            }
            catch (Exception ex)
            {
                try { await tx.RollbackAsync(); } catch {}
                _log.LogError(ex, "Error resetting profile for cusnum={Cusnum}", cusNum);
                return new QueryResultDto { Success = false, Message = "Error: " + ex.Message };
            }
        }
        public async Task<QueryResultDto> ResetDeviceAsync(RetailUserResetDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.AccountNumber))
                return new QueryResultDto { Success = false, Message = "AccountNumber is required." };

            var accountNumber = request.AccountNumber.Trim();

            _log.LogInformation("AskTrack:ResetDevice request for accountNumber={AccountNumber} reason={Reason}",
                accountNumber, request.Reason);
            var cusNumResult = await ResolveCusNumAsync(accountNumber);

            if (!cusNumResult.Success)
                return cusNumResult;   

            string cusNum = cusNumResult.Data.ToString()!;
            using var tx = await _db.Database.BeginTransactionAsync();

            try
            {
                var profile = await _db.UserProfiles
                    .FirstOrDefaultAsync(up => up.Cus_Num == cusNum);

                if (profile == null)
                    return new QueryResultDto { Success = false, Message = $"UserProfile with cus_num '{cusNum}' not found." };

                profile.DeviceId = null;

                _db.UserProfiles.Update(profile);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                _log.LogInformation("AskTrack:ResetDevice SUCCESS for cusNum={CusNum}", cusNum);

                return new QueryResultDto
                {
                    Success = true,
                    Message = "Device reset successful",
                    Data = new { cusNum }
                };
            }
            catch (Exception ex)
            {
                try { await tx.RollbackAsync(); } catch { }

                _log.LogError(ex, "Error resetting device for cusNum={CusNum}", cusNum);
                return new QueryResultDto { Success = false, Message = "Error: " + ex.Message };
            }
        }

        public async Task<QueryResultDto> UpdateProfileAsync(RetailUserProfileUpdateDto request)
        {
            if (request == null)
                return new QueryResultDto { Success = false, Message = "Request cannot be null" };

            if (string.IsNullOrWhiteSpace(request.AccountNumber))
                return new QueryResultDto { Success = false, Message = "Account number is required" };

            
            var cusNum = await GetCusNumFromAccountNumberAsync(request.AccountNumber);

            if (string.IsNullOrEmpty(cusNum))
                return new QueryResultDto { Success = false, Message = "Unable to resolve customer number" };

            int affected = 0;

            
            if (!string.IsNullOrWhiteSpace(request.Username))
            {
                affected += await _repo.UpdateUsernameAsync(cusNum, request.Username);
            }
           
            if (!string.IsNullOrWhiteSpace(request.CustomerName))
            {
                affected += await _repo.UpdateCustomerNameAsync(cusNum, request.CustomerName);
            }

            
            if (!string.IsNullOrWhiteSpace(request.DefaultPhone))
            {
                affected += await _repo.UpdatePhoneAsync(cusNum, request.DefaultPhone);
            }


            if (!string.IsNullOrWhiteSpace(request.DeviceId))
            {
                affected += await _repo.UpdateDeviceIdAsync(cusNum, request.DeviceId);
            }


            if (!string.IsNullOrWhiteSpace(request.TokenStatus))
            {

                affected += await _repo.UpdateTokenStatusByCusNumAsync(cusNum, request.TokenStatus);


                if (!string.IsNullOrWhiteSpace(request.Username))
                {
                    affected += await _repo.UpdateTokenStatusByUsernameAsync(request.Username, request.TokenStatus);
                }
            }


            return new QueryResultDto
            {
                Success = true,
                Message = $"Profile updated successfully. Rows affected = {affected}",
                Data = new { cusNum, affected }
            };
        }
        public async Task<QueryResultDto> ResetTriesAsync(RetailUserResetDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.AccountNumber))
                return new QueryResultDto { Success = false, Message = "AccountNumber is required." };

            var accountNumber = request.AccountNumber.Trim();

            _log.LogInformation("AskTrack:ResetTries request for accountNumber={Account}", accountNumber);

            var cusNumResult = await ResolveCusNumAsync(accountNumber);

            if (!cusNumResult.Success)
                return cusNumResult;

            var cusNum = cusNumResult.Data.ToString()!;

            using var tx = await _db.Database.BeginTransactionAsync();

            try
            {
                var profile = await _db.UserProfiles
                    .FirstOrDefaultAsync(x => x.Cus_Num == cusNum);

                if (profile == null)
                {
                    return new QueryResultDto
                    {
                        Success = false,
                        Message = $"User profile not found for cus_num {cusNum}"
                    };
                }

                profile.Pin_Try_Count = 99;
                profile.Password_Try_Count = 99;

                _db.UserProfiles.Update(profile);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                _log.LogInformation("AskTrack:ResetTries SUCCESS cus_num={CusNum}", cusNum);

                return new QueryResultDto
                {
                    Success = true,
                    Message = "PIN and password try count reset successful.",
                    Data = new { cusNum }
                };
            }
            catch (Exception ex)
            {
                try { await tx.RollbackAsync(); } catch { }

                _log.LogError(ex, "Error resetting tries for cus_num={CusNum}", cusNum);

                return new QueryResultDto
                {
                    Success = false,
                    Message = "Unexpected error: " + ex.Message
                };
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
