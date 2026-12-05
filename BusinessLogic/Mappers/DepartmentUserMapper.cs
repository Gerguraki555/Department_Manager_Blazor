using BusinessLogic.Mappers.Interfaces;
using DTO.UserManagement;
using Entities.UserModule;
using Microsoft.AspNetCore.Identity;

namespace BusinessLogic.Mappers
{
    public class DepartmentUserMapper : IDepartmentUserMapper
    {
        public DepartmentUser MapRegisterDtoToNewUser(RegisterDto dto)
        {
            return new DepartmentUser
            {
                UserName = dto.UserName,
                Email = dto.Email
            };
        }
    }
}
