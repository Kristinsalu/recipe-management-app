namespace backend.Helper;
public class QueryObject
{
    public string? SortBy { get; set; } = "matches";
    public bool IsAsc {get; set;} = false;
    public int Page {get; set;} = 1;
    public int PageSize {get; set;} = 12;
    public string? Ingredients {get; set;} = null;
    public string? Preferences {get; set;} = null;
    public bool? UsePantry {get; set;} = false;
}
