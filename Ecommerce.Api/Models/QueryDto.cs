namespace Ecommerce.Api.Models;

public record QueryDto
{
    public string? SearchTerm { get; set; }
    public string? SortColumn { get; set; }
    public string? SortOrder { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
