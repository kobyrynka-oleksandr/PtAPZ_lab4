using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PtAPZ_lab4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesController : ControllerBase
    {
        private readonly IPropertyService _propertyService;

        public PropertiesController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return BadRequest("Місто не може бути порожнім.");
            }

            var result = await _propertyService.SearchAsync(city);
            return Ok(result);
        }

        [HttpPost]
        //[Authorize(Roles = "Landlord")]
        public async Task<IActionResult> CreateListing([FromBody] CreatePropertyDto dto)
        {
            int ownerId = 1;

            await _propertyService.CreateListingAsync(dto, ownerId);
            return StatusCode(201, "Оголошення створено та очікує на модерацію.");
        }

        [HttpPut("{id}/approve")]
        //[Authorize(Roles = "Admin, Moderator")]
        public async Task<IActionResult> ApproveListing(int id)
        {
            await _propertyService.ApproveListingAsync(id);
            return Ok($"Оголошення з ID {id} успішно схвалено.");
        }
    }
}