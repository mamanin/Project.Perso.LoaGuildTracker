using System.Reflection;
using WildGrowth.Application.Mappers;

namespace WildGrowth.Providers;

/// <summary>
///     Provider for mappers.
/// </summary>
/// <remarks>The mappers must have the attribute <see cref="ProjectableAttribute" /> to be registered.</remarks>
public interface IMapperProvider
{
    /// <summary>
    ///     Retrieve the method that can be used to map from <paramref name="tIn" /> to <typeparamref name="TOut" />.
    /// </summary>
    /// <param name="tIn"></param>
    /// <typeparam name="TOut"></typeparam>
    /// <returns></returns>
    MethodInfo RetrieveMapperMethod<TOut>(Type tIn);
}
