using Data.DbContext;
using Entities.SocialPostsModule;
using Repositories.Repositories.Interfaces;

namespace Repositories.Repositories
{
    public class SocialPostReactionEditRepository : GenericRepository<SocialPostReaction>, ISocialPostReactionEditRepository
    {
        public IdentityUserDbContext _dbContext;
        public SocialPostReactionEditRepository(
            IdentityUserDbContext dbContext
            ) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public void Add(SocialPostReaction reaction)
        {
            _dbContext.SocialPostReactions.Add(reaction);
        }

        public void Update(SocialPostReaction reaction)
        {
            _dbContext.SocialPostReactions.Update(reaction);
        }

    }
}
