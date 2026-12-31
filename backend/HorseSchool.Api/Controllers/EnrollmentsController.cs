using HorseSchool.Services.DTOs;
using HorseSchool.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace HorseSchool.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly EnrollmentService _service;
    public EnrollmentsController(EnrollmentService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<EnrollmentResponse>> Create([FromBody] EnrollmentRequest req)
    {
        var created = await _service.CreateAsync(req);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EnrollmentResponse>> Get(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpGet("by-lesson/{lessonId:int}")]
    public async Task<ActionResult<List<EnrollmentResponse>>> ByLesson(int lessonId)
        => Ok(await _service.GetByLessonAsync(lessonId));

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        await _service.CancelAsync(id);
        return NoContent();
    }

    [HttpGet("stats")]
    public async Task<ActionResult<EnrollmentStatsResponse>> Stats()
        => Ok(await _service.GetStatsAsync());
}
