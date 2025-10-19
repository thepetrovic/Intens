using Models;
using Data;

namespace Seed;

public static class DbInitializer
{
    public static void Seed(HrAppDbContext context)
    {
        if (context.Candidates.Any()) return;

        var skills = new List<Skill>
        {
            new Skill { Name = "C#" },
            new Skill { Name = "SQL" },
            new Skill { Name = "English" }
        };

        var candidates = new List<Candidate>
        {
            new Candidate
            {
                Name = "Marko Marković",
                DateOfBirth = new DateTime(1998, 3, 12),
                ContactNumber = "0601234567",
                Email = "marko@example.com",
                Skills = new List<Skill> { skills[0], skills[1] }
            },
            new Candidate
            {
                Name = "Ana Petrović",
                DateOfBirth = new DateTime(1995, 7, 21),
                ContactNumber = "0619876543",
                Email = "ana@example.com",
                Skills = new List<Skill> { skills[2] }
            }
        };

        context.Skills.AddRange(skills);
        context.Candidates.AddRange(candidates);
        context.SaveChanges();
    }
}
