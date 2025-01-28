using FluentValidation;
using WildGrowth.Domain.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Application.Application.Models.Requests;

/// <summary>
///     Represents the request to update a character tracker.
/// </summary>
public class UpdateCharacterTrackerRequest
{
    public required string RaidType { get; init; }
    public int Progress { get; init; }
    public string? Mode { get; init; }
    public int? Gate { get; init; }
}


/// <summary>
///     Represents the validator for the <see cref="UpdateCharacterTrackerRequest"/>.
/// </summary>
public class UpdateCharacterTrackerRequestValidator : AbstractValidator<UpdateCharacterTrackerRequest>
{
    public UpdateCharacterTrackerRequestValidator()
    {
        // TODO: check if raid exists
        RuleFor(x => x.RaidType)
            .NotNull()
            .NotEmpty();
            // .MustAsync(async (raidType, cancellation) => await Task.FromResult(true));
        
        RuleFor(x => x.Progress)
            .NotNull()
            .Must(value => Enum.IsDefined(typeof(RaidProgress), value));
    }
}
