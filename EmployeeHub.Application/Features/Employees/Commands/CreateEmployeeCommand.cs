using EmployeeHub.Application.Common.Interfaces;
using EmployeeHub.Domain.Entities;
using EmployeeHub.Shared.Result;

namespace EmployeeHub.Application.Features.Employees.Commands;

public class CreateEmployeeCommand
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime? HireDate { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid RoleId { get; set; }
}

public class CreateEmployeeCommandHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = new EmployeeHub.Domain.Entities.Employee
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            HireDate = request.HireDate,
            DepartmentId = request.DepartmentId,
            RoleId = request.RoleId
        };

        await _unitOfWork.Employees.AddAsync(employee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Ok(employee.Id);
    }
}
