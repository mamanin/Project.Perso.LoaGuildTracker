namespace WildGrowth.Application.Models.Responses;

/// <summary>
///     Response for a list of configurations.
/// </summary>
/// <typeparam name="T"></typeparam>
public class ConfigurationListResponse<T>
{
    /// <summary>
    ///     Constructor for the <see cref="ConfigurationListResponse{T}" /> class.
    /// </summary>
    /// <param name="items"></param>
    public ConfigurationListResponse(IReadOnlyCollection<T> items)
    {
        Items = items;
    }

    /// <summary>
    ///     List of items.
    /// </summary>
    public IReadOnlyCollection<T> Items { get; init; }

    /// <summary>
    ///     Total number of items in the list.
    /// </summary>
    public int Total
    {
        get => Items.Count;
    }
}
