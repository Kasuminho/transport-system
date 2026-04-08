using FreightDispatch.Application.Interfaces;
using FreightDispatch.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreightDispatch.API.Controllers;

[ApiController]
[Route("api/finance")]
[Authorize(Policy = "AllAuthenticated")]
public class FinanceController(IFinancialEngineService service) : ControllerBase
{
    [HttpGet("balance/{partyId:guid}")]
    public async Task<IActionResult> GetBalance(Guid partyId, [FromQuery] PartyType partyType) => Ok(await service.GetCurrentBalanceAsync(partyId, partyType));

    [HttpGet("next-friday/{driverId:guid}")]
    public async Task<IActionResult> GetNextFriday(Guid driverId) => Ok(await service.GetNextFridayPaymentAsync(driverId));
}
