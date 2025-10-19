using DTOs;
using Models;

namespace Interfaces;

public interface ISkillService
{
    Task<IEnumerable<SkillDto>> GetAllAsync();
    Task<SkillDto> AddAsync(CreateSkillDto skill);
}
