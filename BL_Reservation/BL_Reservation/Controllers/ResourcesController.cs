using BL_Reservation.Shared.DTOs.Resources;
using BL_Reservation.Shared.Enums;
using BL_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Reservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ResourcesController(IResourceService resourceService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ResourceDto>>> GetAll([FromQuery] ResourceType? type = null, [FromQuery] bool activeOnly = false)
        {
            var resources = await resourceService.GetAllResourcesAsync(type, activeOnly);
            return Ok(resources);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResourceDto>> GetById(int id)
        {
            var resource = await resourceService.GetResourceByIdAsync(id);
            return resource is null ? NotFound() : Ok(resource);
        }

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<ActionResult<ResourceDto>> Create([FromBody] CreateOrUpdateResourceDto dto)
        {
            var created = await resourceService.CreateResourceAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> Update(int id, [FromBody] CreateOrUpdateResourceDto dto)
        {
            var updated = await resourceService.UpdateResourceAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/toggle-status")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var toggled = await resourceService.ToggleResourceStatusAsync(id);
            return toggled ? NoContent() : NotFound();
        }
    }
}
