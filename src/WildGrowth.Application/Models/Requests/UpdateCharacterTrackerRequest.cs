using FluentValidation;
using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     Represents the request to update a character tracker.
/// </summary>
public class UpdateCharacterTrackerRequest
{
    public required string RaidType { get; init; }
    public int Progress { get; init; }
    public int Mode { get; init; }
    public int GateNumber { get; init; }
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
        
        RuleFor(x => x.Progress)
            .NotNull()
            .NotEmpty()
            .Must(value => Enum.IsDefined(typeof(RaidProgress), value));
        
        RuleFor(x => x.Mode)
            .NotNull()
            .NotEmpty()
            .Must(value => Enum.IsDefined(typeof(GateModeType), value));
        
        // TODO: check if raid exists
        RuleFor(x => x.GateNumber)
            .NotNull()
            .NotEmpty();
    }
}
