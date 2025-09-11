using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Domain.Enums;
using Domain.Helpers;

namespace Domain;

public class User
{
    private string _email = string.Empty;
    private byte[] _salt = [];
    private byte[] _hashedPassword = [];

    public Guid UserId { get; set; } = Guid.Empty;
    public required string FirstName { get; set; } = string.Empty;
    public required string LastName { get; set; } = string.Empty;
    public required string Email
    {
        get => _email;
        set
        {
            if(!Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || value.EndsWith("."))
            {
                throw new ArgumentException("The provided email address is not valid.");
            }

            _email = value;
        }
    }

    public DateTimeOffset? BirthDate { get; set; }
    public MembershipLevel? MembershipLevel { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = [];

    protected User()
    {
    }

    protected User(string password)
        : this()
    {
        SetPassword(password);
    }

    [SetsRequiredMembers]
    public User(string firstName, string lastName, string email, string password)
        : this(password)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }

    [SetsRequiredMembers]
    public User(string firstName, string lastName, string email, string password, DateTimeOffset birthDate)
        : this(firstName, lastName, email, password)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        BirthDate = birthDate;
    }

    public bool CheckPassword(string password)
    {
        var hashedPasswordToCompare = Crypto.HashPassword(password, _salt);
        return _hashedPassword.SequenceEqual(hashedPasswordToCompare);
    }

    public void ChangePassword(string oldPassword, string newPassword)
    {
        if(!CheckPassword(oldPassword))
        {
            throw new ArgumentException("The provided old password is not correct.");
        }

        SetPassword(newPassword);
    }

    private void SetPassword(string newPassword)
    {
        _salt = Crypto.GenerateSalt();
        _hashedPassword = Crypto.HashPassword(newPassword, _salt);
    }

    public bool HasRoleWithName(string roleName)
    {
        return UserRoles.Any(ur => ur.Role.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase));
    }

    public void AddRole(Role role)
    {
        if(!HasRoleWithName(role.Name))
        {
            UserRoles.Add(new UserRole { User = this, Role = role });
        }
    }
}
