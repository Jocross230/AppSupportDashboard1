namespace AppSupportDashboard1.RepositoryLayer
{
    public interface IUserProfileRepository
    {
        Task<int> UpdateCustomerNameAsync(string cusNum, string customerName);
        Task<int> UpdateUsernameAsync(string cusNum, string Username);
        Task<int> UpdatePhoneAsync(string cusNum, string phone);
        Task<int> UpdateDeviceIdAsync(string cusNum, string deviceId);
        Task<int> UpdateTokenStatusByCusNumAsync(string cusNum, string status);
        Task<int> UpdateTokenStatusByUsernameAsync(string username, string status);
    }
}
