namespace WildGrowth.Application.Responses;

public class ConfigurationListResponse<T>
{
    public IReadOnlyCollection<T> Items { get; set; } = [];
    public int Total => Items.Count;
}