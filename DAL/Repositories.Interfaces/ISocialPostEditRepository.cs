using Entities.PostsModule;

namespace Repositories.Repositories.Interfaces
{
    public interface ISocialPostEditRepository
    {
        void AddPost(SocialPost socialPost);
        Task<SocialPost?> GetAsync(Guid socialPostId);
    }
}
