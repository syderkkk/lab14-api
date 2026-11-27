using System.ComponentModel.DataAnnotations.Schema;

namespace Lab14Api.Models;

public class Grade
{
    public int GradeId { get; set; }

    [Column(TypeName = "varchar(45)")]
    public string Name { get; set; } = null!;

    [Column(TypeName = "varchar(45)")]
    public string Description { get; set; } = null!;
}
