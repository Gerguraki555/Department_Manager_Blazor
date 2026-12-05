using BusinessLogic.Mappers.Interfaces;
using BusinessLogic.Services.Interfaces;
using DTO.UserManagement;
using Entities.UserModule;
using Microsoft.AspNetCore.Identity;
using Repositories.Repositories.Interfaces;

namespace BusinessLogic.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<DepartmentUser> _userManager;
        private readonly SignInManager<DepartmentUser> _signInManager;
        private readonly IPasswordHasher<DepartmentUser> _passwordHasher;
        private readonly IUserEditRepository _userEditRepository;
        private readonly IDepartmentUserMapper _departmentUserMapper;

        public AuthenticationService(
            UserManager<DepartmentUser> userManager,
            SignInManager<DepartmentUser> signInManager,
             IPasswordHasher<DepartmentUser> passwordHasher,
            IUserEditRepository userEditRepository,
            IDepartmentUserMapper departmentUserMapper
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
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
    }
}
