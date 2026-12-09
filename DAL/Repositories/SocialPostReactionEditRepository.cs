using Data.DbContext;
using Entities.SocialPostsModule;
using Repositories.Repositories.Interfaces;

namespace Repositories.Repositories
{
    public class SocialPostReactionEditRepository : ISocialPostReactionEditRepository
    {
        public IdentityUserDbContext _dbContext;
        public SocialPostReactionEditRepository(
            IdentityUserDbContext dbContext
            )
        {
            _dbContext = dbContext;
        }

        public async Task AddReaction(SocialPostReaction reaction)
        {
            await _dbContext.SocialPostReactions.AddAsync(reaction);
        }
    }
}
