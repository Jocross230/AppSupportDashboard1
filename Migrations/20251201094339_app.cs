using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppSupportDashboard1.Migrations
{
    /// <inheritdoc />
    public partial class app : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RexceptionLimits",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    limit_amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    auth_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    datelogged = table.Column<DateTime>(type: "datetime2", nullable: true),
                    datetimelogged = table.Column<DateTime>(type: "datetime2", nullable: true),
                    request_by = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    appr_datelogged = table.Column<DateTime>(type: "datetime2", nullable: true),
                    appr_datetimelogged = table.Column<DateTime>(type: "datetime2", nullable: true),
                    approved_by = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RexceptionLimits", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Tokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Account = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TryCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserAccounts",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Account_number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Branch_code = table.Column<long>(type: "bigint", nullable: true),
                    Cus_num = table.Column<long>(type: "bigint", nullable: true),
                    cus_code = table.Column<long>(type: "bigint", nullable: true),
                    Ledger_code = table.Column<long>(type: "bigint", nullable: true),
                    Sub_acct_code = table.Column<long>(type: "bigint", nullable: true),
                    log_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    log_datetime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created_by = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    can_display = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    user_limit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    admin_limit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    account_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    accounttype = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    special_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    virtual_acct = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    date = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccounts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    Onboard_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id = table.Column<int>(type: "int", nullable: true),
                    Bra_Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cus_Num = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cur_Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Led_Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sub_Acct_Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DPassword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DPin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Default_Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Default_Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Customer_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LogDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Created_By = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status_Change_Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Default_Cus_Num = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    User_Limit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Admin_Limit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Token_Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Device_Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Account_Sync = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pin_Try_Count = table.Column<int>(type: "int", nullable: true),
                    Password_Try_Count = table.Column<int>(type: "int", nullable: true),
                    Onboard_Limit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Admin_Increase = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DesgLastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SecretKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Special_Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Virtual_Acct = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeviceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location_Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TimestampLastLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Channel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pwd_Reset_Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Pwd_Reset_DateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Reset_DropLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Pin_Reset_Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Pin_Reset_DateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.Onboard_Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RexceptionLimits");

            migrationBuilder.DropTable(
                name: "Tokens");

            migrationBuilder.DropTable(
                name: "UserAccounts");

            migrationBuilder.DropTable(
                name: "UserProfiles");
        }
    }
}
