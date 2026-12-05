using Entities.UserModule;
using Microsoft.AspNetCore.Identity;

namespace Repositories.Repositories.Interfaces
{
    public interface IUserEditRepository
    {
        public Task<IdentityResult> RegisterAsync(DepartmentUser user);
    }
}
