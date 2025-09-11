using Domain;
using DTOs.Request.User;
using DTOs.Response.User;

namespace Services.Mapping;

public class UserProfile : AutoMapper.Profile
{
    public UserProfile()
    {
        CreateMap<User, UserSummaryDTO>();
        CreateMap<User, UserDetailDTO>()
            .ForCtorParam(nameof(UserDetailDTO.Roles),
                opt => opt.MapFrom(src => src.UserRoles.Select(ur => ur.Role)));
        CreateMap<UserCreationDTO, User>();
    }
}
