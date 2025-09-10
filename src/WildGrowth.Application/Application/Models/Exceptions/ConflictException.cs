namespace WildGrowth.Application.Models.Exceptions;

/// <summary>
///     Exists custom exception.
/// </summary>
public class ConflictException : Exception
{
    /// <summary>
    ///     Empty constructor.
    /// </summary>
    public ConflictException() { }

    /// <summary>
    ///     Constructor with default message.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="key"></param>
    public ConflictException(string name, object key)
        : base($"Entity \"{name}\" ({key}) already exists.") { }
}
