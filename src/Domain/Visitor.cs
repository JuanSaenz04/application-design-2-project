using System.Diagnostics.CodeAnalysis;
using Domain.Enums;

namespace Domain;

public class Visitor : User
{
    public MembershipLevel MembershipLevel { get; set; } = MembershipLevel.Standard;
    public DateTime BirthDate { get; set; }

    protected Visitor()
    {
    }

    [SetsRequiredMembers]
    public Visitor(string firstName, string lastName, string email, string initialPassword, DateTime birthDate)
        : base(initialPassword)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        MembershipLevel = MembershipLevel.Standard;
        BirthDate = birthDate;
    }
}
