using Microsoft.AspNetCore.Mvc;

namespace Trackr.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DeploymentsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetDeployments()
    {
        return Ok("Hello from deployments");
    }
}