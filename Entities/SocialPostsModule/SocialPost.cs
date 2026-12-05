using Entities.SocialPostsModule;
using Entities.UserModule;

namespace Entities.PostsModule
{
    public class SocialPost
    {
        public Guid Id { get; set; }
        public string AuthorId { get; set;} = null!;
        public bool Archived { get; set; } = false;
        public virtual DepartmentUser Author { get; set; } = null!;
        public virtual List<SocialPostReaction> Reactions { get; set; } = [];
        public string Text { get; set; } = null!;
        public DateTimeOffset CreatedAt { get; set; }
    }
}
