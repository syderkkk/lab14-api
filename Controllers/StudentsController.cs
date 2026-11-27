using Lab14Api.DTOs;
using Lab14Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab14Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public class StudentsController(StudentService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentRequest request) => Ok(await service.CreateAsync(request));

    [HttpPost("by-grade")]
    public async Task<IActionResult> CreateMany(CreateStudentsByGradeRequest request) => Ok(await service.CreateManyAsync(request));

    [HttpPut("contact")]
    public async Task<IActionResult> UpdateContact(UpdateContactRequest request) => Ok(await service.UpdateContactAsync(request));

    [HttpPut("personal-data")]
    public async Task<IActionResult> UpdatePersonalData(UpdatePersonalDataRequest request) => Ok(await service.UpdatePersonalDataAsync(request));

    [HttpPost("enroll")]
    public async Task<IActionResult> Enroll(EnrollRequest request) => Ok(await service.EnrollAsync(request));
}
