namespace WildGrowth.Domain.Entities.Tables.Abstractions;

/// <summary>
///     Delegate for transforming a <see cref="DateTimeOffset"/> into a formatted string.
/// </summary>
public delegate string DateFormatTransformer(DateTimeOffset date);
