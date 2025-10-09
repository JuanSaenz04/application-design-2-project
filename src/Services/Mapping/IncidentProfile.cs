using Domain;
using DTOs.Response.Incident;

namespace Services.Mapping;

public class IncidentProfile : AutoMapper.Profile
{
    public IncidentProfile()
    {
        CreateMap<Incident, IncidentDto>();
        CreateMap<IncidentDto, Incident>();
    }
}
