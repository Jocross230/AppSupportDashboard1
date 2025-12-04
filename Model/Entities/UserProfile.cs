using System.ComponentModel.DataAnnotations;

namespace AppSupportDashboard1.Model.Entities
{
    public class UserProfile
    {
        [Key] public int?   Onboard_Id { get; set; }
        public int? Id { get; set; }
        public string? Bra_Code { get; set; }
        public string? Cus_Num { get; set; } = string.Empty;
        public string? Cur_Code { get; set; }
        public string? Led_Code { get; set; }
        public string? Sub_Acct_Code { get; set; }
        public string? Username { get; set; }
        public string? DPassword { get; set; }
        public string? DPin { get; set; }
        public string? Default_Phone { get; set; }
        public string? Default_Email { get; set; }
        public string? Customer_Name { get; set; }
        public DateTime? LogDate { get; set; }
        public DateTime? LogDateTime { get; set; }
        public string? Created_By { get; set; }
        public DateTime? Status_Change_Date { get; set; }
        public string? DStatus { get; set; }
        public string? Default_Cus_Num { get; set; }
        public decimal? User_Limit { get; set; }
        public decimal? Admin_Limit { get; set; }
        public string? Token_Status { get; set; }
        public string? Device_Type { get; set; }
        public string? Account_Sync { get; set; }
        public int? Pin_Try_Count { get; set; }
        public int? Password_Try_Count { get; set; }
        public decimal? Onboard_Limit { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public string? Admin_Increase { get; set; }
        public DateTime? DesgLastLoginDate { get; set; }
        public string? SecretKey { get; set; }
        public string? Special_Type { get; set; }
        public string? Virtual_Acct { get; set; }
        public string? DeviceId { get; set; }
        public string? Location { get; set; }
        public string? IpAddress { get; set; }
        public string? OS { get; set; }
        public string? Location_Address { get; set; }
        public DateTime? TimestampLastLogin { get; set; }
        public string? Channel { get; set; }
        public string? UserType { get; set; }

        // RESETTABLE FIELDS (the ones your SQL clears)
        public DateTime? Pwd_Reset_Date { get; set; }
        public DateTime? Pwd_Reset_DateTime { get; set; }
        public decimal? Reset_DropLimit { get; set; }
        public DateTime? Pin_Reset_Date { get; set; }
        public DateTime? Pin_Reset_DateTime { get; set; }
    }
}
