using EMS.Application.Common;
using EMS.Application.DTOs.Employee;
using EMS.Domain.Entities;
using EMS.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EMS.API.Controllers;

[Route("api/employees")]
[ApiController]
[Authorize]
public class EmployeeController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public EmployeeController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,HR")]
    public IActionResult Create(CreateEmployeeDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var employee = new Employee
        {
            Name = dto.Name,
            Department = dto.Department,
            Designation = dto.Designation,
            DateOfJoining = dto.DateOfJoining,
            UserId = userId
        };

        _context.Employees.Add(employee);
        _context.SaveChanges();

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Employee created successfully",
            Data = null
        });
    }

    [HttpGet]
    [Authorize(Roles = "Admin,HR,Manager")]
    public IActionResult GetAll(int page=1, int pageSize = 10)
    {
        var employees = _context.Employees
            .Where(e => e.IsActive)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Department = e.Department,
                    Designation = e.Designation,
                })
            .ToList();

        return Ok(employees);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var employee = _context.Employees.FirstOrDefault(e => e.Id == id && e.IsActive);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,HR")]
    public IActionResult Update(int id, CreateEmployeeDto dto)
    {
        var employee = _context.Employees.Find(id);

        if (employee == null)
            return NotFound();

        employee.Name = dto.Name;
        employee.Department = dto.Department;
        employee.Designation = dto.Designation;
        employee.DateOfJoining = dto.DateOfJoining;

        _context.SaveChanges();

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Employee updated successfully",
            Data = null
        });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var employee = _context.Employees.Find(id);

        if (employee == null)
            return NotFound();

        employee.IsActive = false;
        _context.SaveChanges();

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Employee deleted",
            Data = null
        });
    }
}
