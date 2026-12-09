using System;
using System.Collections.Generic;
using System.Text;

namespace DTO.SocialPost
{
    public record SocialPostDto
    {
        public Guid Id { get; init; }
        public string AuthorId { get; init; } = null!;
        public string AuthorName { get; init; } = null!;
        public string Text { get; init; } = null!;
        public DateTimeOffset CreatedAt { get; init; }
        public List<SocialPostReactionDto> Reactions { get; init; } = [];
    }
}
