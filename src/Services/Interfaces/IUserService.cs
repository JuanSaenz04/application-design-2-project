using DTOs.Response.User;

namespace Services.Interfaces;

public interface IUserService
{
    void SignupVisitor(string firstName, string lastName, string email, string password, DateTime birthDate);
    public IEnumerable<UserSummaryDTO> GetUserSummariesList();
}
