
namespace EMS.Application.DTOs.Employee;

public class CreateEmployeeDto
{
    public string Name { get; set; }
    public string Department { get; set; }
    public string Designation { get; set; }
    public DateTime DateOfJoining { get; set; }
}

