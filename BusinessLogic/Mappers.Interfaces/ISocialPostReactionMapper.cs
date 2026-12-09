using DTO.SocialPost;
using Entities.SocialPostsModule;

namespace BusinessLogic.Mappers.Interfaces
{
    public interface ISocialPostReactionMapper
    {
        public SocialPostReactionDto MapToDto(SocialPostReaction reaction);
    }
}
