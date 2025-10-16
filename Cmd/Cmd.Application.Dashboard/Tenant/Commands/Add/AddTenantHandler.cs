using Cmd.Application.Shared.Interfaces;
using Cmd.Domain.Entities.Security;
using Cmd.Domain.Errors;
using Doraemon.Application.Core.Requests;
using Microsoft.EntityFrameworkCore;

namespace Cmd.Application.Dashboard.Tenant.Commands.Add;

public class AddTenantHandler : IDoRequestHandler<AddTenantCommand.Request, OperationResponse<AddTenantCommand.Response>>
{
    private readonly IRepository _repository;
    private readonly IUserRepository _userRepository;

    public AddTenantHandler(IRepository repository, IUserRepository userRepository)
    {
        _repository = repository;
        _userRepository = userRepository;
    }

    public async Task<OperationResponse<AddTenantCommand.Response>> HandleAsync(AddTenantCommand.Request request, CancellationToken cancellationToken = new CancellationToken())
    {
        var existingTenant = await _repository.Query<Domain.Entities.Tenant>()
            .FirstOrDefaultAsync(t => t.TenantKey == request.TenantKey, cancellationToken: cancellationToken);
        
        if (existingTenant is not null)
            return new Doraemon.Exceptions.Http.HttpMessage("Tenant key already exists.", System.Net.HttpStatusCode.Conflict);
        
        var existingUser = await _userRepository.Query<Domain.Entities.Security.Employee>()
            .FirstOrDefaultAsync(e => e.Email == request.AdminEmail, cancellationToken: cancellationToken);
        
        if (existingUser is not null)
            return UserErrors.EmailAlreadyInUse(request.AdminEmail);
        var tenant = new Domain.Entities.Tenant(
            request.TenantName,
            request.TenantKey
        );

        await _repository.AddAsync(tenant);
        await _repository.SaveChangesAsync(cancellationToken);
        
        var adminEmployee = new Domain.Entities.Security.Employee(
            request.AdminFirstName,
            request.AdminLastName,
            request.AdminEmail,
            request.AdminPhoneNumber
        );
        adminEmployee.SetTenantId(tenant.Id);
        var result = await _userRepository.CreateUserAsync(adminEmployee, request.AdminPassword);
        
        if (!result.Succeeded)
        {
            _repository.SoftDelete(tenant);
            await _repository.SaveChangesAsync(cancellationToken);
            return UserErrors.WeakPassword();
        }
        return OperationResponse<AddTenantCommand.Response>.Ok(new AddTenantCommand.Response
        {
            TenantId = tenant.Id,
            TenantName = tenant.Name,
            TenantKey = tenant.TenantKey,
            AdminId = adminEmployee.Id,
            AdminFullName = adminEmployee.FullName,
            AdminEmail = adminEmployee.Email!,
            AdminPhoneNumber = adminEmployee.PhoneNumber!
        });
    }
}
