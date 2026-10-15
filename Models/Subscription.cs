namespace KochetovStreaming.Models
{
    public class Subscription
    {
        public int Id { get; set; }
        public int DurationMonths { get; set; } = 1;
        public bool HasAds { get; set; } = true;
        public string Benefits { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public List<User> Users { get; set; } = new();
        public int MaxPlaylists() => HasAds ? 5 : int.MaxValue;
        public bool isFree() => Cost == 0;
        public decimal MonthlyCost() => DurationMonths > 0 ? Math.Round(Cost/DurationMonths, 2) : Cost;

    }
}
