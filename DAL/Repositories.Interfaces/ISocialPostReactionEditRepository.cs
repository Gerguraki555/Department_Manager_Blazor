using Entities.SocialPostsModule;

namespace Repositories.Repositories.Interfaces
{
    public interface ISocialPostReactionEditRepository
    {
        Task AddReaction(SocialPostReaction reaction);
    }
}
