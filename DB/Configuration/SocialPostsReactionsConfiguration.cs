using Entities.PostsModule;
using Entities.SocialPostsModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Configuration
{
    internal class SocialPostsReactionsConfiguration : IEntityTypeConfiguration<SocialPostReaction>
    {
        public void Configure(EntityTypeBuilder<SocialPostReaction> builder)
        {
            builder.ToTable("SocialPostReactions");

            builder.HasKey(x => x.Id);

            builder.HasOne(a => a.SocialPost)
                .WithMany(q => q.Reactions)
                .HasForeignKey(a => a.SocialPostId);

            builder.HasOne(a => a.DepartmentUser)
                .WithMany(q => q.Reactions)
                .HasForeignKey(a => a.DepartmentUserId);
        }
    }
}
