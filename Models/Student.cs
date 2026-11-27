using System.ComponentModel.DataAnnotations.Schema;

namespace Lab14Api.Models;

public class Student
{
    public int StudentId { get; set; }
    public int GradeId { get; set; }

    [Column(TypeName = "varchar(45)")]
    public string FirstName { get; set; } = null!;

    [Column(TypeName = "varchar(45)")]
    public string LastName { get; set; } = null!;

    [Column(TypeName = "varchar(45)")]
    public string Phone { get; set; } = null!;

    [Column(TypeName = "varchar(45)")]
    public string Email { get; set; } = null!;

    public Grade? Grade { get; set; }
}
