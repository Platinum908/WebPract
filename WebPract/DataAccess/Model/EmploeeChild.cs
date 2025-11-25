namespace WebPract.DataAccess.Model;


using System.ComponentModel.DataAnnotations;

public class EmployeeChild
{
    [Key]
    public int Id { get; set; }


    public string LastName { get; set; } = string.Empty;


    public string FirstName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }


    public DateTime BirthDate { get; set; }
    public int ChildrenCount { get; set; }
    public int EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
}