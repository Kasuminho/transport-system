using FreightDispatch.Application.Interfaces;
using FreightDispatch.Infrastructure.Persistence;

namespace FreightDispatch.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, CancellationToken ct = default)
    {
        await using var tx = await dbContext.Database.BeginTransactionAsync(ct);
        await action(ct);
        await dbContext.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
}
