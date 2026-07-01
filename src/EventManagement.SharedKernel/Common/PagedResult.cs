namespace EventManagement.SharedKernel.Common;

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = [];

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalRecords { get; set; }

    public int TotalPages => (TotalRecords + PageSize - 1) / PageSize;

    public static PagedResult<T> Create(IEnumerable<T> items, int page, int pageSize, int totalRecords)
    {
        return new PagedResult<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords
        };
    }
}
