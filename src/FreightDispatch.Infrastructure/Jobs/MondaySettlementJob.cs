using FreightDispatch.Application.Interfaces;

namespace FreightDispatch.Infrastructure.Jobs;

public class MondaySettlementJob(IFinancialEngineService service)
{
    public Task ExecuteAsync(CancellationToken ct) => service.RunMondaySettlementAsync(ct);
}
