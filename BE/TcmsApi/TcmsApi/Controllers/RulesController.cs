using Application;
using Application.Dtos;
using Application.Filters;
using Application.Services;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TcmsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RulesController : ControllerBase
    {
        private readonly IRuleService _ruleService;

        public RulesController(IRuleService ruleService)
        {
            _ruleService = ruleService ?? throw new ArgumentNullException(nameof(ruleService));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var rule = await _ruleService.GetAsync(id);
            return Ok(rule);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] QueryString<DefaultFilter> query)
        {
            var rules = await _ruleService.GetAllAsync(query);
            return Ok(rules);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] RuleCreateDto dto)
        {
            var rule = await _ruleService.CreateAsync(dto);

            return Created($"api/components/{rule.Id}", rule);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] RuleUpdateDto dto)
        {
            await _ruleService.UpdateAsync(id, dto);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _ruleService.DeleteAsync(id);
            return NoContent();
        }
    }
}
