using BusinessLogic.Mappers.Interfaces;
using BusinessLogic.Services.Interfaces;
using Core.Exceptions;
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

        private readonly IAuthenticationService _authenticationService;
        public SocialPostService(
            IUnitOfWork unitOfWork,
            ISocialPostEditRepository socialPostEditRepository,
            ISocialPostReadonlyRepository socialPostReadonlyRepository,
            ISocialPostMapper socialPostMapper,
            IAuthenticationService authenticationService
            )
        {
            _unitOfWork = unitOfWork;
            _socialPostEditRepository = socialPostEditRepository;
            _socialPostReadonlyRepository = socialPostReadonlyRepository;
            _socialPostMapper = socialPostMapper;
            _authenticationService = authenticationService;
        }

        public async Task AddSocialPost(AddSocialPostDto dto)
        {
            _socialPostEditRepository.AddPost(_socialPostMapper.MapToNewPost(dto));

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<SocialPostDto>> GetAllSocialPosts()
        {
            var posts = _socialPostReadonlyRepository.All();
            return posts.Where(x => !x.Archived).Select(post => _socialPostMapper.MapToDto(post)).ToList();
        }

        public async Task ArchivePost(Guid postId)
        {
            var userId = await _authenticationService.GetCurrentUserId();

            var post = await _socialPostEditRepository.GetAsync(postId);
            if (post == null)
            {
                DepartmentManagerException.NoData();
            }

            if (post!.AuthorId != userId)
            {
                DepartmentManagerException.NoPermission();
            }

            post.Archived = true;
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
