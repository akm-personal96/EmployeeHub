namespace EmployeeHub.Application.DTOs;

public class EmployeeDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime? HireDate { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid RoleId { get; set; }
}
