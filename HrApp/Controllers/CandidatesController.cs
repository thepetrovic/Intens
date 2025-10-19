using DTOs;
using Interfaces;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class CandidatesController : ControllerBase
{
    private readonly ICandidateService _candidateService;

    public CandidatesController(ICandidateService candidateService)
    {
        _candidateService = candidateService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var candidates = await _candidateService.GetAllAsync();
        return Ok(candidates);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var candidate = await _candidateService.GetByIdAsync(id);
        if (candidate == null)
        {
            return NotFound(new { message = $"Candidate with ID {id} not found." });
        }
        return Ok(candidate);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateCandidateDto request)
    {
        try
        {
            var created = await _candidateService.AddAsync(request);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _candidateService.DeleteAsync(id);
        if (!deleted)
            return NotFound($"Candidate with id = {id} not found.");

        return Ok($"Candidate with id = {id} was successfully deleted.");
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? name, [FromQuery] List<string>? skills)
    {
        if (string.IsNullOrWhiteSpace(name) && (skills == null || !skills.Any()))
        {
            var all = await _candidateService.GetAllAsync();
            return Ok(all);
        }

        var results = await _candidateService.SearchAsync(name, skills);
        if (results == null || !results.Any())
        {
            return NotFound(new { message = "Not found candidate" });
        }
        
        return Ok(results);
    }

    [HttpPost("{candidateId}/skills/{skillId}")]
    public async Task<IActionResult> AddSkill(int candidateId, int skillId)
    {
        var result = await _candidateService.AddSkillAsync(candidateId, skillId);

        return result switch
        {
            AddSkillResult.Success => Ok($"Skill {skillId} added to candidate {candidateId}."),
            AddSkillResult.CandidateNotFound => NotFound("Candidate not found."),
            AddSkillResult.SkillNotFound => NotFound("Skill not found."),
            AddSkillResult.AlreadyExists => BadRequest("Candidate already has this skill."),
            _ => StatusCode(500, "Unexpected error")
        };
    }


    [HttpDelete("{candidateId}/skills/{skillId}")]
    public async Task<IActionResult> RemoveSkill(int candidateId, int skillId)
    {
        var result = await _candidateService.RemoveSkillAsync(candidateId, skillId);

        return result switch
        {
            RemoveSkillResult.Success => Ok($"Skill {skillId} removed from candidate {candidateId}."),
            RemoveSkillResult.CandidateNotFound => NotFound("Candidate not found."),
            RemoveSkillResult.SkillNotFound => NotFound("Candidate does not have this skill."),
            _ => StatusCode(500, "Unexpected error")
        };
    }


}
