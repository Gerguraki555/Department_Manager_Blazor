using Entities.PostsModule;
using Entities.SocialPostsModule;
using Microsoft.AspNetCore.Identity;

namespace Entities.UserModule
{
    public class DepartmentUser : IdentityUser
    {
        public virtual List<SocialPost> SocialPosts { get; set; } = [];
        public virtual List<SocialPostReaction> Reactions { get; set; } = [];
    }
}
