using BusinessLogic.Mappers.Interfaces;
using DTO.SocialPost;
using Entities.PostsModule;

namespace BusinessLogic.Mappers
{
    public class SocialPostMapper : ISocialPostMapper
    {
        private readonly ISocialPostReactionMapper _socialPostReactionMapper;

        public SocialPostMapper(
            ISocialPostReactionMapper socialPostReactionMapper
            )
        {
            _socialPostReactionMapper = socialPostReactionMapper;
        }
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
                Id = post.Id,
                AuthorId = post.AuthorId,
                AuthorName = post.Author?.UserName,
                Text = post.Text,
                CreatedAt = post.CreatedAt,
                Reactions = post.Reactions.Select(_socialPostReactionMapper.MapToDto).ToList()
            };
        }
    }
}
