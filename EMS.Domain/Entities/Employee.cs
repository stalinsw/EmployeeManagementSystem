
namespace EMS.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public string Designation { get; set; }
    public DateTime DateOfJoining { get; set; }
    public bool IsActive { get; set; } = true;
}
