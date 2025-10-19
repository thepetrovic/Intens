using System.ComponentModel.DataAnnotations;

namespace Models;

public class Candidate
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [RegularExpression(@"^[A-ZČĆŽŠĐ][a-zčćžšđ]+(\s[A-ZČĆŽŠĐ][a-zčćžšđ]+)*$",
        ErrorMessage = "Name must start with a capital letter and contain only letters.")]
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

    
    public List<Skill> Skills { get; set; } = new();
}
