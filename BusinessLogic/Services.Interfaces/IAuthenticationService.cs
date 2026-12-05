using DTO.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace BusinessLogic.Services.Interfaces
{
    public interface IAuthenticationService
    {
        public Task<IdentityResult> RegisterAsync(RegisterDto dto);
        public Task<bool> LoginAsync(LoginDto dto);
        Task<string> GetCurrentUserId();
    }
}
