using DTOs.Request.Auth;
using DTOs.Request.User;
using DTOs.Response.User;

namespace Services.Interfaces;

public interface IUserService
{
    public IEnumerable<UserSummaryDTO> GetUserSummariesList();
    public UserDetailDTO GetUserById(Guid userId);
    public Guid AddUserWithRoles(UserCreationDTO dto);
    public void AssignRoleToUser(Guid userId, string roleName);
    public Guid SignupVisitor(VisitorSignupDTO dto);
    public UserDetailDTO GetUserByEmailIfPasswordIsCorrect(LoginRequestDTO dto);
    public void UpdateUser(Guid userId, Guid requesterId, UserModificationDTO dto);
}
