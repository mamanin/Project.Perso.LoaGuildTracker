using FluentValidation;

namespace WildGrowth.Application.Models.Requests.Abstractions;

/// <summary>
///     Represents a request that requires a guild identifier.
/// </summary>
public abstract class GuildIdRequest
{
    public required Guid GuildId { get; init; }
}

/// <summary>
///     Validator for the <see cref="GuildIdRequest" />.
/// </summary>
public class GuildIdRequestValidator : AbstractValidator<GuildIdRequest>
{
    public GuildIdRequestValidator()
    {
        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEqual(Guid.Empty);
    }
}
