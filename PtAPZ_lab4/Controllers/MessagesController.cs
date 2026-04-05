using Microsoft.AspNetCore.Mvc;
using PtAPZ_lab4.Application.DTOs;
using Swashbuckle.AspNetCore.Annotations;

namespace PtAPZ_lab4.Controllers
{
    [ApiController]
    [Route("v1/messages")]
    public class MessagesController : ControllerBase
    {
        [HttpPost]
        [SwaggerOperation(
            Summary = "Надіслати повідомлення",
            Description = "Надсилає нове повідомлення іншому користувачу в контексті конкретного оголошення."
        )]
        // [Authorize]
        public IActionResult SendMessage([FromBody] SendMessageDto dto)
        {
            // if (currentUserId == dto.RecipientId) return BadRequest();

            return StatusCode(201, new { message = "Повідомлення надіслано успішно." });
        }
    }
}
