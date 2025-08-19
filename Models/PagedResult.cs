public class PagedResult<T>
{
    public int TotalCount { get; set; }
    public bool HasNext { get; set; }
    public List<T> Items { get; set; } = new();
}