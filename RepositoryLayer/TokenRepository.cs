using AppSupportDashboard1.Data;
using Microsoft.EntityFrameworkCore;

namespace AppSupportDashboard1.RepositoryLayer
{
    public class TokenRepository : ITokenRepository
    {
        private readonly MonitorDbContext _db;

        public TokenRepository(MonitorDbContext db)
        {
            _db = db;
        }

        public async Task<int> DeleteByAccountAsync(string account)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                "DELETE FROM dbo.token_tbl WHERE account = {0}", account);
        }

        public async Task<int> ResetTryCountByAccountAsync(string account)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                "UPDATE dbo.token_tbl SET trycount = 0 WHERE account = {0}", account);
        }

        public async Task<int> ResetTryCountByUsernameAsync(string username)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                "UPDATE dbo.token_tbl SET trycount = 0 WHERE username = {0}", username);
        }
    }

}
