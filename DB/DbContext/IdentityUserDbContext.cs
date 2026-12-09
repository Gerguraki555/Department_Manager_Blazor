using Data.Configuration;
using Entities.PostsModule;
using Entities.SocialPostsModule;
using Entities.UserModule;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Data.DbContext
{
    public class IdentityUserDbContext : IdentityDbContext<DepartmentUser>
    {
        public IdentityUserDbContext(DbContextOptions<IdentityUserDbContext> options) : base(options)
        {
            
        }

        public DbSet<SocialPost> SocialPosts { get; set; }
        public DbSet<SocialPostReaction> SocialPostReactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyDbConfigurations();
        }
    }
}
