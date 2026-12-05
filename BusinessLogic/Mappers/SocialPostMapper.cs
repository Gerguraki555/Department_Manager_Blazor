using BusinessLogic.Mappers.Interfaces;
using DTO.SocialPost;
using Entities.PostsModule;

namespace BusinessLogic.Mappers
{
    public class SocialPostMapper : ISocialPostMapper
    {
        public SocialPost MapToNewPost(AddSocialPostDto dto)
        {
            return new SocialPost()
            {
                AuthorId = dto.AuthorId,
                Text = dto.Text,
                CreatedAt = DateTime.Now
            };
        }
    }
}
