using FreightDispatch.Domain.Enums;

namespace FreightDispatch.Application.Interfaces;

public interface IFinancialEngineService
{
    Task ProcessLoadDeliveryAsync(Guid loadId, CancellationToken ct = default);
    Task ProcessDirectDriverPaymentAsync(Guid loadId, CancellationToken ct = default);
    Task<decimal> GetCurrentBalanceAsync(Guid partyId, PartyType partyType, CancellationToken ct = default);
    Task<decimal> GetNegativeBalanceAsync(Guid partyId, PartyType partyType, CancellationToken ct = default);
    Task<decimal> GetNextFridayPaymentAsync(Guid driverId, CancellationToken ct = default);
    Task RunMondaySettlementAsync(CancellationToken ct = default);
    Task RunWeeklyDriverPaymentsAsync(CancellationToken ct = default);
}
