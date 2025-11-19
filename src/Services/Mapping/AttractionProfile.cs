using Domain;
using Domain.Enums;
using DTOs.Request.Attraction;
using DTOs.Response.Attraction;

namespace Services.Mapping;

public class AttractionProfile : AutoMapper.Profile
{
    public AttractionProfile()
    {
        CreateMap<Attraction, AttractionSummaryDto>();
        CreateMap<Attraction, AttractionSummaryEventDTO>();
        CreateMap<Attraction, AttractionDetailDto>();
        CreateMap<AttractionCreationDto, Attraction>()
            .ForMember(d => d.Type,
                opt => opt.MapFrom(s => Enum.Parse<AttractionType>(s.Type, true)));
    }
}
