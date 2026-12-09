using Core.Enums;

namespace DTO.SocialPost
{
    public record SocialPostReactionDto
    {
        public Guid Id { get; init; }
        public string DepartmentUserId { get; init; } = null!;
        public SocialPostReactionType ReactionType { get; init; }
    }
}
