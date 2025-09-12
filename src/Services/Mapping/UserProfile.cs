using Domain;
using Domain.Enums;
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
        CreateMap<UserCreationDTO, User>()
            .ConstructUsing(src => new User(src.FirstName, src.LastName, src.Email, src.Password, src.BirthDate))
            .ForMember(
                dest => dest.UserRoles,
                opt => opt.Ignore())
            .ForMember(
                dest => dest.MembershipLevel,
                opt => opt.MapFrom(src => MapMembershipLevel(src.MembershipType)));
        CreateMap<VisitorSignupDTO, User>()
            .ConstructUsing(src => new User(src.FirstName, src.LastName, src.Email, src.Password, src.DateOfBirth));
    }

    private static MembershipLevel? MapMembershipLevel(string? membershipLevel)
    {
        if(string.IsNullOrWhiteSpace(membershipLevel))
        {
            return null;
        }

        if(Enum.TryParse<MembershipLevel>(membershipLevel, true, out var level))
        {
            return level;
        }

        throw new ArgumentException($"Invalid membership level: {membershipLevel}");
    }
}
