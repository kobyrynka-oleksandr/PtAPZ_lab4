using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PtAPZ_lab4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        public UsersController()
        {
        }

        [HttpPut("{id}/verify")]
        //[Authorize(Roles = "Admin, Moderator")]
        public IActionResult VerifyLandlord(int id)
        {
            return Ok($"Власника з ID {id} успішно верифіковано.");
        }
    }
}