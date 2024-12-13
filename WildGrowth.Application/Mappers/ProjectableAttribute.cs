namespace WildGrowth.Application.Mappers;

/// <summary>
///     Attribute allowing to identify mappers that can be used in the ProjectTo method.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class ProjectableAttribute : Attribute;
