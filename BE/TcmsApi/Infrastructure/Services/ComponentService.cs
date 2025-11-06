using Application;
using Application.Dtos;
using Application.Filters;
using Application.Repositories;
using Application.Services;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Mapping;

namespace Infrastructure.Services
{
    public class ComponentService : IComponentService
    {
        private readonly IRepository<Component, ComponentFilter> _componentRepository;

        public ComponentService(IRepository<Component, ComponentFilter> componentRepository)
        {
            _componentRepository = componentRepository ?? throw new ArgumentNullException(nameof(componentRepository));
        }

        public async Task<ComponentReadDto> GetAsync(int id)
        {
            var component = await _componentRepository.GetAsync(id)
                ?? throw new NotFoundException();

            var dto = component.ToReadDto();

            return dto;
        }

        public async Task<IEnumerable<ComponentReadDto>> GetAllAsync(QueryString<ComponentFilter> query)
        {
            var components = await _componentRepository.GetAllAsync(query);

            var dtos = components.ToReadDto();

            return dtos;
        }

        public async Task<ComponentReadDto> CreateAsync(ComponentCreateDto entity)
        {
            var toCreate = entity.ToDomain();

            var created = await _componentRepository.CreateAsync(toCreate);
            
            var dto = created.ToReadDto();

            return dto;
        }

        public async Task UpdateAsync(int id, ComponentUpdateDto entity)
        {
            var toUpdate = entity.ToDomain();
            toUpdate.Id = id;

            await _componentRepository.UpdateAsync(toUpdate);
        }

        public async Task DeleteAsync(int id)
        {
            await _componentRepository.DeleteAsync(id);
        }
    }
}
