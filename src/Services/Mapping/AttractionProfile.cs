using Domain;
using DTOs.Request.Attraction;
using DTOs.Response.Attraction;

namespace Services.Mapping;

public class AttractionProfile : AutoMapper.Profile
{
    public AttractionProfile()
    {
        CreateMap<Attraction, AttractionSummaryDto>();
        CreateMap<Attraction, AttractionDetailDto>();

        CreateMap<AttractionCreationDto, Attraction>();
    }
}
