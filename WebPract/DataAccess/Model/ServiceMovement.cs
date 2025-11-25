using System.ComponentModel.DataAnnotations;

namespace WebPract.DataAccess.Model;


public class ServiceMovement
{
    [Key]
    public int Id { get; set; }

    public string Type { get; set; } = string.Empty;

    public DateTime Date { get; set; } 

    public string? OrderNumber { get; set; } 
    
    public int? PreviousDepartmentId { get; set; }
    public virtual Department? PreviousDepartment { get; set; }

    public int? PreviousPositionId { get; set; }
    public virtual Position? PreviousPosition { get; set; }
    
    public int NewDepartmentId { get; set; }
    public virtual Department NewDepartment { get; set; } = null!;

    public int NewPositionId { get; set; }
    public virtual Position NewPosition { get; set; } = null!;

    public string? Comments { get; set; }

    public int EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
}
