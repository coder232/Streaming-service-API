namespace KochetovStreaming.Dtos;

public class GenreLookupDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public class AlbumLookupDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateOnly? ReleaseDate { get; init; }
}

public class MusicianLookupDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public long MonthlyListeners { get; init; }
}

public class SubscriptionLookupDto
{
    public int Id { get; init; }
    public string Benefits { get; init; } = string.Empty;
    public decimal Cost { get; init; }
    public int DurationMonths { get; init; }
    public bool HasAds { get; init; }
}
