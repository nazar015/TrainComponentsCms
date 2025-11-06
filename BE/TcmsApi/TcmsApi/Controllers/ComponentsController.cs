using Application;
using Application.Dtos;
using Application.Filters;
using Application.Services;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TcmsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComponentsController : ControllerBase
    {
        private readonly IComponentService _componentService;

        public ComponentsController(IComponentService componentService)
        {
            _componentService = componentService ?? throw new ArgumentNullException(nameof(componentService));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var component = await _componentService.GetAsync(id);
            return Ok(component);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] QueryString<ComponentFilter> query)
        {
            var components = await _componentService.GetAllAsync(query);
            return Ok(components);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] ComponentCreateDto dto)
        {
            var component = await _componentService.CreateAsync(dto);

            return Created($"api/components/{component.Id}", component);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] ComponentUpdateDto dto)
        {
            await _componentService.UpdateAsync(id, dto);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _componentService.DeleteAsync(id);
            return NoContent();
        }
    }
}
