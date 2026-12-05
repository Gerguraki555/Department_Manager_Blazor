using DTO.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace BusinessLogic.Services.Interfaces
{
    public interface IDepartmentUserService
    {
        public Task<IdentityResult> RegisterAsync(RegisterDto dto);
        public Task<bool> LoginAsync(LoginDto dto);
    }
}
