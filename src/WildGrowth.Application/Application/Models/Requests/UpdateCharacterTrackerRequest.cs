using FluentValidation;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Repositories.Configurations;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     The request to update a character tracker.
/// </summary>
public class UpdateCharacterTrackerRequest
{
    public required string RaidType { get; init; }
    public int Progress { get; init; }
    public string? Mode { get; init; }
    public int? Gate { get; init; }
}

/// <summary>
///     Validator for the <see cref="UpdateCharacterTrackerRequest"/>.
/// </summary>
public class UpdateCharacterTrackerRequestValidator : AbstractValidator<UpdateCharacterTrackerRequest>
{
    public UpdateCharacterTrackerRequestValidator(IRaidRepository raidRepository)
    {
        RuleFor(x => x.RaidType)
            .NotNull()
            .NotEmpty()
            .MustAsync(raidRepository.ExistsAsync);

        RuleFor(x => x.Progress)
            .NotNull()
            .Must(value => Enum.IsDefined(typeof(RaidProgress), value));
    }
}
