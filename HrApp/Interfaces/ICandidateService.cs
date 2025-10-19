using DTOs;
using Models;
using Services;

namespace Interfaces;

public interface ICandidateService
{
    Task<IEnumerable<CandidateDto>> GetAllAsync();
    Task<Candidate?> GetByIdAsync(int id);
    Task<IEnumerable<CandidateDto>> SearchAsync(string? name, List<string>? skills);
    Task<CandidateDto> AddAsync(CreateCandidateDto candidate);
    Task<bool> DeleteAsync(int id);
    Task<AddSkillResult> AddSkillAsync(int candidateId, int skillId);
    Task<RemoveSkillResult> RemoveSkillAsync(int candidateId, int skillId);
}
