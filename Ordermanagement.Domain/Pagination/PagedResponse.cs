namespace BabyShop.Domain.Pagination;

/// <summary>
/// One page of a list
/// </summary>
/// <param name="Items">Items of the page</param>
/// <param name="Page">Page number, starting at 1</param>
/// <param name="PageSize">Page size</param>
/// <param name="TotalCount">Total number of items in all pages</param>
public record PagedResponse<T>(List<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
