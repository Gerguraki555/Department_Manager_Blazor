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

        public SocialPostDto MapToDto(SocialPost post)
        {
            return new SocialPostDto()
            {
                AuthorName = post.Author?.UserName,
                Text = post.Text,
                CreatedAt = post.CreatedAt
            };
        }
    }
}
