namespace MovieApi.Models
{
    public class Review
    {
        // Id, ReviewerName, Comment, Rating (1–5)
        public int Id { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
    }
}
