using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreightDispatch.API.Controllers;

[ApiController]
[Route("api/loads")]
[Authorize(Policy = "AllAuthenticated")]
public class LoadsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetLoads() => Ok();
}
