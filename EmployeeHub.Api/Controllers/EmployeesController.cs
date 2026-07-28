using Asp.Versioning;
using EmployeeHub.Application.Features.Employees.Commands;
using EmployeeHub.Application.DTOs;
using EmployeeHub.Application.Common.Interfaces;
using EmployeeHub.Domain.Entities;
using EmployeeHub.Shared.Pagination;
using EmployeeHub.Shared.Result;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public EmployeesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        var query = await _unitOfWork.Employees.ListAsync();
        var filtered = string.IsNullOrWhiteSpace(search)
            ? query
            : query.Where(x => x.FirstName.Contains(search, StringComparison.OrdinalIgnoreCase) || x.LastName.Contains(search, StringComparison.OrdinalIgnoreCase));

        var items = filtered.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        var result = new PagedResult<EmployeeDto>
        {
            Items = items.Select(x => new EmployeeDto { Id = x.Id, FirstName = x.FirstName, LastName = x.LastName, Email = x.Email, PhoneNumber = x.PhoneNumber, HireDate = x.HireDate, DepartmentId = x.DepartmentId, RoleId = x.RoleId }).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = filtered.Count()
        };

        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(id);
        if (employee is null)
        {
            return NotFound(new { success = false, message = "Employee not found" });
        }

        var dto = new EmployeeDto { Id = employee.Id, FirstName = employee.FirstName, LastName = employee.LastName, Email = employee.Email, PhoneNumber = employee.PhoneNumber, HireDate = employee.HireDate, DepartmentId = employee.DepartmentId, RoleId = employee.RoleId };
        return Ok(new { success = true, data = dto });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeCommand command)
    {
        var handler = new CreateEmployeeCommandHandler(_unitOfWork);
        var result = await handler.Handle(command, HttpContext.RequestAborted);
        return result.Success ? Ok(new { success = true, data = result.Data, message = result.Message }) : BadRequest(new { success = false, message = result.Message, errors = result.Errors });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] EmployeeDto dto)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(id);
        if (employee is null)
        {
            return NotFound(new { success = false, message = "Employee not found" });
        }

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.PhoneNumber = dto.PhoneNumber;
        employee.HireDate = dto.HireDate;
        employee.DepartmentId = dto.DepartmentId;
        employee.RoleId = dto.RoleId;

        await _unitOfWork.Employees.UpdateAsync(employee, HttpContext.RequestAborted);
        await _unitOfWork.SaveChangesAsync(HttpContext.RequestAborted);

        return Ok(new { success = true, data = dto });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(id);
        if (employee is null)
        {
            return NotFound(new { success = false, message = "Employee not found" });
        }

        await _unitOfWork.Employees.DeleteAsync(employee, HttpContext.RequestAborted);
        await _unitOfWork.SaveChangesAsync(HttpContext.RequestAborted);

        return Ok(new { success = true, message = "Employee deleted" });
    }
}
