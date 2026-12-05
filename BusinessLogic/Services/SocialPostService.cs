using BusinessLogic.Mappers.Interfaces;
using BusinessLogic.Services.Interfaces;
using Data.Context.Interfaces;
using DTO.SocialPost;
using Repositories.Repositories.Interfaces;

namespace BusinessLogic.Services
{
    public class SocialPostService : ISocialPostService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISocialPostEditRepository _socialPostEditRepository;
        private readonly ISocialPostReadonlyRepository _socialPostReadonlyRepository;
        private readonly ISocialPostMapper _socialPostMapper;
        public SocialPostService(
            IUnitOfWork unitOfWork,
            ISocialPostEditRepository socialPostEditRepository,
            ISocialPostReadonlyRepository socialPostReadonlyRepository,
            ISocialPostMapper socialPostMapper
            )
        {
            _unitOfWork = unitOfWork;
            _socialPostEditRepository = socialPostEditRepository;
            _socialPostReadonlyRepository = socialPostReadonlyRepository;
            _socialPostMapper = socialPostMapper;
        }

        public async Task AddSocialPost(AddSocialPostDto dto)
        {
            _socialPostEditRepository.AddPost(_socialPostMapper.MapToNewPost(dto));

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<SocialPostDto>> GetAllSocialPosts()
        {
            var posts = _socialPostReadonlyRepository.All();
            return posts.Select(post => _socialPostMapper.MapToDto(post)).ToList();
        }
    }
}
