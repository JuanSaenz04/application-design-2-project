using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Domain;

public abstract class User
{
    private string _email = "";

    public required string FirstName { get; set; } = "";
    public required string LastName { get; set; } = "";
    public required string Email
    {
        get => _email;
        set
        {
            if (!Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || value.EndsWith("."))
            {
                throw new ArgumentException("The provided email address is not valid.");
            }
            
            try
            {
                var _ = new MailAddress(value);
                _email = value;
            }
            catch
            {
                throw new ArgumentException("The provided email address is not valid.");
            }
        }
    }
}