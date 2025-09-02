using System.Diagnostics.CodeAnalysis;
using Domain.Enums;

namespace Domain;

public class Visitor : User
{
    public MembershipLevel MembershipLevel { get; set; } = MembershipLevel.Standard; 
    
    [SetsRequiredMembers]
    public Visitor(string firstName, string lastName, string email)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        MembershipLevel = MembershipLevel.Standard;
    }

}