namespace KochetovStreaming.Models
{
    public class Playlist
    {
        public int Id { get; set; }
        public string Name { get; set; }   = string.Empty;
        public string Username { get; set; } = null!;
        public User? User { get; set; }

        public List<Track> Tracks { get; set; } = new();

        public bool AddTrack(Track track)
        {
            if (Tracks.Contains(track)) return false;
            Tracks.Add(track);
            return true;
        }
        public bool RemoveTrack(int trackId)
        {
            var track = Tracks.FirstOrDefault(t => t.Id == trackId);
            if (track is null){
                return false;
            }
            else
            {
                Tracks.Remove(track);
                return true;
            }

        }
        public TimeSpan TotalDuration() => TimeSpan.FromTicks(Tracks.Sum(t => t.Duration.Ticks));    
    }
}
