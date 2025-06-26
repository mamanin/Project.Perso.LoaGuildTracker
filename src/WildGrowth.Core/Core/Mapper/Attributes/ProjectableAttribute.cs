namespace WildGrowth.Core.Mapper.Attributes;

/// <summary>
///     Attribute allowing to identify mappers that can be used by assembly.
///     <see>
///         <cref>IQueryableExtensions.ProjectTo</cref>
///     </see>
///     <see>
///         <cref>MapperExtensions.MapTo</cref>
///     </see>
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class ProjectableAttribute : Attribute;
