using Entities.PostsModule;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Repositories.Repositories.Interfaces
{
    public interface ISocialPostReadonlyRepository
    {
        public List<SocialPost> All(Expression<Func<SocialPost, bool>>? filters, Func<IQueryable<SocialPost>, IQueryable<SocialPost>>? includes);
    }
}
