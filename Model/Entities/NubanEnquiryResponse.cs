namespace AppSupportDashboard1.Model.Entities
{
    public class NubanEnquiryResponse
    {
        public string ResponseCode { get; set; }
        public string ResponseDescription { get; set; }
        public List<NubanItem> Items { get; set; }
    }
}
