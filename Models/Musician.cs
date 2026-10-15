namespace KochetovStreaming.Models
{
    public class Musician
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public long MonthlyListeners { get; set; }

        public List<Track> Tracks { get; set; } = new();
        public List<Band> Bands { get; set; } = new();

        public bool IsPopular(long threshold = 1_000_000) => MonthlyListeners >= threshold;
    }

}
