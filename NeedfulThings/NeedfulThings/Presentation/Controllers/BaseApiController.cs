using BookStore.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BookStore.Presentation.Controllers
{
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        protected IActionResult HandleException(Exception ex)
        {
            if (ex is NotFoundException)
                return NotFound(new { status = 404, message = ex.Message });
            else if (ex is ConflictException)
                return BadRequest(new { status = 409, message = ex.Message });
            else if (ex is ValidationException)
                return Conflict(new { status = 400, message = ex.Message });
            else if (ex is DbUpdateException)
                return StatusCode(500, new { status = 500, message = "Database update error." });
            throw ex;
        }


    }
}
