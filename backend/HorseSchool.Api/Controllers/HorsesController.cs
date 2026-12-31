using HorseSchool.Services.DTOs;
using HorseSchool.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace HorseSchool.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HorsesController : ControllerBase
{
    private readonly HorseService _service;
    public HorsesController(HorseService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<HorseResponse>>> GetAll([FromQuery] HorseQuery q)
        => Ok(await _service.GetAllAsync(q));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HorseResponse>> Get(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<HorseResponse>> Create([FromBody] HorseRequest req)
    {
        var created = await _service.CreateAsync(req);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<HorseResponse>> Update(int id, [FromBody] HorseRequest req)
        => Ok(await _service.UpdateAsync(id, req));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
