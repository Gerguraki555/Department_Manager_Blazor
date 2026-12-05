namespace DTO.SocialPost
{
    public record AddSocialPostDto
    {
        public string AuthorId { get; set; }
        public string Text { get; set; }
    }
}
