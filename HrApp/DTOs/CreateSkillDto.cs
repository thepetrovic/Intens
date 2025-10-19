using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class CreateSkillDto
{
    [Required(ErrorMessage = "Skill name is required.")]
    [RegularExpression(@"^[A-Za-z0-9!@#\$%\^&\*\(\)_\+\-=\[\]{}\\|,.<>\/? ]+$", 
        ErrorMessage = "Input error")]
    public string Name { get; set; } = string.Empty;
}
