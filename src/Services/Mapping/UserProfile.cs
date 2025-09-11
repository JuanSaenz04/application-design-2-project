using Domain;
using DTOs.Request.User;
using DTOs.Response.User;

namespace Services.Mapping;

public class UserProfile : AutoMapper.Profile
{
    public UserProfile()
    {
        CreateMap<User, UserSummaryDTO>();
        CreateMap<User, UserDetailDTO>();
        CreateMap<UserCreationDTO, User>();
    }
}
