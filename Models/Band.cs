namespace KochetovStreaming.Models
{
    public class Band
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public long MonthlyListeners { get; set; }

        public List<Musician> Members { get; set; } = new();
        public List<Track> Tracks { get; set; } = new();

        public bool IsPopular(long threshold = 1_000_000) => MonthlyListeners >= threshold;
        public bool AddMember(Musician musician)
        {
            if (Members.Contains(musician)) { return false; }
            else{
                Members.Add(musician); 
                return true;
            }
        }
    }
}
