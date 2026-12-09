using Data.DbContext;
using Entities.PostsModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Repositories.Extensions;
using Repositories.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Repositories.Repositories
{
    public class SocialPostEditRepository : GenericRepository<SocialPost>, ISocialPostEditRepository
    {
        public IdentityUserDbContext _dbContext;
        public SocialPostEditRepository(
            IdentityUserDbContext dbContext
            ) : base(dbContext)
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

        public async Task<SocialPost?> GetAsync(Expression<Func<SocialPost, bool>>? filters, Func<IQueryable<SocialPost>, IQueryable<SocialPost>>? includes)
        {
            IQueryable<SocialPost> query = _dbContext.SocialPosts;

            if (includes != null)
                query = includes(query);

            if (filters != null)
                query = query.ApplyFilters(new[] { filters });

            return await query.FirstOrDefaultAsync();
        }
    }
}
