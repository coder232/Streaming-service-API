using KochetovStreaming.Models;
using KochetovStreaming.Services;

namespace KochetovStreaming.Dtos;

public class PlaylistSummaryDto
{
    public int Id { get; init; }
    public string Playlist { get; init; } = string.Empty;
    public string Owner { get; init; } = string.Empty;
    public string OwnerEmail { get; init; } = string.Empty;
    public string Subscription { get; init; } = string.Empty;
    public int TracksCount { get; init; }
    public string TotalDuration { get; init; } = string.Empty;

    public static explicit operator PlaylistSummaryDto(Models.Playlist p) => new()
    {
        Id = p.Id,
        Playlist = p.Name,
        Owner = p.Username,
        OwnerEmail = p.User!.Email,
        Subscription = p.User.Subscription!.Benefits,
        TracksCount = p.Tracks.Count,
        TotalDuration = DurationFormat.Hms(p.TotalDuration())
    };
}

public class TrackDetailsDto
{
    public int Id { get; init; }
    public string Track { get; init; } = string.Empty;
    public string Duration { get; init; } = string.Empty;
    public string Genre { get; init; } = string.Empty;
    public string? Album { get; init; }
    public List<string> Artists { get; init; } = new();

    public static explicit operator TrackDetailsDto(Models.Track t) => new()
    {
        Id = t.Id,
        Track = t.Name,
        Duration = t.DurationText(),
        Genre = t.Genre!.Name,
        Album = t.Album!.Name,
        Artists = t.Musicians.Select(m => m.Name).Concat(t.Bands.Select(b => b.Name)).ToList()
    };
}

public class TopMusicianDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public long MonthlyListeners { get; init; }
    public bool IsPopular { get; init; }
    public int TracksCount { get; init; }
    public List<string> Bands { get; init; } = new();

    public static explicit operator TopMusicianDto(Musician m) => new()
    {
        Id = m.Id,
        Name = m.Name,
        MonthlyListeners = m.MonthlyListeners,
        IsPopular = m.IsPopular(),
        TracksCount = m.Tracks.Count,
        Bands = m.Bands.Select(b => b.Name).ToList()
    };
}

public class UserSubscriptionDto
{
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public string Subscription { get; init; } = string.Empty;
    public bool HasAds { get; init; }
    public decimal MonthlyCost { get; init; }
    public int PlaylistsCount { get; init; }
    public bool CanCreatePlaylist { get; init; }

    public static explicit operator UserSubscriptionDto(User u) => new()
    {
        Username = u.Username,
        Email = u.Email,
        Role = u.Role,
        Subscription = u.Subscription!.Benefits,
        HasAds = u.Subscription.HasAds,
        MonthlyCost = u.Subscription.MonthlyCost(),
        PlaylistsCount = u.Playlists.Count,
        CanCreatePlaylist = u.canMakePlaylist()
    };
}

public class GenreStatDto
{
    public string Genre { get; init; } = string.Empty;
    public int TracksCount { get; init; }
    public string TotalDuration { get; init; } = string.Empty;

    public static explicit operator GenreStatDto(Models.Genre g) => new()
    {
        Genre = g.Name,
        TracksCount = g.Tracks.Count,
        TotalDuration = DurationFormat.Hms(TimeSpan.FromTicks(g.Tracks.Sum(t => t.Duration.Ticks)))
    };
}
