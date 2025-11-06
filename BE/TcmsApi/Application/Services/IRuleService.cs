using Application.Dtos;
using Application.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IRuleService
    {
        Task<RuleReadDto> GetAsync(int id);
        Task<IEnumerable<RuleReadDto>> GetAllAsync(QueryString<DefaultFilter> query);
        Task<RuleReadDto> CreateAsync(RuleCreateDto entity);
        Task UpdateAsync(int id, RuleUpdateDto entity);
        Task DeleteAsync(int id);
    }
}
