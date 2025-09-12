using DTOs.Request.User;
using DTOs.Response.User;

namespace Services.Interfaces;

public interface IUserService
{
    public IEnumerable<UserSummaryDTO> GetUserSummariesList();
    public Guid AddAdministrator(UserCreationDTO dto);
    public UserDetailDTO GetUserById(Guid userId);
    public void AssignRoleToUser(Guid userId, string roleName);
    public Guid SignupVisitor(VisitorSignupDTO dto);
}
