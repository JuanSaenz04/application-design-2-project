using Domain;

namespace DataAccess.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Visitor? GetVisitorById(Guid id);
    Operator? GetOperatorById(Guid id);
    Administrator? GetAdminById(Guid id);

    IEnumerable<Administrator>? GetAllAdmins();
}
