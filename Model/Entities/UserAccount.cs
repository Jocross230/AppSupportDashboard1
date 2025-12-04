namespace AppSupportDashboard1.Model.Entities
{
    public class UserAccount
    {
        public string? id { get; set; }
        public string? Account_number { get; set; }

        public long? Branch_code { get; set; }
        public long? Cus_num { get; set; }
        public long? cus_code { get; set; }
        public long? Ledger_code { get; set; }

        public long? Sub_acct_code { get; set; }

        public DateTime? log_date { get; set; }
        public DateTime? log_datetime { get; set; }

        public string? Created_by { get; set; }
        public string? status { get; set; }
        public string? can_display { get; set; }

        public decimal? user_limit { get; set; }
        public decimal? admin_limit { get; set; }

        public string? account_name { get; set; }
        public string? accounttype { get; set; }
        public string? special_type { get; set; }
        public string? virtual_acct { get; set; }

        public decimal? amount { get; set; }

        public DateTime? date { get; set; }         // date/datetime
        /* public int Id { get; set; }                
         public string Cus_Num { get; set; } = "";  
         public string? Account_Name { get; set; }
         public string? Default_Phone { get; set; }
         public string? Default_Email { get; set; }
         public int Pin_Try_Count { get; set; }
         public string Status { get; set; } = "";
         public string Can_Display { get; set; } = "";*/
    }
}
