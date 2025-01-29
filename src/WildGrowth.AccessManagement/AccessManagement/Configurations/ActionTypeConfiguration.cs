using System.Collections.Frozen;
using WildGrowth.AccessManagement.Types;

namespace WildGrowth.AccessManagement.Configurations;

/// <summary>
///     Configuration for action types.
/// </summary>
public static class ActionTypeConfiguration
{
    /// <summary>
    ///     Definition of action types.
    /// </summary>
    public static readonly FrozenDictionary<ActionType, IEnumerable<string>> ActionTypeDefinition =
        new Dictionary<ActionType, IEnumerable<string>>
        {
            {
                ActionType.Get, [HttpMethod.Get.Method]
            },
            {
                ActionType.List, [HttpMethod.Get.Method]
            },
            {
                ActionType.Create, [HttpMethod.Post.Method]
            },
            {
                ActionType.Update, [HttpMethod.Put.Method, HttpMethod.Patch.Method]
            },
            {
                ActionType.Delete, [HttpMethod.Delete.Method]
            }
        }.ToFrozenDictionary();

    /// <summary>
    ///     Get action type by method.
    /// </summary>
    /// <param name="method"></param>
    /// <returns></returns>
    public static ActionType? GetKeyByMethod(string method)
        => ActionTypeDefinition
            .Select(x => (x.Key, x.Value))
            .SingleOrDefault(x => x.Value.Contains(method))
            .Key;
}
