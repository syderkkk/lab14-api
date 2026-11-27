using System.ComponentModel.DataAnnotations;

namespace Lab14Api.DTOs;

public class CreateCourseRequest
{
    [Required, StringLength(45)]
    public string Name { get; set; } = null!;

    [Range(1, 100)]
    public int Credit { get; set; }
}

public class DeleteCoursesRequest
{
    [Required, MinLength(1)]
    public List<int> CourseIds { get; set; } = null!;
}
