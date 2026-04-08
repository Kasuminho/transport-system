using FluentAssertions;
using FreightDispatch.Domain.Entities;
using FreightDispatch.Domain.Enums;
using Xunit;

namespace FreightDispatch.Domain.Tests;

public class TransactionTests
{
    [Fact]
    public void ComputeBalance_ShouldSupportCreditDebitAndNegative()
    {
        var txs = new[]
        {
            Transaction.Create(Guid.NewGuid(), PartyType.DRIVER, null, TransactionType.CREDIT, TransactionCategory.LOAD_CREDIT, 100m, "credit"),
            Transaction.Create(Guid.NewGuid(), PartyType.DRIVER, null, TransactionType.DEBIT, TransactionCategory.EXPENSE, 40m, "debit"),
            Transaction.Create(Guid.NewGuid(), PartyType.DRIVER, null, TransactionType.DEBIT, TransactionCategory.EXPENSE, 90m, "debit")
        };

        Transaction.ComputeBalance(txs).Should().Be(-30m);
    }
}
