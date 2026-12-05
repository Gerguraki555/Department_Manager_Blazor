using Entities.PostsModule;
using Microsoft.AspNetCore.Identity;

namespace Entities.UserModule
{
    public class DepartmentUser : IdentityUser
    {
        public List<SocialPost> SocialPosts { get; set; } = [];
    }
}
