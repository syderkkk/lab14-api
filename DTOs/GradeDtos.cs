using System.ComponentModel.DataAnnotations;

namespace Lab14Api.DTOs;

public class CreateGradeRequest
{
    [Required, StringLength(45)]
    public string Name { get; set; } = null!;

    [Required, StringLength(45)]
    public string Description { get; set; } = null!;
}
