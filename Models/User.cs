namespace KochetovStreaming.Models
{
    public class User
    {
        public string Username { get; set; } = null!;
        public string PswdHash { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = "User";

        public int SubscriptionId { get; set; }
        public Subscription? Subscription { get; set; }
        public List<Playlist> Playlists { get; set; } = new();

        public bool isAdmin() => Role == "Admin";

        public bool canMakePlaylist() =>
            Subscription is not null && Playlists.Count < Subscription.MaxPlaylists();
    }
}
