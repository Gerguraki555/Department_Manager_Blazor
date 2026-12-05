using DTO.SocialPost;
using Entities.PostsModule;

namespace BusinessLogic.Mappers.Interfaces
{
    public interface ISocialPostMapper
    {
        SocialPost MapToNewPost(AddSocialPostDto dto);
        SocialPostDto MapToDto(SocialPost post);
    }
}
