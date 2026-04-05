using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PtAPZ_lab4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        [HttpPost("messages")]
        //[Authorize]
        public IActionResult SendMessage([FromBody] string messageText)
        {
            if (string.IsNullOrWhiteSpace(messageText))
            {
                return BadRequest("Повідомлення не може бути порожнім.");
            }

            return Ok("Повідомлення успішно відправлено.");
        }
    }
}