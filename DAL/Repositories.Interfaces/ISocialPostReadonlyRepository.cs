using Entities.PostsModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Repositories.Interfaces
{
    public interface ISocialPostReadonlyRepository
    {
        List<SocialPost> All(Func<IQueryable<SocialPost>, IQueryable<SocialPost>>? includes);
    }
}
