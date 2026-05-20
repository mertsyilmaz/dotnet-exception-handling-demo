using ExceptionHandling.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ExceptionHandling.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("not-found/{id}")]
    public IActionResult GetNotFound(int id)
    {
        throw new NotFoundException("Product", id);
    }

    [HttpGet("validation-error")]
    public IActionResult GetValidationError()
    {
        var errors = new Dictionary<string, string[]>
        {
            { "email", new[] { "Email is required.", "Email format is invalid." } },
            { "name",  new[] { "Name must be at least 2 characters." } }
        };

        throw new Domain.Exceptions.ValidationException(errors);
    }

    [HttpGet("conflict/{id}")]
    public IActionResult GetConflict(int id)
    {
        throw new ConflictException("Order", id);
    }

    [HttpGet("server-error")]
    public IActionResult GetServerError()
    {
        throw new InvalidOperationException("This is an unhandled exception.");
    }

    [HttpGet("success")]
    public IActionResult GetSuccess()
    {
        return Ok(new { message = "Everything is working correctly." });
    }
}