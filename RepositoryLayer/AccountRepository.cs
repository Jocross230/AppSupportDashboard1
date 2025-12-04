using AppSupportDashboard1.Data;
using Microsoft.EntityFrameworkCore;

namespace AppSupportDashboard1.RepositoryLayer
{
    public class AccountRepository : IAccountRepository
    {
        private readonly MonitorDbContext _db;

        public AccountRepository(MonitorDbContext db)
        {
            _db = db;
        }

        public async Task<int> DisableUserProfileAsync(string cusNum, string username)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                "UPDATE dbo.user_profile SET passowrd_try_count = 99 WHERE cus_num = {0} AND username = {1}",
                cusNum, username);
        }

        public async Task<int> DisableUserAccountsAsync(IEnumerable<Guid> accountIds, int pinTryCount, string status, string canDisplay)
        {
            // Convert list of GUIDs to SQL IN clause
            var ids = string.Join(",", accountIds.Select(id => $"'{id}'"));

            return await _db.Database.ExecuteSqlRawAsync(
                $"UPDATE dbo.user_accounts SET pin_try_count = {pinTryCount}, status = '{status}', can_display = '{canDisplay}' WHERE id IN ({ids})");
        }
        public async Task<int> EnableUserProfileAsync(string cusNum)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                "UPDATE dbo.user_profile SET pin_try_count = 0, passowrd_try_count = 0 WHERE cus_num = {0}",
                cusNum);
        }

    }

}
