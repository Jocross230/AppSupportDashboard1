using AppSupportDashboard1.Model.Entities;
using AppSupportDashboard1.Model.Entities.USSD;
using Microsoft.EntityFrameworkCore;

namespace AppSupportDashboard1.Data
{
    public class MonitorDbContext : DbContext
    {
        public MonitorDbContext(DbContextOptions<MonitorDbContext> options) : base(options) { }

        
       // public DbSet<UssdUser> UssdUsers { get; set; } = null!;
       // public DbSet<UserActivity> UserActivities { get; set; } = null!;
        public DbSet<UserProfile> UserProfiles { get; set; }
       // public DbSet<Transaction> Transactions { get; set; } = null!;
        public DbSet<UserAccount> UserAccounts { get; set; } = null!;
        public DbSet<Token> Tokens { get; set; } = null!;
        public DbSet<RexceptionLimit> RexceptionLimits { get; set; } = null!;

       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserAccount>(entity =>
            {
                entity.ToTable("user_accounts", "dbo");
                entity.HasKey(e => e.id);

                entity.Property(e => e.id).HasColumnName("id");
                entity.Property(e => e.Account_number).HasColumnName("Account_number");
                entity.Property(e => e.Branch_code).HasColumnName("Branch_code");
                entity.Property(e => e.Cus_num).HasColumnName("Cus_num");
                entity.Property(e => e.cus_code).HasColumnName("cus_code");
                entity.Property(e => e.Ledger_code).HasColumnName("Ledger_code");
                entity.Property(e => e.Sub_acct_code).HasColumnName("Sub_acct_code");
                entity.Property(e => e.log_date).HasColumnName("log_date");
                entity.Property(e => e.log_datetime).HasColumnName("log_datetime");
                entity.Property(e => e.Created_by).HasColumnName("Created_by");
                entity.Property(e => e.status).HasColumnName("status");
                entity.Property(e => e.can_display).HasColumnName("can_display");
                entity.Property(e => e.user_limit).HasColumnName("user_limit");
                entity.Property(e => e.admin_limit).HasColumnName("admin_limit");
                entity.Property(e => e.account_name).HasColumnName("account_name");
                entity.Property(e => e.accounttype).HasColumnName("accounttype");
                entity.Property(e => e.special_type).HasColumnName("special_type");
                entity.Property(e => e.virtual_acct).HasColumnName("virtual_acct");
                entity.Property(e => e.amount).HasColumnName("amount");
                entity.Property(e => e.date).HasColumnName("date");
            });

            modelBuilder.Entity<Token>(entity =>
            {
                entity.ToTable("token_tbl", "dbo");  // token_server_ex schema if needed: "token_server_ex.dbo.token_tbl"
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Account).HasColumnName("account");
                entity.Property(e => e.Username).HasColumnName("username");
                entity.Property(e => e.TryCount).HasColumnName("trycount");
            });
            modelBuilder.Entity<RexceptionLimit>(entity =>
            {
                entity.ToTable("Rexception_limit", "dbo");
                entity.HasKey(e => e.id);

                entity.Property(e => e.id).HasColumnName("id");
                entity.Property(e => e.username).HasColumnName("username");
                entity.Property(e => e.limit_amount).HasColumnName("limit_amount");
                entity.Property(e => e.source).HasColumnName("source");
                entity.Property(e => e.auth_type).HasColumnName("auth_type");
                entity.Property(e => e.datelogged).HasColumnName("datelogged");
                entity.Property(e => e.datetimelogged).HasColumnName("datetimelogged");
                entity.Property(e => e.request_by).HasColumnName("request_by");
                entity.Property(e => e.appr_datelogged).HasColumnName("appr_datelogged");
                entity.Property(e => e.appr_datetimelogged).HasColumnName("appr_datetimelogged");
                entity.Property(e => e.approved_by).HasColumnName("approved_by");
                entity.Property(e => e.status).HasColumnName("status");
            });

           /* modelBuilder.Entity<UssdUser>(entity =>
            {
                entity.ToTable("ussduser", "dbo");
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<UserActivity>(entity =>
            {
                entity.ToTable("useractivities", "dbo");
                entity.HasKey(e => e.Id);
            });*/

