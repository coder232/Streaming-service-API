using System.ComponentModel.DataAnnotations;
namespace KochetovStreaming.Models;

public record RegisterDto(
    [Required] string Username,
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password,
    int SubscriptionId);

public record LoginDto([Required] string Username, [Required] string Password);

public record TrackInputDto(
    [Required, StringLength(100)] string Name,
    [Range(1, 86399)] int DurationSeconds,
    DateOnly? ReleaseDate,
    int GenreId,
    int AlbumId,
    List<int>? MusicianIds);
public record TrackDto(int Id, string Name, string Duration, 
    int DurationSeconds, DateOnly? ReleaseDate, int GenreId, int AlbumId)
{
    public static TrackDto From(Track t) =>
        new(t.Id, t.Name, t.DurationText(), (int)t.Duration.TotalSeconds, t.ReleaseDate, t.GenreId, t.AlbumId);
}
public record PlaylistinputDto([Required] string Name, string? Username);
public record PlaylistDto(int Id, string Name, string Owner, 
    int TracksNumber, string TotalDuration );
public record PlaylistDetailsDto(int Id, string Name, string Owner, 
    string TotalDuration, List<TrackDto> Tracks);