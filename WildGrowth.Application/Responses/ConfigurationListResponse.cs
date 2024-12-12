namespace WildGrowth.Application.Responses;

public class ConfigurationListResponse<T>
{
    public IReadOnlyCollection<T> Items { get; init; }
    public int Total => Items.Count;

    public ConfigurationListResponse(IReadOnlyCollection<T> items)
    {
        Items = items;
    }
}
