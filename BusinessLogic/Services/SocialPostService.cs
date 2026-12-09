using BusinessLogic.Mappers.Interfaces;
using BusinessLogic.Services.Interfaces;
using Core.Enums;
using Core.Exceptions;
using Data.Context.Interfaces;
using DTO.SocialPost;
using Entities.SocialPostsModule;
using Microsoft.EntityFrameworkCore;
using Repositories.Repositories.Interfaces;

namespace BusinessLogic.Services
{
    public class SocialPostService : ISocialPostService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISocialPostEditRepository _socialPostEditRepository;
        private readonly ISocialPostReadonlyRepository _socialPostReadonlyRepository;
        private readonly ISocialPostReactionEditRepository _socialPostReactionEditRepository;
        private readonly ISocialPostReactionReadonlyRepository _socialPostReactionReadonlyRepository;
        private readonly ISocialPostMapper _socialPostMapper;

        private readonly IAuthenticationService _authenticationService;
        public SocialPostService(
            IUnitOfWork unitOfWork,
            ISocialPostEditRepository socialPostEditRepository,
            ISocialPostReadonlyRepository socialPostReadonlyRepository,
            ISocialPostReactionEditRepository socialPostReactionEditRepository,
            ISocialPostReactionReadonlyRepository socialPostReactionReadonlyRepository,
            ISocialPostMapper socialPostMapper,
            IAuthenticationService authenticationService
            )
        {
            _unitOfWork = unitOfWork;
            _socialPostEditRepository = socialPostEditRepository;
            _socialPostReadonlyRepository = socialPostReadonlyRepository;
            _socialPostReactionEditRepository = socialPostReactionEditRepository;
            _socialPostReactionReadonlyRepository = socialPostReactionReadonlyRepository;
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
            var posts = _socialPostReadonlyRepository.All(
                filters: null,
                includes: query => query.Include(x => x.Reactions)
                );
            return posts.Where(x => !x.Archived).Select(post => _socialPostMapper.MapToDto(post)).ToList();
        }

        public async Task<List<SocialPostDto>> GetMySocialPosts()
        {
            var currentUserId = await _authenticationService.GetCurrentUserId();

            var posts = _socialPostReadonlyRepository.All(
                filters: x => x.AuthorId == currentUserId,
                includes: query => query.Include(x => x.Reactions)
                );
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

        public async Task ReactToPost(Guid postId, SocialPostReactionType reactionType)
        {
            var userId = await _authenticationService.GetCurrentUserId();

            var post = await _socialPostEditRepository
                .GetAsync(
                    filters: x => x.Id == postId, 
                    includes: query => query.Include(x => x.Reactions)
                    );

            if (post == null)
            {
                DepartmentManagerException.NoData();
            }

            if(post.Reactions.Any(x => x.DepartmentUserId == userId))
            {
                DepartmentManagerException.NoPermission();

                var existingReaction = post.Reactions.First(x => x.DepartmentUserId == userId);

                existingReaction.ReactionType = reactionType;

                _socialPostReactionEditRepository.Update(existingReaction);
            }
            else
            {
                var reaction = new SocialPostReaction
                {
                    SocialPostId = postId,
                    DepartmentUserId = userId,
                    ReactionType = reactionType,
                    CreatedAt = DateTimeOffset.UtcNow
                };
                _socialPostReactionEditRepository.Add(reaction);
            }
            
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
