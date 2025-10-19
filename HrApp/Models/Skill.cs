using System.Text.Json.Serialization;

namespace Models;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [JsonIgnore]
    public List<Candidate> Candidates { get; set; } = new();
}
