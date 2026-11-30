namespace SENAIFlix.API.DTOs;

public record MovieResponse(
    int Id,
    string Title,
    string Description,
    string PosterUrl,
    int ReleaseYear,
    int DurationMinutes,
    string Genre);

public record PagedResponse<T>(IReadOnlyList<T> Items, int Total);
