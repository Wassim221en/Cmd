namespace Cmd.Domain.Entities.Security;

public class Employee:User
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string FullName => $"{FirstName} {LastName}";

    public Employee(string firstName, string lastName, string email, string phoneNumber)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        UserName = email;
    }

    // Parameterless constructor for EF Core
    private Employee() { }
}