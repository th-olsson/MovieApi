namespace MovieApi.Models
{
    public class MovieDetails
    {
        // Id, Synopsis, Language, Budget
        public int Id { get; set; }
        public string Synopsis { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public int Budget { get; set; }
    }
}
