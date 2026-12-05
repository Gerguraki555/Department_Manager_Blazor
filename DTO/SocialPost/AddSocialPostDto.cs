namespace DTO.SocialPost
{
    public record AddSocialPostDto
    {
        public string AuthorId { get; init; }
        public string Text { get; init; }
    }
}
