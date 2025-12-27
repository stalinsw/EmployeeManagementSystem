using EMS.Application.Common;
using EMS.Application.DTOs.Leave;
using EMS.Domain.Entities;
using EMS.Domain.Enums;
using EMS.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EMS.API.Controllers;

[Route("api/leaves")]
[ApiController]
[Authorize]
public class LeaveController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public LeaveController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [Authorize(Roles = "Employee")]
    public IActionResult ApplyLeave(ApplyLeaveDto dto)
    {
        var email = User.FindFirst(ClaimTypes.Email)?.Value;

        var employee = _context.Employees.Include(e => e.User).FirstOrDefault(e => e.User.Email == email);

        if (employee == null) 
            return Unauthorized(new ApiResponse<string>
            {
                Success = false,
                Message = "Employee not found.",
                Data = null
            });

        var leave = new LeaveRequest
        {
            EmployeeId = employee.Id,
            FromDate = dto.FromDate,
            ToDate = dto.ToDate,
            Status = LeaveStatus.Pending
        };

        _context.LeaveRequests.Add(leave);
        _context.SaveChanges();

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Leave applied successfully",
            Data = null
        });
    }

    [HttpGet]
    [Authorize(Roles = "Admin,HR,Manager")]
    public IActionResult GetAllLeaves()
    {
        var leaves = _context.LeaveRequests.Select(l => new LeaveResponseDto
        {
            Id = l.Id,
            EmployeeId = l.EmployeeId,
            FromDate = l.FromDate,
            ToDate = l.ToDate,
            Status = l.Status
        })
        .ToList();

        return Ok(new ApiResponse<List<LeaveResponseDto>>
        {
            Success = true,
            Message = "Leaves retrieved successfully",
            Data = leaves
        });
    }

    [HttpGet("my/{employeeId}")]
    [Authorize(Roles = "Employee")]
    public IActionResult GetMyLeaves(int employeeId)
    {
        var leaves = _context.LeaveRequests.Where(l => l.EmployeeId == employeeId).Select(l => new LeaveResponseDto
        {
            Id = l.Id,
            FromDate = l.FromDate,
            ToDate = l.ToDate,
            Status = l.Status
        })
        .ToList();

        return Ok(new ApiResponse<List<LeaveResponseDto>>
        {
            Success = true,
            Message = "Leaves retrieved successfully",
            Data = leaves
        });
    }

    [HttpPut("approve/{id}")]
    [Authorize(Roles = "HR,Manager")]
    public IActionResult ApproveLeave(int id)
    {
        var leave = _context.LeaveRequests.Find(id);

        if (leave == null)
            return NotFound();

        leave.Status = LeaveStatus.Approved;

        _context.SaveChanges();

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Leave approved",
            Data = null
        });
    }

    [HttpPut("reject/{id}")]
    [Authorize(Roles = "HR,Manager")]
    public IActionResult RejectLeave(int id)
    {
        var leave = _context.LeaveRequests.Find(id);

        if (leave == null)
            return NotFound();

        leave.Status = LeaveStatus.Rejected;

        _context.SaveChanges();

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Leave rejected",
            Data = null
        });
    }
}
