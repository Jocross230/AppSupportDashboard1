namespace AppSupportDashboard1.RepositoryLayer
{
    public interface IUserAccountRepository
    {
        Task<int> UpdateAccountNameAsync(string cusNum, string accountName);
        Task<int> Updateadmin_limitAsync(string cusNum, string phone);
        Task<int> Updateuser_limitAsync(string cusNum, string email);
    }
}
