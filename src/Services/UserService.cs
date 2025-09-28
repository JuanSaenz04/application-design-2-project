using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using Domain.Enums;
using DTOs.Request.Auth;
using DTOs.Request.User;
using DTOs.Response.User;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class UserService(IRepository<User> userRepository, IRepository<Role> roleRepository, IMapper mapper) : IUserService
{
    private static readonly List<string> ValidRoles = ["Administrator", "Operator", "Visitor"];
    public IEnumerable<UserSummaryDTO> GetUserSummariesList()
    {
        return mapper.Map<IEnumerable<UserSummaryDTO>>(userRepository.GetAll());
    }

    public Guid AddUserWithRoles(UserCreationDTO dto)
    {
        var existingUser = userRepository.GetAll(u => u.Email == dto.Email).FirstOrDefault();
        if (existingUser is not null)
        {
            throw new UniqueConstraintViolatedException<User>(dto.Email);
        }

        User user;
        try
        {
            user = mapper.Map<User>(dto);
        }
        catch (AutoMapperMappingException ex) when (ex.InnerException is ArgumentException argEx)
        {
            throw argEx;
        }

        if (dto.Roles.Contains("Visitor"))
        {
            if (dto.BirthDate is null)
            {
                throw new ArgumentException("BirthDate must be provided for Visitor role.");
            }

            user.MembershipLevel ??= MembershipLevel.Standard;
        }

        foreach (var role in dto.Roles)
        {
            AssignRoleToUser(user, role);
        }

        userRepository.Add(user);
        userRepository.Save();

        return user.UserId;
    }

    public UserDetailDTO GetUserById(Guid userId)
    {
        var user = userRepository.GetById(userId) ?? throw new NotFoundException<User>(userId);
        return mapper.Map<UserDetailDTO>(user);
    }

    public void AssignRoleToUser(Guid userId, string roleName)
    {
        var user = userRepository.GetById(userId) ?? throw new NotFoundException<User>(userId);

        AssignRoleToUser(user, roleName);

        userRepository.Save();
    }

    private void AssignRoleToUser(User user, string roleName)
    {
        if (!ValidRoles.Contains(roleName, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Invalid role name: {roleName}. Valid roles are: {string.Join(", ", ValidRoles)}");
        }

        var role = roleRepository.GetAll(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

        if (role is null)
        {
            role = new Role(roleName);
            roleRepository.Add(role);
        }

        user.AddRole(role);
    }

    public Guid SignupVisitor(VisitorSignupDTO dto)
    {
        var existingUser = userRepository.GetAll(u => u.Email == dto.Email).FirstOrDefault();
        if (existingUser is not null)
        {
            throw new UniqueConstraintViolatedException<User>(dto.Email);
        }

        var visitor = mapper.Map<User>(dto);
        visitor.MembershipLevel = MembershipLevel.Standard;

        AssignRoleToUser(visitor, "Visitor");

        if (!userRepository.GetAll().Any())
        {
            AssignRoleToUser(visitor, "Administrator");
        }

        userRepository.Add(visitor);
        userRepository.Save();

        return visitor.UserId;
    }

    public UserDetailDTO GetUserByEmailIfPasswordIsCorrect(LoginRequestDTO dto)
    {
        var user = userRepository.GetAll(u => u.Email == dto.Email).FirstOrDefault()
            ?? throw new AuthenticationException();

        if (!user.CheckPassword(dto.Password))
        {
            throw new AuthenticationException();
        }

        return mapper.Map<UserDetailDTO>(user);
    }

    public void UpdateUser(Guid userId, Guid requesterId, UserModificationDTO dto)
    {
        if (userId != requesterId)
        {
            throw new AuthorizationException("Users can only update their own information.");
        }

        var user = userRepository.GetById(userId) ?? throw new NotFoundException<User>(userId);

        if (user.Email != dto.Email)
        {
            var emailInUse = userRepository.GetAll(u => u.Email == dto.Email && u.UserId != userId).Any();
            if (emailInUse)
            {
                throw new UniqueConstraintViolatedException<User>(dto.Email);
            }
        }

        mapper.Map(dto, user);

        userRepository.Update(user);
        userRepository.Save();
    }
}
