using Core.Enums;
using DTO.SocialPost;

namespace BusinessLogic.Services.Interfaces
{
    public interface ISocialPostService
    {
        Task AddSocialPost(AddSocialPostDto dto);
        Task<List<SocialPostDto>> GetAllSocialPosts();
        Task<List<SocialPostDto>> GetMySocialPosts();
        Task ArchivePost(Guid postId);
        Task ReactToPost(Guid postId, SocialPostReactionType reactionType);
    }
}
