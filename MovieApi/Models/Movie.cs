namespace MovieApi.Models
{
    public class Movie
    {
        // Id, Title, Year, Genre, Duration
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public ICollection<Genre> Genres { get; set; } = new List<Genre>();
        public int Duration { get; set; }

        // Relationer:
        //  o 1:1 med MovieDetails
        //  o 1:M med Review
        //  o N:M med Actor via MovieActor
    }
}
