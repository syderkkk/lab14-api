using System.ComponentModel.DataAnnotations;

namespace Lab14Api.DTOs;

public class StudentData
{
    [Required, StringLength(45)]
    public string FirstName { get; set; } = null!;

    [Required, StringLength(45)]
    public string LastName { get; set; } = null!;

    [Required, StringLength(45)]
    public string Phone { get; set; } = null!;

    [Required, EmailAddress, StringLength(45)]
    public string Email { get; set; } = null!;
}

public class CreateStudentRequest : StudentData
{
    public int GradeId { get; set; }
}

public class CreateStudentsByGradeRequest
{
    public int GradeId { get; set; }

    [Required, MinLength(1)]
    public List<StudentData> Students { get; set; } = null!;
}

public class UpdateContactRequest
{
    public int StudentId { get; set; }

    [Required, StringLength(45)]
    public string Phone { get; set; } = null!;

    [Required, EmailAddress, StringLength(45)]
    public string Email { get; set; } = null!;
}

public class UpdatePersonalDataRequest
{
    public int StudentId { get; set; }

    [Required, StringLength(45)]
    public string FirstName { get; set; } = null!;

    [Required, StringLength(45)]
    public string LastName { get; set; } = null!;
}

public class EnrollRequest
{
    public int StudentId { get; set; }

    [Required, MinLength(1)]
    public List<int> CourseIds { get; set; } = null!;
}

public class EnrollResponse
{
    public int StudentId { get; set; }
    public List<int> EnrolledCourseIds { get; set; } = null!;
    public DateTime Date { get; set; }
}
