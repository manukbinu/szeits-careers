using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

public class Department : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public long? ManagerEmployeeId { get; set; }
    public Employee? ManagerEmployee { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
