using EmployeeHub.Domain.Common;

namespace EmployeeHub.Domain.Entities;

public class Employee : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime? HireDate { get; set; }
    public Guid DepartmentId { get; set; }
    public Department? Department { get; set; }
    public Guid RoleId { get; set; }
    public Role? Role { get; set; }
}
