using System.ComponentModel.DataAnnotations;

namespace WebPract.DataAccess.Model;

public class Education
{
    [Key]
    public int Id { get; set; }

 
    public string Level { get; set; } = string.Empty;


    public string InstitutionName { get; set; } = string.Empty;

    public string? Specialty { get; set; }

    public int GraduationYear { get; set; } 

   
    public int EmployeeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
}

public enum EducationLevel
{
    Secondary,
    SecondarySpecial,
    IncompleteHigher, 
    Higher,       
    Bachelor,       
    Master,      
    PhD,            
    DoctorOfSciences
}