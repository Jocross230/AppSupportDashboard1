namespace AppSupportDashboard1.RepositoryLayer
{
    public interface IAccountRepository
    {
        Task<int> DisableUserProfileAsync(string cusNum, string username);
        Task<int> DisableUserAccountsAsync(IEnumerable<Guid> accountIds, int pinTryCount, string status, string canDisplay);
        Task<int> EnableUserProfileAsync(string accountNumber);


    }
}
