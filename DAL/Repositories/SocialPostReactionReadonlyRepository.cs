using Data.DbContext;
using Entities.PostsModule;
using Entities.SocialPostsModule;
using Microsoft.EntityFrameworkCore;
using Repositories.Repositories.Interfaces;

namespace Repositories.Repositories
{
    public class SocialPostReactionReadonlyRepository : GenericRepository<SocialPostReaction>, ISocialPostReactionReadonlyRepository
    {
        public IdentityUserDbContext _dbContext;
        private IQueryable<SocialPostReaction> SocialPostReactions;
        public SocialPostReactionReadonlyRepository(
            IdentityUserDbContext dbContext
            ) : base(dbContext)
        {
            _dbContext = dbContext;
            SocialPostReactions = _dbContext.SocialPostReactions.AsNoTracking();
        }
    }
}
