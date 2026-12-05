using Entities.UserModule;

namespace Entities.PostsModule
{
    public class SocialPost
    {
        public Guid Id { get; set; }
        public Guid AuthorId { get; set;}
        public DepartmentUser Author { get; set; } = null!;
        public string Text { get; set; } = null!;
        public int LikesCount { get; set; }
    }
}
