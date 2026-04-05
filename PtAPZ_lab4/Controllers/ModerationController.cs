using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PtAPZ_lab4.Application.DTOs;
using Swashbuckle.AspNetCore.Annotations;

namespace PtAPZ_lab4.Controllers
{
    [ApiController]
    [Route("v1/moderation")]
    public class ModerationController : ControllerBase
    {
        private readonly IPropertyService _propertyService;

        public ModerationController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [HttpPatch("listings/{id}/review")]
        [SwaggerOperation(
            Summary = "Прийняти рішення по оголошенню (Адмін)",
            Description = "Дозволяє модератору схвалити або відхилити оголошення після перевірки."
        )]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ReviewListing(string id, [FromBody] ReviewListingDto dto)
        {
            if (dto.Action == "reject" && string.IsNullOrEmpty(dto.RejectionReason))
            {
                return BadRequest(new { message = "Причина відхилення є обов'язковою." });
            }

            if (dto.Action == "approve")
            {
                await _propertyService.ApproveListingAsync(id);
            }


            return Ok(new { message = $"Оголошення {id} отримало статус: {dto.Action}" });
        }
    }
}