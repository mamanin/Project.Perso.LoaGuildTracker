using FluentValidation;
using WildGrowth.Repositories.Configurations;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     The request to update a character tracker.
/// </summary>
public class UpdateUserRaidPreferencesRequest
{
    public required string RaidType { get; init; }
    public bool IsHidden { get; init; }
}

/// <summary>
///     Validator for <see cref="UpdateUserRaidPreferencesRequest"/>.
/// </summary>
public class UpdateUserRaidPreferencesRequestValidator : AbstractValidator<UpdateUserRaidPreferencesRequest>
{
    public UpdateUserRaidPreferencesRequestValidator(IRaidRepository raidRepository)
    {
        RuleFor(x => x.RaidType)
            .NotEmpty()
            .MustAsync(raidRepository.ExistsAsync);
    }
}
