using DTOs;
using Interfaces;
using Models;
using Data;
using Microsoft.EntityFrameworkCore;

namespace Services;

public enum AddSkillResult
{
    Success,
    CandidateNotFound,
    SkillNotFound,
    AlreadyExists
}
public enum RemoveSkillResult
{
    Success,
    CandidateNotFound,
    SkillNotFound
}

public class CandidateService : ICandidateService
{
    private readonly HrAppDbContext _context;

    public CandidateService(HrAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CandidateDto>> GetAllAsync()
    {

        var candidates = await _context.Candidates
            .Include(c => c.Skills)
            .ToListAsync();

        return candidates.Select(c => new CandidateDto
        {
            Id = c.Id,
            Name = c.Name,
            DateOfBirth = c.DateOfBirth,
            ContactNumber = c.ContactNumber,
            Email = c.Email,
            Skills = c.Skills
                .Select(s => new SkillDto { Id = s.Id, Name = s.Name })
                .ToList()
        });
    }

    public Task<Candidate?> GetByIdAsync(int id)
    {
        return _context.Candidates
            .Include(c => c.Skills)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<CandidateDto> AddAsync(CreateCandidateDto request)
    {
        var existingCandidate = await _context.Candidates
            .AnyAsync(c => c.Email == request.Email);
        if (existingCandidate)
            throw new InvalidOperationException($"Candidate with email {request.Email} already exists.");

        var candidate = new Candidate
        {
            Name = request.Name,
            DateOfBirth = request.DateOfBirth,
            ContactNumber = request.ContactNumber,
            Email = request.Email
        };

        if (request.Skillds.Any())
        {
            var skills = await _context.Skills
                .Where(s => request.Skillds.Contains(s.Id))
                .ToListAsync();

            candidate.Skills.AddRange(skills);
        }

        _context.Candidates.Add(candidate);
        await _context.SaveChangesAsync();

        return new CandidateDto
        {
            Id = candidate.Id,
            Name = candidate.Name,
            DateOfBirth = candidate.DateOfBirth,
            ContactNumber = candidate.ContactNumber,
            Email = candidate.Email,
            Skills = candidate.Skills
                .Select(s => new SkillDto { Id = s.Id, Name = s.Name })
                .ToList()
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var candidate = await _context.Candidates
        .Include(c => c.Skills)
        .FirstOrDefaultAsync(c => c.Id == id);

        if (candidate == null)
            return false;

        _context.Candidates.Remove(candidate);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<IEnumerable<CandidateDto>> SearchAsync(string? name, List<string>? skillNames)
    {
        var query = _context.Candidates
        .Include(c => c.Skills)
        .AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(c => c.Name.ToLower().Contains(name.ToLower()));
        }

        if (skillNames != null && skillNames.Any())
        {
            var lowered = skillNames.Select(s => s.ToLower()).ToList();

            query = query.Where(c =>
                c.Skills.Any(s => lowered.Contains(s.Name.ToLower())));
        }

        var candidates = await query.ToListAsync();

        return candidates.Select(c => new CandidateDto
        {
            Id = c.Id,
            Name = c.Name,
            DateOfBirth = c.DateOfBirth,
            ContactNumber = c.ContactNumber,
            Email = c.Email,
            Skills = c.Skills.Select(s => new SkillDto
            {
                Id = s.Id,
                Name = s.Name
            }).ToList()
        });
    }


    public async Task<AddSkillResult> AddSkillAsync(int candidateId, int skillId)
    {
        var candidate = await _context.Candidates
            .Include(c => c.Skills)
            .FirstOrDefaultAsync(c => c.Id == candidateId);

        if (candidate == null)
            return AddSkillResult.CandidateNotFound;

        var skill = await _context.Skills.FindAsync(skillId);
        if (skill == null)
            return AddSkillResult.SkillNotFound;

        if (candidate.Skills.Any(s => s.Id == skillId))
            return AddSkillResult.AlreadyExists;

        candidate.Skills.Add(skill);
        await _context.SaveChangesAsync();
        return AddSkillResult.Success;
    }
    public async Task<RemoveSkillResult> RemoveSkillAsync(int candidateId, int skillId)
    {
        var candidate = await _context.Candidates
            .Include(c => c.Skills)
            .FirstOrDefaultAsync(c => c.Id == candidateId);

        if (candidate == null)
            return RemoveSkillResult.CandidateNotFound;

        var skill = candidate.Skills.FirstOrDefault(s => s.Id == skillId);
        if (skill == null)
            return RemoveSkillResult.SkillNotFound;

        candidate.Skills.Remove(skill);
        await _context.SaveChangesAsync();

        return RemoveSkillResult.Success;
    }
}
