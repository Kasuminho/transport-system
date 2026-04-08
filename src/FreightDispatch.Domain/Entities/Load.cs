using FreightDispatch.Domain.Common;
using FreightDispatch.Domain.Enums;
using FreightDispatch.Domain.Rules;

namespace FreightDispatch.Domain.Entities;

public class Load : AuditableSoftDeleteEntity
{
    public Guid Id { get; private set; }
    public string LoadNumber { get; private set; } = string.Empty;
    public decimal GrossAmount { get; private set; }
    public decimal DispatcherFee { get; private set; }
    public decimal NetAmount { get; private set; }
    public BusinessModelType BusinessModel { get; private set; }
    public LoadStatus Status { get; private set; }
    public string? CsvRawStatus { get; private set; }
    public DateTime? Deadline { get; private set; }
    public Guid? DriverId { get; private set; }
    public Guid? TruckId { get; private set; }
    public Guid? BrokerId { get; private set; }
    public PaymentDirection? PaymentDirection { get; private set; }
    public bool IsPaidDirectToDriver { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public DateTime? ReceivedByCompanyAt { get; private set; }

    public static Load Create(string loadNumber, decimal grossAmount, BusinessModelType model, Guid? driverId, Guid? truckId, Guid? brokerId)
    {
        var fee = DispatcherFeeRule.Calculate(grossAmount, model);
        return new Load
        {
            Id = Guid.NewGuid(),
            LoadNumber = loadNumber,
            GrossAmount = grossAmount,
            DispatcherFee = fee,
            NetAmount = grossAmount - fee,
            BusinessModel = model,
            Status = LoadStatus.EN_ROUTE,
            DriverId = driverId,
            TruckId = truckId,
            BrokerId = brokerId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void MarkDelivered()
    {
        Status = LoadStatus.DELIVERED;
        DeliveredAt = DateTime.UtcNow;
    }
}
