using Users.Database.Entity;

namespace Users.Database.Repository.Interface
{
    public interface ILoginRepository
    {
        Task<UserAccount?> FindUserByUserName(string username);
        Task<bool> CheckPassword(UserAccount userAccount, string password);
        Task<string?> GetRoleByUser(UserAccount userAccount);
    }
}
