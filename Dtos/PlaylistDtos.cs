using System.ComponentModel.DataAnnotations;
using KochetovStreaming.Models;
using KochetovStreaming.Services;

namespace KochetovStreaming.Dtos;

//public record PlaylistInputDto([Required] string Name, string? Username);

//public record PlaylistDto(int Id, string Name, string Owner, int TracksNumber, string TotalDuration)
//{
//    public static explicit operator PlaylistDto(Playlist p) =>
//        new(p.Id, p.Name, p.Username, p.Tracks.Count, DurationFormat.Hms(p.TotalDuration()));
//}
//public record PlaylistDetailsDto(int Id, string Name, string Owner, string TotalDuration, List<TrackDto> Tracks)
//{
//    public static explicit operator PlaylistDetailsDto(Playlist p) =>
//        new(p.Id, p.Name, p.Username, DurationFormat.Hms(p.TotalDuration()),
//            p.Tracks.Select(t => (TrackDto)t).ToList());
//}

public class PlaylistInputDto
{
    [Required]
    public string Name { get; init; } = string.Empty;
    public string? Username { get; init; } 
}
public class PlaylistDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Owner { get; init; } = string.Empty;
    public int TracksNumber { get; init; } 
    public string TotalDuration { get; init; } = string.Empty;

    public static explicit operator PlaylistDto(Playlist p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Owner = p.Username,
        TracksNumber = p.Tracks.Count,
        TotalDuration = DurationFormat.Hms(p.TotalDuration())
    };
}
public class PlaylistDetailsDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Owner { get; init; } = string.Empty;
    public string TotalDuration { get; init; } = string.Empty;
    public List<TrackDto> Tracks { get; init; } = new();
    public static explicit operator PlaylistDetailsDto(Playlist p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Owner = p.Username,
        TotalDuration = DurationFormat.Hms(p.TotalDuration()),
        Tracks = p.Tracks.Select(t => (TrackDto)t).ToList()
    };
}