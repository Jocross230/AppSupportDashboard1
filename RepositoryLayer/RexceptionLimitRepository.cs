using AppSupportDashboard1.Data;
using Microsoft.EntityFrameworkCore;

namespace AppSupportDashboard1.RepositoryLayer
{
    public class RexceptionLimitRepository : IRexceptionLimitRepository
    {
        private readonly MonitorDbContext _db;

        public RexceptionLimitRepository(MonitorDbContext db)
        {
            _db = db;
        }

        public async Task<int> UpdateLimitAsync(string username, decimal limitAmount)
        {
            return await _db.Database.ExecuteSqlRawAsync(
                "UPDATE dbo.Rexception_limit SET limit_amount = {0} WHERE username = {1}",
                limitAmount, username);
        }
    }

}
