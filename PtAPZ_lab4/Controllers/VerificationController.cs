using Microsoft.AspNetCore.Mvc;
using PtAPZ_lab4.Application.DTOs;
using Swashbuckle.AspNetCore.Annotations;

namespace PtAPZ_lab4.Controllers
{
    [ApiController]
    [Route("v1/verification")]
    public class VerificationController : ControllerBase
    {
        [HttpPost("identity")]
        [SwaggerOperation(
            Summary = "Подати документи для верифікації особи",
            Description = "Завантажує документи для верифікації особи користувача."
        )]
        // [Authorize]
        public IActionResult SubmitIdentity([FromBody] VerificationIdentityDto dto)
        {
            return StatusCode(201, new { status = "pending", message = "Документи подано на розгляд." });
        }
    }
}
