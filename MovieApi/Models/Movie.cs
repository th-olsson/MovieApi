namespace MovieApi.Models
{
    public class Movie
    {
        // Id, Title, Year, Genre, Duration
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        // (Ni får gärna normalisera tabellen Movie genom att bryta ut genre till egen tabell redan nu
        // eller annars kommer det som extra senare men se det som extra just nu)
        public string Genre { get; set; } = string.Empty;
        public int Duration { get; set; }

        // Relationer:
        //  o 1:1 med MovieDetails
        //  o 1:M med Review
        //  o N:M med Actor via MovieActor
    }
}
