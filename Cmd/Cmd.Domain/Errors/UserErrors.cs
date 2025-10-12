using System.Net;
using Doraemon.Exceptions.Http;

namespace Cmd.Domain.Errors;

public static class UserErrors
{
    public static HttpMessage InvalidEmailOrPassword()
        => new HttpMessage("Invalid email or password.", HttpStatusCode.BadRequest);
    
    public static HttpMessage UserNotFound(Guid? userId = null)
        => new HttpMessage(
            userId is null 
                ? "User not found." 
                : $"User with ID '{userId}' was not found.", 
            HttpStatusCode.NotFound);
    
    public static HttpMessage EmailAlreadyInUse(string? email = null)
        => new HttpMessage(
            email is null 
                ? "Email is already in use." 
                : $"Email '{email}' is already in use.", 
            HttpStatusCode.Conflict);
    
    public static HttpMessage WeakPassword()
        => new HttpMessage("Password does not meet security requirements.", HttpStatusCode.BadRequest);
    
    public static HttpMessage UserNotActivated()
        => new HttpMessage("User account is not activated.", HttpStatusCode.Forbidden);
    
    public static HttpMessage InsufficientPermissions()
        => new HttpMessage("You do not have sufficient permissions to perform this action.", HttpStatusCode.Forbidden);
    
    public static HttpMessage UserBlocked()
        => new HttpMessage("This user account is blocked.", HttpStatusCode.Forbidden);
}