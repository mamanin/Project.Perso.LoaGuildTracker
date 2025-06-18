namespace WildGrowth.Core.TableSet.Models;

/// <summary>
///     Delegate for building filters in a <see cref="FilterCollection"/>.
/// </summary>
public delegate FilterCollection FilterBuilderDelegate(FilterCollection filters, string value);
