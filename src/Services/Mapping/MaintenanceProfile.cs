using Domain;
using DTOs.Request.Maintenance;
using DTOs.Response.Maintenance;

namespace Services.Mapping;

public class MaintenanceProfile : AutoMapper.Profile
{
    public MaintenanceProfile()
    {
        CreateMap<Maintenance, MaintenanceDto>();
        CreateMap<MaintenanceCreationDto, Maintenance>();
    }
}
