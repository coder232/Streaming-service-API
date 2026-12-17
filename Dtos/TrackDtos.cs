using System.ComponentModel.DataAnnotations;
using KochetovStreaming.Models;

namespace KochetovStreaming.Dtos;

public class TrackInputDto
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;
    [Range(1, 86399)]
    public int DurationSeconds { get; init; }
    public DateOnly? ReleaseDate { get; init; }
    public int GenreId { get; init; }
    public int AlbumId { get; init; }
    public List<int>? MusicianIds { get; init; }
}

public class TrackDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Duration { get; init; } = string.Empty;
    public int DurationSeconds { get; init; }
    public DateOnly? ReleaseDate { get; init; }
    public int GenreId { get; init; }
    public int AlbumId { get; init; }
    public List<string> Artists { get; init; } = new();

    public static explicit operator TrackDto(Track t) => new()
    {
        Id = t.Id,
        Name = t.Name,
        Duration = t.DurationText(),
        DurationSeconds = (int)t.Duration.TotalSeconds,
        ReleaseDate = t.ReleaseDate,
        GenreId = t.GenreId,
        AlbumId = t.AlbumId,
        Artists = t.Musicians.Select(m => m.Name)
            .Concat(t.Bands.Select(b => b.Name))
            .Distinct()
            .ToList()
    };
}