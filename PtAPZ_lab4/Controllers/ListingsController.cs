using Microsoft.AspNetCore.Mvc;
using PtAPZ_lab4.Application.DTOs;
using Swashbuckle.AspNetCore.Annotations;

namespace PtAPZ_lab4.Controllers
{
    [ApiController]
    [Route("v1/listings")]
    public class ListingsController : ControllerBase
    {
        private readonly IPropertyService _propertyService;

        public ListingsController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Отримати список оголошень",
            Description = "Повертає пагінований список активних оголошень з можливістю фільтрації та сортування."
        )]
        public async Task<IActionResult> GetListings([FromQuery] SearchListingsQuery query)
        {
            var result = await _propertyService.SearchAsync(query);

            return Ok(new { message = "Список оголошень успішно отримано", data = result, filters = query });
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Створити нове оголошення",
            Description = "Дозволяє орендодавцю розмістити нове оголошення про оренду нерухомості."
        )]
        // [Authorize(Roles = "Landlord")]
        public async Task<IActionResult> CreateListing([FromBody] CreateListingDto dto)
        {
            int ownerId = 1;
            string generatedId = await _propertyService.CreateListingAsync(dto, ownerId);

            return StatusCode(201, new
            {
                status = "pending",
                message = "Оголошення створено та проходить модерацію.",
                testInfo = $"[ДЛЯ ТЕСТУ] ID для модерації: {generatedId}"
            });
        }
    }
}