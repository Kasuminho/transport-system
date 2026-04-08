using FreightDispatch.Domain.Common;
using FreightDispatch.Domain.Enums;

namespace FreightDispatch.Domain.Entities;

public class Transaction : AuditableSoftDeleteEntity
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid PartyId { get; private set; }
    public PartyType PartyType { get; private set; }
    public Guid? LoadId { get; private set; }
    public TransactionType Type { get; private set; }
    public TransactionCategory Category { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public bool IsSettled { get; private set; }
    public DateTime? SettledAt { get; private set; }

    public static Transaction Create(Guid partyId, PartyType partyType, Guid? loadId, TransactionType type, TransactionCategory category, decimal amount, string description)
        => new() { PartyId = partyId, PartyType = partyType, LoadId = loadId, Type = type, Category = category, Amount = amount, Description = description, CreatedAt = DateTime.UtcNow };

    public static decimal ComputeBalance(IEnumerable<Transaction> transactions)
        => transactions.Sum(t => t.Type == TransactionType.CREDIT ? t.Amount : -t.Amount);
}
