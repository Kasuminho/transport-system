using FreightDispatch.Application.Interfaces;
using FreightDispatch.Domain.Entities;
using FreightDispatch.Domain.Enums;
using FreightDispatch.Domain.Exceptions;
using FreightDispatch.Domain.Rules;

namespace FreightDispatch.Application.Services;

public class FinancialEngineService(
    ILoadRepository loadRepository,
    ITransactionRepository transactionRepository,
    IExpenseRepository expenseRepository,
    IPartyProfileResolver profileResolver,
    IUnitOfWork unitOfWork) : IFinancialEngineService
{
    public Task ProcessDirectDriverPaymentAsync(Guid loadId, CancellationToken ct = default)
    {
        return unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var load = await loadRepository.GetByIdAsync(loadId, token) ?? throw new DomainException("Load not found");
            var ownerId = await profileResolver.GetOwnerIdForLoadAsync(loadId, token);
            var feeDebit = Transaction.Create(ownerId, PartyType.OWNER, load.Id, TransactionType.DEBIT, TransactionCategory.DISPATCHER_FEE, load.DispatcherFee, "Direct payment to driver - dispatcher fee charged");
            await transactionRepository.AddRangeAsync([feeDebit], token);
        }, ct);
    }

    public Task ProcessLoadDeliveryAsync(Guid loadId, CancellationToken ct = default)
    {
        return unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var load = await loadRepository.GetByIdAsync(loadId, token) ?? throw new DomainException("Load not found");
            if (load.Status != LoadStatus.DELIVERED)
            {
                throw new DomainException("Load must be DELIVERED to process settlement");
            }

            var ownerId = await profileResolver.GetOwnerIdForLoadAsync(loadId, token);
            var ownerTransactions = new List<Transaction>
            {
                Transaction.Create(ownerId, PartyType.OWNER, load.Id, TransactionType.CREDIT, TransactionCategory.LOAD_CREDIT, load.NetAmount, "Load net credit"),
                Transaction.Create(ownerId, PartyType.OWNER, load.Id, TransactionType.DEBIT, TransactionCategory.DISPATCHER_FEE, load.DispatcherFee, "Dispatcher fee")
            };

            if (load.DriverId.HasValue)
            {
                var profile = await profileResolver.GetProfileAsync(load.DriverId.Value, token);
                var commission = DriverPaymentRule.GetDriverCommission(load.GrossAmount, profile);
                if (commission.HasValue)
                {
                    ownerTransactions.Add(Transaction.Create(ownerId, PartyType.OWNER, load.Id, TransactionType.DEBIT, TransactionCategory.DRIVER_COMMISSION, commission.Value, "Driver commission 30%"));
                    ownerTransactions.Add(Transaction.Create(load.DriverId.Value, PartyType.DRIVER, load.Id, TransactionType.CREDIT, TransactionCategory.DRIVER_COMMISSION, commission.Value, "Driver commission 30%"));
                }
            }

            var pendingExpenses = await expenseRepository.GetPendingExpensesForLoadAsync(loadId, token);
            if (pendingExpenses > 0)
            {
                ownerTransactions.Add(Transaction.Create(ownerId, PartyType.OWNER, load.Id, TransactionType.DEBIT, TransactionCategory.EXPENSE, pendingExpenses, "Pending load expenses"));
            }

            await transactionRepository.AddRangeAsync(ownerTransactions, token);
            await loadRepository.UpdateAsync(load, token);
        }, ct);
    }

    public async Task<decimal> GetCurrentBalanceAsync(Guid partyId, PartyType partyType, CancellationToken ct = default)
    {
        var ledger = await transactionRepository.GetByPartyAsync(partyId, partyType, ct);
        return Transaction.ComputeBalance(ledger);
    }

    public async Task<decimal> GetNegativeBalanceAsync(Guid partyId, PartyType partyType, CancellationToken ct = default)
    {
        var current = await GetCurrentBalanceAsync(partyId, partyType, ct);
        return current < 0 ? current : 0m;
    }

    public Task<decimal> GetNextFridayPaymentAsync(Guid driverId, CancellationToken ct = default) => GetCurrentBalanceAsync(driverId, PartyType.DRIVER, ct);
    public Task RunMondaySettlementAsync(CancellationToken ct = default) => Task.CompletedTask;
    public Task RunWeeklyDriverPaymentsAsync(CancellationToken ct = default) => Task.CompletedTask;
}
