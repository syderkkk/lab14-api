using System.ComponentModel.DataAnnotations.Schema;

namespace Lab14Api.Models;

public class Course
{
    public int CourseId { get; set; }

    [Column(TypeName = "varchar(45)")]
    public string Name { get; set; } = null!;

    public int Credit { get; set; }
}
