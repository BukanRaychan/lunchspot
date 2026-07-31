namespace LunchSpot.Core.DTOs.Common;

public class PagedResponseDto<T>
{
    public IReadOnlyList<T> Data { get; private init; } = [];
    public int PageNumber { get; private init; }
    public int PageSize { get; private init; }
    public int TotalPages { get; init; }
    public int TotalRecords { get; private init; }

    public static PagedResponseDto<T> Create(IReadOnlyList<T> data, int pageNumber, int pageSize, int totalRecords)
    {
        return new PagedResponseDto<T>
        {
            Data = data,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
        };
    }
}
