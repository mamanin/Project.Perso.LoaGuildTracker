using Mapster;
using WildGrowth.Application.Responses;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Application.Mappers.Configurations;

public class RaidMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config
            .NewConfig<Raid, RaidResponse>()
            .Map(dest => dest.Id, src => src.DocumentId)
            .Map(dest => dest.Label, src => src.Label)
            .Map(dest => dest.Type, src => src.Type)
            .Map(dest => dest.ImageUrl, src => src.ImageUrl)
            .Map(dest => dest.Order, src => src.Order)
            .Map(
                dest => dest.Gates, 
                src => src.GatesPersistence
                    .ToDictionary(gp => gp.Key, gp => gp.Value.Select(g => g)));
    }
}