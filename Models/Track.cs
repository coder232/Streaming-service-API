namespace KochetovStreaming.Models
{
    public class Track
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public TimeSpan Duration { get; set; }
        public DateOnly? ReleaseDate { get; set; }

        public int GenreId { get; set; }
        public Genre? Genre { get; set; }

        public int AlbumId { get; set; }
        public Album Album { get; set; }

        public List<Musician> Musicians { get; set; } = new();
        public List<Band> Bands { get; set; } = new();
        public List<Playlist> Playlists { get; set; } = new();

        public string DurationText() => $"{(int)Duration.TotalMinutes}: {(int)Duration.Seconds:D2}";

    }
}
