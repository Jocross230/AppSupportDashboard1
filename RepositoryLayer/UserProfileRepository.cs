using AppSupportDashboard1.Data;
using Microsoft.EntityFrameworkCore;

namespace AppSupportDashboard1.RepositoryLayer
{
    public class UserProfileRepository : IUserProfileRepository
    {
        private readonly MonitorDbContext _db;

        public UserProfileRepository(MonitorDbContext db)
        {
            _db = db;
        }

        public async Task<int> UpdateCustomerNameAsync(string cusNum, string customerName)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                //"UPDATE ibs_db.dbo.user_profile SET CUSTOMER_NAME = {0} WHERE cus_num = {1}",
                "UPDATE ibs_db.dbo.UserProfiles SET CUSTOMER_NAME = {0} WHERE cus_num = {1}",
                customerName, cusNum);
        }
        public async Task<int> UpdateUsernameAsync(string cusNum, string Username)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                //"UPDATE ibs_db.dbo.user_profile SET CUSTOMER_NAME = {0} WHERE cus_num = {1}",
                "UPDATE ibs_db.dbo.UserProfiles SET Username = {0} WHERE cus_num = {1}",
                Username, cusNum);
        }

        public async Task<int> UpdatePhoneAsync(string cusNum, string phone)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                //"UPDATE ibs_db.dbo.user_profile SET default_phone = {0} WHERE cus_num = {1}",
                "UPDATE ibs_db.dbo.UserProfiles SET default_phone = {0} WHERE cus_num = {1}",
                phone, cusNum);
        }

        public async Task<int> UpdateDeviceIdAsync(string cusNum, string deviceId)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                //"UPDATE ibs_db.dbo.user_profile SET deviceid = {0} WHERE cus_num = {1}",
                "UPDATE ibs_db.dbo.UserProfiles SET deviceid = {0} WHERE cus_num = {1}",
                deviceId, cusNum);
        }

        public async Task<int> UpdateTokenStatusByCusNumAsync(string cusNum, string status)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                //"UPDATE ibs_db.dbo.user_profile SET token_status = {0} WHERE cus_num = {1}",
                "UPDATE UserProfiles SET token_status = {0} WHERE cus_num = {1}",
                status, cusNum);
        }

        public async Task<int> UpdateTokenStatusByUsernameAsync(string username, string status)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                //"UPDATE ibs_db.dbo.user_profile SET token_status = {0} WHERE username = {1}",
                "UPDATE ibs_db.dbo.UserProfiles SET token_status = {0} WHERE username = {1}",
                status, username);
        }
    }
}
