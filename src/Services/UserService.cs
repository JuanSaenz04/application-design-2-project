using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.User;
using DTOs.Response.User;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class UserService(IUserRepository userRepository, IMapper mapper) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IMapper _mapper = mapper;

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
        return _mapper.Map<IEnumerable<UserSummaryDTO>>(_userRepository.GetAll());
    }

    public IEnumerable<UserSummaryDTO> GetAdministrators()
    {
        var admins = _userRepository.GetAllAdmins();
        return _mapper.Map<IEnumerable<UserSummaryDTO>>(admins);
    }

    public Guid AddAdministrator(UserCreationDTO dto)
    {
        if(_userRepository.GetAll().Any(u => u.Email == dto.Email))
        {
            throw new DuplicateEmailException(dto.Email);
        }

        var admin = _mapper.Map<Administrator>(dto);
        _userRepository.Add(admin);
        _userRepository.Save();

        return admin.UserId;
    }

    public UserDetailDTO GetAdministratorById(Guid adminId)
    {
        var admin = _userRepository.GetAdminById(adminId) ??
            throw new NotFoundException<Administrator>(adminId);

        return _mapper.Map<UserDetailDTO>(admin);
    }
}
