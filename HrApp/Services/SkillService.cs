using DTOs;
using Interfaces;
using Models;
using Data;
using Microsoft.EntityFrameworkCore;

namespace Services;

public class SkillService : ISkillService
{
    private readonly HrAppDbContext _context;

    public SkillService(HrAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SkillDto>> GetAllAsync()
    {
        var skills = await _context.Skills.ToListAsync();
        return skills.Select(s => new SkillDto
        {
            Id = s.Id,
            Name = s.Name
        });
    }

    public async Task<SkillDto> AddAsync(CreateSkillDto skillDto)
    {
        var skill = new Skill { Name = skillDto.Name };

        _context.Skills.Add(skill);
        await _context.SaveChangesAsync();

        return new SkillDto
        {
            Id = skill.Id,
            Name = skill.Name
        };
    }

    
}
