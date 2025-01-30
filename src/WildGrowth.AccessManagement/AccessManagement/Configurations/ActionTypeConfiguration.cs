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
                ActionType.Get, [HttpMethod.Get.Method.ToUpper()]
            },
            {
                ActionType.List, [HttpMethod.Get.Method.ToUpper()]
            },
            {
                ActionType.Create, [HttpMethod.Post.Method.ToUpper()]
            },
            {
                ActionType.Update, [HttpMethod.Put.Method.ToUpper(), HttpMethod.Patch.Method.ToUpper()]
            },
            {
                ActionType.Delete, [HttpMethod.Delete.Method.ToUpper()]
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
            .FirstOrDefault(x => x.Value.Contains(method.ToUpper())).Key;
}
