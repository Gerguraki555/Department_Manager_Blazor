using Microsoft.EntityFrameworkCore;

namespace Data.Configuration
{
    public static class Configuration
    {
        public static ModelBuilder ApplyDbConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new DepartmentUserConfiguration());
            modelBuilder.ApplyConfiguration(new SocialPostsConfiguration());
            modelBuilder.ApplyConfiguration(new SocialPostsReactionsConfiguration());
            return modelBuilder;
        }

    }
}
