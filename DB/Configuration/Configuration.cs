using Microsoft.EntityFrameworkCore;

namespace Data.Configuration
{
    public static class Configuration
    {
        public static ModelBuilder ApplyDbConfigurations(this ModelBuilder modelBuilder)
        {
            return modelBuilder.ApplyConfiguration(new DepartmentUserConfiguration());
        }

    }
}
