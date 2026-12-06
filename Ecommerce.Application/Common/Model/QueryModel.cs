namespace Ecommerce.Application.Common.Model;

public record QueryModel
{
    public string? SearchTerm { get; set; }
    public string? SortColumn { get; set; }
    public string? SortOrder { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
