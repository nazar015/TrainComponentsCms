using Application.Dtos;
using Application.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IComponentService
    {
        Task<ComponentReadDto> GetAsync(int id);
        Task<IEnumerable<ComponentReadDto>> GetAllAsync(QueryString<ComponentFilter> query);
        Task<ComponentReadDto> CreateAsync(ComponentCreateDto entity);
        Task UpdateAsync(int id, ComponentUpdateDto entity);
        Task DeleteAsync(int id);
    }
}
