using System.Text.RegularExpressions;
using Domain.Helpers;

namespace Domain;

public abstract class User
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

    protected User()
    {
    }

    protected User(string password)
        : this()
    {
        SetPassword(password);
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

    public virtual bool HasAdminPermissions => false;
    public virtual bool HasOperatorPermissions => false;
}
