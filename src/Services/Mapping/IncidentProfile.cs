using Domain;
using DTOs.Request.User;
using DTOs.Response.Incident;
using DTOs.Response.User;

namespace Services.Mapping;

public class IncidentProfile : AutoMapper.Profile
{
    public IncidentProfile()
    {
        CreateMap<Incident, IncidentDto>();
    }
}
