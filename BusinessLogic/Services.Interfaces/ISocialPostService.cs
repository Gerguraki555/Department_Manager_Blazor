using DTO.SocialPost;

namespace BusinessLogic.Services.Interfaces
{
    public interface ISocialPostService
    {
        Task AddSocialPost(AddSocialPostDto dto);
        Task<List<SocialPostDto>> GetAllSocialPosts();
        Task ArchivePost(Guid postId);
    }
}
