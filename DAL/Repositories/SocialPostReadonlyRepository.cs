using Data.DbContext;
using Entities.PostsModule;
using Microsoft.EntityFrameworkCore;
using Repositories.Extensions;
using Repositories.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Repositories.Repositories
{
    public class SocialPostReadonlyRepository : GenericRepository<SocialPost>, ISocialPostReadonlyRepository
    {
        public IdentityUserDbContext _dbContext;
        private IQueryable<SocialPost> SocialPosts;
        public SocialPostReadonlyRepository(
            IdentityUserDbContext dbContext
            ) : base(dbContext)
        {
            _dbContext = dbContext;
            SocialPosts = _dbContext.SocialPosts.AsNoTracking();
        }

        public List<SocialPost> All(Expression<Func<SocialPost, bool>>? filters, Func<IQueryable<SocialPost>, IQueryable<SocialPost>>? includes)
        {
            IQueryable<SocialPost> query = _dbContext.SocialPosts;

            if (includes != null)
                query = includes(query);

            if (filters != null)
                query = query.ApplyFilters(new[] { filters });

            return query.ToList();
        }
    }
}
