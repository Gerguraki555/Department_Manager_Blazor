using Data.DbContext;
using Entities.UserModule;
using Microsoft.AspNetCore.Identity;
using Repositories.Repositories.Interfaces;

namespace Repositories.Repositories
{
    public class UserEditRepository : IUserEditRepository
    {
        private readonly UserManager<DepartmentUser> _userManager;
        private readonly SignInManager<DepartmentUser> _signInManager;

        public IdentityUserDbContext _userContext;
        public UserEditRepository(
            UserManager<DepartmentUser> userManager, 
            SignInManager<DepartmentUser> signInManager,
            IdentityUserDbContext userContext)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _userContext = userContext;
        }

        public async Task<IdentityResult> RegisterAsync(DepartmentUser user)
        {
            return await _userManager.CreateAsync(user);
        }
    }
}
