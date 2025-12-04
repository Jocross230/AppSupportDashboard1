namespace AppSupportDashboard1.RepositoryLayer
{
    public interface IRexceptionLimitRepository
    {
        Task<int> UpdateLimitAsync(string username, decimal limitAmount);
    }
}
