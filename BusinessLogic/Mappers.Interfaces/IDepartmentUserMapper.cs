using DTO.UserManagement;
using Entities.UserModule;

namespace BusinessLogic.Mappers.Interfaces
{
    public interface IDepartmentUserMapper
    {
        public DepartmentUser MapRegisterDtoToNewUser(RegisterDto dto);
    }
}
