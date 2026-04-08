using FreightDispatch.Domain.Entities;
using FreightDispatch.Domain.Enums;

namespace FreightDispatch.Application.Interfaces;

public interface ILoadRepository
{
    Task<Load?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task UpdateAsync(Load load, CancellationToken ct = default);
}

public interface ITransactionRepository
{
    Task AddRangeAsync(IEnumerable<Transaction> transactions, CancellationToken ct = default);
    Task<IReadOnlyList<Transaction>> GetByPartyAsync(Guid partyId, PartyType partyType, CancellationToken ct = default);
}

public interface IExpenseRepository
{
    Task<decimal> GetPendingExpensesForLoadAsync(Guid loadId, CancellationToken ct = default);
}

public interface IPartyProfileResolver
{
    Task<ProfileType> GetProfileAsync(Guid partyId, CancellationToken ct = default);
    Task<Guid> GetOwnerIdForLoadAsync(Guid loadId, CancellationToken ct = default);
}

public interface IUnitOfWork
{
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, CancellationToken ct = default);
}

public interface IEmailAdapter
{
    Task SendDriverPaymentSummaryAsync(string toEmail, DTOs.DriverPaymentSummaryDto summary);
    Task SendOwnerFinancialReportAsync(string toEmail, DTOs.OwnerFinancialReportDto report);
    Task SendBrokerCollectionEmailAsync(string toEmail, DTOs.BrokerCollectionDto collection);
}
