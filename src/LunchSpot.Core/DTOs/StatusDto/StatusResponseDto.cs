namespace LunchSpot.Core.DTOs.StatusDto;

public record StatusResponseDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
