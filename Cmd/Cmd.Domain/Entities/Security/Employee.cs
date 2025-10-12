namespace Cmd.Domain.Entities.Security;

public class Employee:User
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string FullName => $"{FirstName} {LastName}";
}