namespace WildGrowth.Application.Application.Models.Exceptions;

/// <summary>
///     Not found custom exception.
/// </summary>
public class NotFoundException : Exception
{
    /// <summary>
    ///     Empty constructor.
    /// </summary>
    public NotFoundException() { }

    /// <summary>
    ///     Constructor with default message.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="key"></param>
    public NotFoundException(string name, object key)
        : base($"Entity \"{name}\" ({key}) was not found.") { }

    /// <summary>
    ///     Constructor with given message.
    /// </summary>
    /// <param name="message"></param>
    public NotFoundException(string? message)
        : base(message) { }

    /// <summary>
    ///     Constructor with given exception.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="innerException"></param>
    public NotFoundException(string? message, Exception? innerException)
        : base(message, innerException) { }
}
