namespace WebPract.DataAccess.Model;


using System.ComponentModel.DataAnnotations;

public class Employee
{
    [Key]
    public int Id { get; set; }

   
    public string LastName { get; set; } = string.Empty;


    public string FirstName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public DateTime BirthDate { get; set; }


    public string Address { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;


    public string? Phone { get; set; }


    public string? Email { get; set; }

    public int ChildrenCount { get; set; }
    public int PositionId { get; set; }
    public virtual Position Position { get; set; } = null!;

    public int DepartmentId { get; set; }
    public virtual Department Department { get; set; } = null!;
    public virtual ICollection<Education> Educations { get; set; } = new List<Education>();
    public virtual ICollection<WorkHistory> WorkHistories { get; set; } = new List<WorkHistory>();
    public virtual ICollection<ServiceMovement> ServiceMovements { get; set; } = new List<ServiceMovement>();
    public virtual ICollection<SickLeave> SickLeaves { get; set; } = new List<SickLeave>();
    public virtual ICollection<Vacation> Vacations { get; set; } = new List<Vacation>();
    public virtual ICollection<EmployeeChild> Children { get; set; } = new List<EmployeeChild>();
}