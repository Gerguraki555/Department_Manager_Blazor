using Data.DbContext;
using Entities.UserModule;
using Microsoft.AspNetCore.Identity;
using Repositories.Repositories.Interfaces;

namespace Repositories.Repositories
{
    public class UserEditRepository : IUserEditRepository
    {
        public IdentityUserDbContext _userContext;
        public UserEditRepository(
            IdentityUserDbContext userContext)
        {
            _userContext = userContext;
        }
    }
}
