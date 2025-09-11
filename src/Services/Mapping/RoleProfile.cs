using Domain;
using DTOs.Response.Role;

namespace Services.Mapping;

public class RoleProfile : AutoMapper.Profile
{
    public RoleProfile()
    {
        CreateMap<Role, RoleDTO>();
    }
}
