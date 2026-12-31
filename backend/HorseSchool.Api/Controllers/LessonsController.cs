using HorseSchool.Services.DTOs;
using HorseSchool.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace HorseSchool.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LessonsController : ControllerBase
{
    private readonly LessonService _service;
    public LessonsController(LessonService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<LessonResponse>>> GetAll([FromQuery] LessonQuery q)
        => Ok(await _service.GetAllAsync(q));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LessonResponse>> Get(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<LessonResponse>> Create([FromBody] LessonRequest req)
    {
        var created = await _service.CreateAsync(req);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<LessonResponse>> Update(int id, [FromBody] LessonRequest req)
        => Ok(await _service.UpdateAsync(id, req));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
