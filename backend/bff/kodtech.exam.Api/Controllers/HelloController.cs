using Microsoft.AspNetCore.Mvc;

namespace kodtech.exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { Message = "Hello from kodtech.exam API!" });
}
