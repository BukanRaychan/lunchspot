namespace LunchSpot.Core.DTOs.Common;

public class PaginationQueryDto
{
    private const int MaxPageSize = 100;
    private readonly int _pageSize = 10;

    public int PageNumber { get; init; } = 1;

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value switch
        {
            < 1 => 10,
            > MaxPageSize => MaxPageSize,
            _ => value
        };
    }
}
