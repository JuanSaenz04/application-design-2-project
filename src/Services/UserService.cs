using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.User;
using DTOs.Response.User;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class UserService(IRepository<User> userRepository, IRepository<Role> roleRepository, IMapper mapper) : IUserService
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
        AssignRoleToUser(admin, "Administrator");
        userRepository.Add(admin);
        userRepository.Save();

        return admin.UserId;
    }

    public UserDetailDTO GetUserById(Guid userId)
    {
        var user = userRepository.GetById(userId) ?? throw new NotFoundException<User>(userId);
        return mapper.Map<UserDetailDTO>(user);
    }

    public void AssignRoleToUser(Guid userId, string roleName)
    {
        var user = userRepository.GetById(userId) ?? throw new NotFoundException<User>(userId);

        var role = roleRepository.GetAll(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

        if(role is null)
        {
            role = new Role(roleName);
            roleRepository.Add(role);
        }

        user.AddRole(role);
        userRepository.Save();
    }

    private void AssignRoleToUser(User user, string roleName)
    {
        var role = roleRepository.GetAll(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

        if(role is null)
        {
            role = new Role(roleName);
            roleRepository.Add(role);
        }

        user.AddRole(role);
    }

    public Guid SignupVisitor(VisitorSignupDTO dto)
    {
        var existingUser = userRepository.GetAll(u => u.Email == dto.Email).FirstOrDefault();
        if(existingUser is not null)
        {
            throw new DuplicateEmailException(dto.Email);
        }

        var visitor = mapper.Map<User>(dto);

        AssignRoleToUser(visitor, "Visitor");
        userRepository.Add(visitor);
        userRepository.Save();

        return visitor.UserId;
    }
}
