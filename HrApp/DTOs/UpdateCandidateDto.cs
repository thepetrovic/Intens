using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class UpdateCandidateDto
{
    [Required]
    public List<int> SkillIds { get; set; } = new();
}
