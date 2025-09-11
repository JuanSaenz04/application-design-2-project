using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.User;
using DTOs.Response.User;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class UserService(IRepository<User> userRepository, IMapper mapper) : IUserService
{
    public IEnumerable<UserSummaryDTO> GetUserSummariesList()
    {
        return mapper.Map<IEnumerable<UserSummaryDTO>>(userRepository.GetAll());
    }

    public Guid AddAdministrator(UserCreationDTO dto)
    {
        if(userRepository.GetAll().Any(u => u.Email == dto.Email))
        {
            throw new DuplicateEmailException(dto.Email);
        }

        var admin = mapper.Map<User>(dto);
        userRepository.Add(admin);
        userRepository.Save();

        return admin.UserId;
    }

    public UserDetailDTO GetUserById(Guid userId)
    {
        var user = userRepository.GetById(userId) ?? throw new NotFoundException<User>(userId);
        return mapper.Map<UserDetailDTO>(user);
    }
}
