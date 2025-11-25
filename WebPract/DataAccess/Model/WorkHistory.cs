namespace WebPract.DataAccess.Model;

using System.ComponentModel.DataAnnotations;

public class WorkHistory
{
    [Key]
    public int Id { get; set; }


    public string CompanyName { get; set; } = string.Empty;

    public string? Position { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public string? Description { get; set; }

    public int EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
}