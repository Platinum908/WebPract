namespace WebPract.DataAccess.Model;

using System.ComponentModel.DataAnnotations;

public class SickLeave
{
    [Key]
    public int Id { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public string? SickLeaveNumber { get; set; } 


    public string? Diagnosis { get; set; } 

    public int EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
}