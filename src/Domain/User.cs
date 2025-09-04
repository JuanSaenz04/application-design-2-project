using System.Net.Mail;
using System.Text.RegularExpressions;
using Domain.Helpers;

namespace Domain;

public abstract class User
{
    private string _email = string.Empty;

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

            try
            {
                var address = new MailAddress(value);
                _email = value;
            }
            catch
            {
                throw new ArgumentException("The provided email address is not valid.");
            }
        }
    }

    public byte[] HashedPassword { get; private set; } = [];
    public byte[] Salt { get; private set; } = [];

    protected User()
    {
    }

    protected User(string password)
    {
        SetPassword(password);
    }

    public bool CheckPassword(string password)
    {
        var hashedPasswordToCompare = Crypto.HashPassword(password, Salt);
        return HashedPassword.SequenceEqual(hashedPasswordToCompare);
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
        Salt = Crypto.GenerateSalt();
        HashedPassword = Crypto.HashPassword(newPassword, Salt);
    }

    public virtual bool HasAdminPermissions => false;
    public virtual bool HasOperatorPermissions => false;
}
