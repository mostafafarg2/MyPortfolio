namespace MyPortfolio.Models
{
    public class Project
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> Technologies { get; set; } = new();
        public string? ImageUrl { get; set; }
        public string? LiveUrl { get; set; }
        public string? GitHubUrl { get; set; }
    }
}
