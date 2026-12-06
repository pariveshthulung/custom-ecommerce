namespace Ecommerce.Shared.Helper;

public class PagedList<T>
{
    public PagedList(List<T> query, int page, int pageSize, int totalCount)
    {
        Items = query;
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public List<T> Items { get; set; }
    public bool NextPageExist => Page * PageSize < TotalCount;
    public bool PreviousPageExist => Page > 1;

    public static async Task<PagedList<T>> CreateAsync(
        IQueryable<T> query,
        int page = 1,
        int pageSize = 10
    )
    {
        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedList<T>(items, page, pageSize, totalCount);
    }
}
