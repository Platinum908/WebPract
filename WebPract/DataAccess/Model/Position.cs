namespace WebPract.DataAccess.Model;


using System.ComponentModel.DataAnnotations;

public class Position
{
    [Key]
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    
    public required string RequiredEducationLevel { get; set; }
    
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}