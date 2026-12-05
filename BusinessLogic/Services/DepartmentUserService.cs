using BusinessLogic.Mappers.Interfaces;
using BusinessLogic.Services.Interfaces;
using DTO.UserManagement;
using Entities.UserModule;
using Microsoft.AspNetCore.Identity;
using Repositories.Repositories.Interfaces;

namespace BusinessLogic.Services
{
    public class DepartmentUserService : IDepartmentUserService
    {
        private readonly IPasswordHasher<DepartmentUser> _passwordHasher;
        private readonly IUserEditRepository _userEditRepository;
        private readonly IDepartmentUserMapper _departmentUserMapper;

        public DepartmentUserService(
             IPasswordHasher<DepartmentUser> passwordHasher,
            IUserEditRepository userEditRepository,
            IDepartmentUserMapper departmentUserMapper
            )
        {
            _passwordHasher = passwordHasher;
            _userEditRepository = userEditRepository;
            _departmentUserMapper = departmentUserMapper;
        }
        public async Task<IdentityResult> RegisterAsync(RegisterDto dto)
        {
            var newUser = _departmentUserMapper.MapRegisterDtoToNewUser(dto);
            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, dto.Password);
            var result = await _userEditRepository.RegisterAsync(newUser);
            return result;
        }
    }
}
