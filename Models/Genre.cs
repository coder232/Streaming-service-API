namespace KochetovStreaming.Models
{
    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Track> Tracks { get; set; } = new();
        public List<Album> Albums { get; set; } = new();
    }
}
