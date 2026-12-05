using Entities.UserModule;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Data.DbContext
{
    public class IdentityUserDbContext : IdentityDbContext<DepartmentUser>
    {
        public IdentityUserDbContext(DbContextOptions<IdentityUserDbContext> options)
        {
            
        }
    }
}
