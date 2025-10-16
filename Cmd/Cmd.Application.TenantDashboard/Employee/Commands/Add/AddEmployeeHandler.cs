using Cmd.Application.Shared.Interfaces;
using Cmd.Domain.Entities.Security;
using Cmd.Domain.Errors;
using Doraemon.Application.Core.Requests;
using Microsoft.EntityFrameworkCore;

namespace Cmd.Application.TenantDashbaord.Employee.Commands.Add;

public class AddEmployeeHandler : IDoRequestHandler<AddEmployeeCommand.Request, OperationResponse<AddEmployeeCommand.Response>>
{
    private readonly IUserRepository _userRepository;

    public AddEmployeeHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<OperationResponse<AddEmployeeCommand.Response>> HandleAsync(AddEmployeeCommand.Request request, CancellationToken cancellationToken = new CancellationToken())
    {
        var existingUser = await _userRepository.Query<Domain.Entities.Security.Employee>()
            .FirstOrDefaultAsync(e => e.Email == request.Email, cancellationToken: cancellationToken);
        
        if (existingUser is not null)
            return UserErrors.EmailAlreadyInUse(request.Email);
        
        var employee = new Domain.Entities.Security.Employee(
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber
        );
        var result = await _userRepository.CreateUserAsync(employee, request.Password);
        if(!result.Succeeded)
            return UserErrors.WeakPassword();
        

        return new AddEmployeeCommand.Response
        {
            EmployeeId = employee.Id,
            FullName = employee.FullName,
            Email = employee.Email!
        };
    }
}
