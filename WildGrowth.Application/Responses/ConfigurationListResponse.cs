namespace WildGrowth.Application.Responses;

public class ConfigurationListResponse<T>
{
    public IEnumerable<T> Items { get; set; } = [];
    public int Total => Items.Count();
}