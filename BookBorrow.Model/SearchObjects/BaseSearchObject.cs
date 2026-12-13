using System.ComponentModel.DataAnnotations;

namespace BookBorrow.Model.SearchObjects;

public class BaseSearchObject
{
    public string? FTS { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Broj stranice ne može biti negativan.")]
    public int Page { get; set; } = 0;

    [Range(1, 100, ErrorMessage = "Veličina stranice mora biti između 1 i 100.")]
    public int PageSize { get; set; } = 10;

    public bool IncludeTotalCount { get; set; } = false;
}
