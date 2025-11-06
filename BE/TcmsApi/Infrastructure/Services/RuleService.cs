using Application;
using Application.Dtos;
using Application.Filters;
using Application.Repositories;
using Application.Services;
using Domain.Entities;
using Infrastructure.Mapping;
using Infrastructure.Repositories;

namespace Infrastructure.Services
{
    public class RuleService : IRuleService
    {
        private readonly IRepository<Rule, DefaultFilter> _ruleRepository;

        public RuleService(IRepository<Rule, DefaultFilter> ruleRepository)
        {
            _ruleRepository = ruleRepository ?? throw new ArgumentNullException(nameof(ruleRepository));
        }

        public async Task<RuleReadDto> CreateAsync(RuleCreateDto entity)
        {
            var toCreate = entity.ToDomain();

            var created = await _ruleRepository.CreateAsync(toCreate);

            var dto = created.ToReadDto();

            return dto;
        }

        public async Task DeleteAsync(int id)
        {
            await _ruleRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<RuleReadDto>> GetAllAsync(QueryString<DefaultFilter> query)
        {
            var rules = await _ruleRepository.GetAllAsync(query);

            var dtos = rules.ToReadDto();

            return dtos;
        }

        public async Task<RuleReadDto> GetAsync(int id)
        {
            var rule = await _ruleRepository.GetAsync(id);

            var dto = rule.ToReadDto();

            return dto;
        }

        public async Task UpdateAsync(int id, RuleUpdateDto entity)
        {
            var toUpdate = entity.ToDomain();
            toUpdate.Id = id;

            await _ruleRepository.UpdateAsync(toUpdate);
        }
    }
}
