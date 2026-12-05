using BusinessLogic.Mappers.Interfaces;
using BusinessLogic.Services.Interfaces;
using DTO.UserManagement;
using Entities.UserModule;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Repositories.Repositories.Interfaces;
using System.Security.Claims;

namespace BusinessLogic.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<DepartmentUser> _userManager;
        private readonly SignInManager<DepartmentUser> _signInManager;
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly IPasswordHasher<DepartmentUser> _passwordHasher;
        private readonly IUserEditRepository _userEditRepository;
        private readonly IDepartmentUserMapper _departmentUserMapper;

        public AuthenticationService(
            UserManager<DepartmentUser> userManager,
            SignInManager<DepartmentUser> signInManager,
            AuthenticationStateProvider authenticationStateProvider,
             IPasswordHasher<DepartmentUser> passwordHasher,
            IUserEditRepository userEditRepository,
            IDepartmentUserMapper departmentUserMapper
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _authenticationStateProvider = authenticationStateProvider;
            _passwordHasher = passwordHasher;
            _userEditRepository = userEditRepository;
            _departmentUserMapper = departmentUserMapper;
        }
        public async Task<IdentityResult> RegisterAsync(RegisterDto dto)
        {
            var newUser = _departmentUserMapper.MapRegisterDtoToNewUser(dto);
            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, dto.Password);
            return await _userManager.CreateAsync(newUser);
        }

        public async Task<bool> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByNameAsync(dto.UserName);
            if (user == null) { return false; }
            var result = await _signInManager.PasswordSignInAsync(user, dto.Password, true, true);
            return result.Succeeded;
        }

        public async Task<string> GetCurrentUserId()
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            if (user.Identity is not { IsAuthenticated: true })
            {
                return null;
            }
            return authState.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
