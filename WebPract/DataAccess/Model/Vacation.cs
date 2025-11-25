using System.ComponentModel.DataAnnotations;

namespace WebPract.DataAccess.Model;

public class Vacation
{
    [Key]
    public int Id { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }


    public VacationType Type { get; set; }

   
    public string? Comments { get; set; }

    public int EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
}

public enum VacationType
{
    Annual,   
    Administrative, 
    Maternity, 
    Unpaid    
}