            /*modelBuilder.Entity<UserProfile>(entity =>
            {
                entity.ToTable("user_profile", "dbo");

                
                entity.HasKey(e => e.Id);

                
                entity.Property(e => e.Onboard_Id).HasColumnName("onboard_id");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Bra_Code).HasColumnName("bra_code");
                entity.Property(e => e.Cus_Num).HasColumnName("cus_num");
                entity.Property(e => e.Cur_Code).HasColumnName("cur_code");
                entity.Property(e => e.Led_Code).HasColumnName("led_code");
                entity.Property(e => e.Sub_Acct_Code).HasColumnName("sub_acct_code");
                entity.Property(e => e.Username).HasColumnName("username");
                entity.Property(e => e.DPassword).HasColumnName("dpassword");
                entity.Property(e => e.DPin).HasColumnName("dpin");
                entity.Property(e => e.Default_Phone).HasColumnName("default_phone");
                entity.Property(e => e.Default_Email).HasColumnName("default_email");
                entity.Property(e => e.Customer_Name).HasColumnName("customer_name");
                entity.Property(e => e.LogDate).HasColumnName("logdate");
                entity.Property(e => e.LogDateTime).HasColumnName("logdatetime");
                entity.Property(e => e.Created_By).HasColumnName("created_by");
                entity.Property(e => e.Status_Change_Date).HasColumnName("status_change_date");
                entity.Property(e => e.DStatus).HasColumnName("dstatus");
                entity.Property(e => e.Default_Cus_Num).HasColumnName("default_cus_num");
                entity.Property(e => e.User_Limit).HasColumnName("user_limit");
                entity.Property(e => e.Admin_Limit).HasColumnName("admin_limit");
                entity.Property(e => e.Token_Status).HasColumnName("token_status");
                entity.Property(e => e.Device_Type).HasColumnName("device_type");
                entity.Property(e => e.Account_Sync).HasColumnName("account_sync");
                entity.Property(e => e.Pin_Try_Count).HasColumnName("pin_try_count");
                entity.Property(e => e.Password_Try_Count).HasColumnName("passowrd_try_count");
                entity.Property(e => e.Onboard_Limit).HasColumnName("onboard_limit");
                entity.Property(e => e.LastLoginDate).HasColumnName("lastlogindate");
                entity.Property(e => e.Admin_Increase).HasColumnName("admin_increase");
                entity.Property(e => e.DesgLastLoginDate).HasColumnName("desglastlogindate");
                entity.Property(e => e.SecretKey).HasColumnName("secretKey");
                entity.Property(e => e.Special_Type).HasColumnName("special_type");
                entity.Property(e => e.Virtual_Acct).HasColumnName("virtual_acct");
                entity.Property(e => e.DeviceId).HasColumnName("deviceid");
                entity.Property(e => e.Location).HasColumnName("location");
                entity.Property(e => e.IpAddress).HasColumnName("ipaddress");
                entity.Property(e => e.OS).HasColumnName("os");
                entity.Property(e => e.Location_Address).HasColumnName("location_address");
                entity.Property(e => e.TimestampLastLogin).HasColumnName("timestamplastlogin");
                entity.Property(e => e.Channel).HasColumnName("channel");
                entity.Property(e => e.UserType).HasColumnName("usertype");

                
                entity.Property(e => e.Pwd_Reset_Date).HasColumnName("pwd_reset_date");
                entity.Property(e => e.Pwd_Reset_DateTime).HasColumnName("pwd_reset_datetime");
                entity.Property(e => e.Reset_DropLimit).HasColumnName("reset_droplimit");
                entity.Property(e => e.Pin_Reset_Date).HasColumnName("pin_reset_date");
                entity.Property(e => e.Pin_Reset_DateTime).HasColumnName("pin_reset_datetime");
            });*/

           
           /* modelBuilder.Entity<Transaction>(entity =>
            {
                entity.ToTable("Transactions", "dbo");
                entity.HasKey(e => e.Id);
            });

            base.OnModelCreating(modelBuilder);*/
        }
    }
    
}
