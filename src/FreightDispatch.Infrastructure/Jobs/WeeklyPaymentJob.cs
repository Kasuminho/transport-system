using FreightDispatch.Application.Interfaces;

namespace FreightDispatch.Infrastructure.Jobs;

public class WeeklyPaymentJob(IFinancialEngineService service)
{
    public Task ExecuteAsync(CancellationToken ct) => service.RunWeeklyDriverPaymentsAsync(ct);
}
