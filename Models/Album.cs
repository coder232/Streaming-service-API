namespace KochetovStreaming.Models
{
    public class Album
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly? ReleaseDate { get; set; }

        public List<Track> Tracks { get; set; } = new();
        public List<Genre> Genres { get; set; } = new();

        public TimeSpan TotalDuration() => TimeSpan.FromTicks(Tracks.Sum(t => t.Duration.Ticks));
    }
}
