namespace cartint_api.Models.Classes.Responses.Controller;
public class PaginatedResponse<T>
{
    public IEnumerable<T> items { get; set; } = new List<T>();
    public int total_count { get; set; }
    public int skip { get; set; }
    public int take { get; set; }
    public bool has_more { get; set; }
}
