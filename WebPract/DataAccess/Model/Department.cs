using System.ComponentModel.DataAnnotations;

namespace WebPract.DataAccess.Model;

public class Department
{
    [Key]
    public int Id { get; set; }

   
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}