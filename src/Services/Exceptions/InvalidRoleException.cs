namespace Services.Exceptions;

public class InvalidRoleException(string roleName, IEnumerable<string> validRoles)
    : Exception($"Invalid role: {roleName}. Valid roles are: {string.Join(", ", validRoles)}")
{
}
