using Entities.SocialPostsModule;

namespace Repositories.Repositories.Interfaces
{
    public interface ISocialPostReactionEditRepository
    {
        void Add(SocialPostReaction reaction);
        void Update(SocialPostReaction reaction);
    }
}
