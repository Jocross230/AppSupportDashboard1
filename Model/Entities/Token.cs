namespace AppSupportDashboard1.Model.Entities
{
    public class Token
    {
        public int Id { get; set; }              
        public string Account { get; set; } = ""; 
        public string? Username { get; set; }    
        public int TryCount { get; set; }
    }
}
