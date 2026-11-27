using Lab14Api.DTOs;
using Lab14Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab14Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public class GradesController(GradeService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateGradeRequest request) => Ok(await service.CreateAsync(request));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return Ok(new { message = "Grado eliminado." });
    }
}
