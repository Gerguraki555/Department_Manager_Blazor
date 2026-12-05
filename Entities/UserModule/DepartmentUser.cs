using Entities.PostsModule;
using Microsoft.AspNetCore.Identity;

namespace Entities.UserModule
{
    public class DepartmentUser : IdentityUser
    {
        public virtual List<SocialPost> SocialPosts { get; set; } = [];
        public virtual List<SocialPost> LikedPosts { get; set; } = [];
    }
}
