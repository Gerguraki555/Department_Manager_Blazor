using Entities.PostsModule;
using Entities.UserModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configuration
{
    internal class SocialPostsConfiguration : IEntityTypeConfiguration<SocialPost>
    {
        public void Configure(EntityTypeBuilder<SocialPost> builder)
        {
            builder.ToTable("SocialPosts");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Author)
                .WithMany(x => x.SocialPosts)
                .HasForeignKey(x => x.AuthorId)
                .IsRequired();
        }
    }
}
