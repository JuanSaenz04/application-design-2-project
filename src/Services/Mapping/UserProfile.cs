namespace Services.Mapping;

public class UserProfile : AutoMapper.Profile
{
    public UserProfile()
    {
        CreateMap<Domain.User, DTOs.Response.User.UserSummaryDTO>();
    }
}
