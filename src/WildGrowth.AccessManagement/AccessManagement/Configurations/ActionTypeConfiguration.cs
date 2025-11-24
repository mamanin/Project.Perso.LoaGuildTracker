using System.Collections.Frozen;
using WildGrowth.AccessManagement.Models;

namespace WildGrowth.AccessManagement.Configurations;

/// <summary>
///     Configuration for action types.
/// </summary>
public static class ActionTypeConfiguration
{
    /// <summary>
    ///     Definition of action types.
    /// </summary>
    private static readonly IReadOnlyDictionary<ActionType, IReadOnlyCollection<string>> ActionTypeDefinition =
        new Dictionary<ActionType, IReadOnlyCollection<string>>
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
    ///     Check if action type contains method.
    /// </summary>
    /// <param name="actionType"></param>
    /// <param name="method"></param>
    /// <returns></returns>
    public static bool ActionContainsMethod(ActionType actionType, string method)
        => ActionTypeDefinition[actionType].Contains(method.ToUpper());

    /// <summary>
    ///     Get action type by method.
    /// </summary>
    /// <param name="method"></param>
    /// <returns></returns>
    public static ActionType? GetKeyByMethod(string method)
        => ActionTypeDefinition
            .Select(x => (x.Key, x.Value))
            .FirstOrDefault(x => x.Value.Contains(method.ToUpper()))
            .Key;
}
