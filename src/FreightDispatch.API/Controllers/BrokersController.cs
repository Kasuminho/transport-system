using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreightDispatch.API.Controllers;

[ApiController]
[Route("api/brokers")]
[Authorize(Policy = "OwnerOrAdmin")]
public class BrokersController : ControllerBase
{
    [HttpGet]
    public IActionResult GetBrokers() => Ok();
}
