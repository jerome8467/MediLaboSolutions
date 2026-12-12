using Microsoft.AspNetCore.Identity;
using Users.Database.Entity;
using Users.Database.Repository.Interface;

namespace Users.Database.Repository
{
    public class LoginRepository : ILoginRepository
    {

        private readonly UserManager<UserAccount> _userManager;

        public LoginRepository(UserManager<UserAccount> userManager)
        {
            _userManager = userManager;
        }


        public async Task<UserAccount?> FindUserByUserName(string username)
        {
            return await _userManager.FindByNameAsync(username);
        }

        public async Task<bool> CheckPassword(UserAccount userAccount, string password)
        {
            return await _userManager.CheckPasswordAsync(userAccount, password);
        }

        public async Task<string?> GetRoleByUser(UserAccount userAccount)
        {
            IList<string> roles = await _userManager.GetRolesAsync(userAccount);
            return roles.FirstOrDefault();
        }
    }
}
