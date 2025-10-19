using DTOs;
using Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillController : ControllerBase
{
  private readonly ISkillService _skillService;

    public SkillController(ISkillService skillService)
    {
        _skillService = skillService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var skill = await _skillService.GetAllAsync();
        return Ok(skill);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateSkillDto skillDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _skillService.AddAsync(skillDto);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }
}
