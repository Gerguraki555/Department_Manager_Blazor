using BusinessLogic.Mappers.Interfaces;
using DTO.SocialPost;
using Entities.SocialPostsModule;

namespace BusinessLogic.Mappers
{
    public class SocialPostReactionMapper : ISocialPostReactionMapper
    {
        public SocialPostReactionDto MapToDto(SocialPostReaction reaction)
        {
            return new SocialPostReactionDto
            {
                Id = reaction.Id,
                DepartmentUserId = reaction.DepartmentUserId,
                ReactionType = reaction.ReactionType
            };
        }
    }
}
