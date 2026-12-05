using Entities.UserModule;

namespace Entities.PostsModule
{
    public class SocialPost
    {
        public Guid Id { get; set; }
        public string AuthorId { get; set;} = null!;
        public virtual DepartmentUser Author { get; set; } = null!;
        public virtual List<DepartmentUser> Likers { get; set; } = [];
        public string Text { get; set; } = null!;
    }
}
