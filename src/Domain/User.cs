using System.Net.Mail;
using System.Text.RegularExpressions;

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

    public virtual bool HasAdminPermissions => false;
    public virtual bool HasOperatorPermissions => false;
}
