using Entities.PostsModule;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Repositories.Interfaces
{
    public interface ISocialPostReadonlyRepository
    {
        public List<SocialPost> All();
    }
}
