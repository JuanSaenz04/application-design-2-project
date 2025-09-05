using DataAccess.Interfaces;
using Domain;
using DTOs.Response.User;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;

    public void SignupVisitor(string firstName, string lastName, string email, string password, DateTime birthDate)
    {
        if(_userRepository.GetAll().Any(u => u.Email == email))
        {
            throw new DuplicateEmailException(email);
        }

        var visitor = new Visitor(firstName, lastName, email, password, birthDate);
        _userRepository.Add(visitor);
        _userRepository.Save();
    }

    public IEnumerable<UserSummaryDTO> GetUserSummariesList()
    {
        return _userRepository.GetAll().Select(u => new UserSummaryDTO
        {
            Id = u.Id,
            Email = u.Email
        });
    }
}