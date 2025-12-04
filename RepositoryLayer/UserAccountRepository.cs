using AppSupportDashboard1.Data;
using Microsoft.EntityFrameworkCore;

namespace AppSupportDashboard1.RepositoryLayer
{
    public class UserAccountRepository : IUserAccountRepository
    {
        private readonly MonitorDbContext _db;

        public UserAccountRepository(MonitorDbContext db)
        {
            _db = db;
        }

        public async Task<int> UpdateAccountNameAsync(string cusNum, string accountName)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                "UPDATE dbo.user_accounts SET account_name = {0} WHERE cus_num = {1}",
                accountName, cusNum);
        }

        public async Task<int> Updateadmin_limitAsync(string cusNum, string phone)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                "UPDATE dbo.user_accounts SET admin_limit = {0} WHERE cus_num = {1}",
                phone, cusNum);
        }

        public async Task<int> Updateuser_limitAsync(string cusNum, string email)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                "UPDATE dbo.user_accounts SET user_limit = {0} WHERE cus_num = {1}",
                email, cusNum);
        }
    }

}
