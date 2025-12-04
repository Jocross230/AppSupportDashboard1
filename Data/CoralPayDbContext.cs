/*using AppSupportDashboard1.Model.Entities;
using AppSupportDashboard1.Model.Entities.CoralPay;
using AppSupportDashboard1.Model.Entities.USSD;
using Microsoft.EntityFrameworkCore;

namespace AppSupportDashboard1.Data
{
    public class CoralPayDbContext : DbContext
    {
        public CoralPayDbContext(DbContextOptions<CoralPayDbContext> options) : base(options) { }
        public DbSet<CoralTransaction> Transactions { get; set; }
        public DbSet<SmsLog> SmsLogs { get; set; }
        public DbSet<PackageCommissionAndConvenience> PackageCommisionAndConveniences { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CoralTransaction>().ToTable("Transactions", schema: "dbo");
            modelBuilder.Entity<CoralTransaction>().HasKey(u => u.Id);

            modelBuilder.Entity<SmsLog>().ToTable("SmsLogs", schema: "dbo");
            modelBuilder.Entity<SmsLog>().HasKey(u => u.Id);
            modelBuilder.Entity<PackageCommissionAndConvenience>().ToTable("PackageCommissionAndConveniences", schema: "dbo");
            modelBuilder.Entity<PackageCommissionAndConvenience>().HasKey(u => u.Id);
            

            base.OnModelCreating(modelBuilder);
        }
    }
}
*/