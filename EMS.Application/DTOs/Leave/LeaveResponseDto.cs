
using EMS.Domain.Enums;

namespace EMS.Application.DTOs.Leave;
public class LeaveResponseDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public LeaveStatus Status { get; set; }
}
