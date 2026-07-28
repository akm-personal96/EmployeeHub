using EmployeeHub.Application.Common.Interfaces;
using EmployeeHub.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeHub.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public DepartmentsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var departments = await _unitOfWork.Departments.ListAsync();
        return Ok(new { success = true, data = departments });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(id);
        return department is null ? NotFound(new { success = false, message = "Department not found" }) : Ok(new { success = true, data = department });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] Department department)
    {
        await _unitOfWork.Departments.AddAsync(department);
        await _unitOfWork.SaveChangesAsync();
        return Ok(new { success = true, data = department });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Department department)
    {
        var existing = await _unitOfWork.Departments.GetByIdAsync(id);
        if (existing is null)
        {
            return NotFound(new { success = false, message = "Department not found" });
        }

        existing.Name = department.Name;
        existing.Description = department.Description;
        await _unitOfWork.Departments.UpdateAsync(existing);
        await _unitOfWork.SaveChangesAsync();
        return Ok(new { success = true, data = existing });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(id);
        if (department is null)
        {
            return NotFound(new { success = false, message = "Department not found" });
        }

        await _unitOfWork.Departments.DeleteAsync(department);
        await _unitOfWork.SaveChangesAsync();
        return Ok(new { success = true, message = "Department deleted" });
    }
}
