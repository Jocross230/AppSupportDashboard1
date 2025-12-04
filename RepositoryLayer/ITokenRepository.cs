namespace AppSupportDashboard1.RepositoryLayer
{
    public interface ITokenRepository
    {
        Task<int> DeleteByAccountAsync(string account);
        Task<int> ResetTryCountByAccountAsync(string account);
        Task<int> ResetTryCountByUsernameAsync(string username);
    }
}
