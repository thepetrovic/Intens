using System.ComponentModel.DataAnnotations;

namespace DTOs;

public class CreateCandidateDto
{
    [Required(ErrorMessage = "Name is required.")]
    [RegularExpression(@"^[A-ZČĆŽŠĐ][a-zčćžšđ]+(\s[A-ZČĆŽŠĐ][a-zčćžšđ]+)*$",
        ErrorMessage = "Invalid name format")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required]
    [RegularExpression(@"^0[0-9]{8,9}$", ErrorMessage = "Invalid phone number format.")]
    public string ContactNumber { get; set; } = string.Empty;

    [Required]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;

    public List<int> Skillds { get; set; } = new();
}
