using Entities.PostsModule;
using System.Linq.Expressions;

namespace Repositories.Repositories.Interfaces
{
    public interface ISocialPostEditRepository
    {
        void AddPost(SocialPost socialPost);
        Task<SocialPost?> GetAsync(Guid socialPostId);
        Task<SocialPost?> GetAsync(Expression<Func<SocialPost, bool>>? filters, Func<IQueryable<SocialPost>, IQueryable<SocialPost>>? includes);
    }
}
