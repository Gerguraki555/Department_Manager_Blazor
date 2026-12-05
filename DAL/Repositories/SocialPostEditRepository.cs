using Data.DbContext;
using Entities.PostsModule;
using Repositories.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Repositories
{
    public class SocialPostEditRepository : ISocialPostEditRepository
    {
        public IdentityUserDbContext _dbContext;
        public SocialPostEditRepository(
            IdentityUserDbContext dbContext
            )
        {
            _dbContext = dbContext;
        }

        public void AddPost(SocialPost socialPost)
        {
            _dbContext.Add(socialPost);
        }

        public async Task<SocialPost?> GetAsync(Guid socialPostId)
        {
            return _dbContext.SocialPosts.FirstOrDefault(x => x.Id == socialPostId);
        }
    }
}
