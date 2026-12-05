using Core.Enums;
using Entities.PostsModule;
using Entities.UserModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.SocialPostsModule
{
    public class SocialPostReaction
    {
        public Guid Id { get; set; }
        public Guid SocialPostId { get; set; }
        public virtual SocialPost SocialPost { get; set; } = null!;
        public string DepartmentUserId { get; set; } = null!;
        public virtual DepartmentUser DepartmentUser { get; set; } = null!;
        public SocialPostReactionType ReactionType { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
