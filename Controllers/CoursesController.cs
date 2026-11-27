using Lab14Api.DTOs;
using Lab14Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab14Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public class CoursesController(CourseService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateCourseRequest request) => Ok(await service.CreateAsync(request));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return Ok(new { message = "Curso eliminado." });
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteMany(DeleteCoursesRequest request)
    {
        await service.DeleteManyAsync(request.CourseIds);
        return Ok(new { message = "Cursos eliminados." });
    }
}
