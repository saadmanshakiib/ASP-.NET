using System.ComponentModel.DataAnnotations;

namespace School.Models;

public class Student
{
    [Key]
    public int id { get; set; }
    
    [Required]
    public string name { get; set; }
    
    [Required]
    public string dept { get; set; }
    
    [Required]
    public double cgpa { get; set; }
    
}