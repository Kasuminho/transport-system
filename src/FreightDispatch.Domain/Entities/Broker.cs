using FreightDispatch.Domain.Common;

namespace FreightDispatch.Domain.Entities;

public class Broker : AuditableSoftDeleteEntity
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public int PaymentTermBusinessDays { get; private set; }
    public string? Notes { get; private set; }

    public Broker() { }

    public Broker(string name, int paymentTermBusinessDays)
    {
        Name = name;
        PaymentTermBusinessDays = paymentTermBusinessDays;
    }

    public DateTime GetExpectedPaymentDate(DateTime deliveryDate)
    {
        var date = deliveryDate;
        var daysAdded = 0;
        while (daysAdded < PaymentTermBusinessDays)
        {
            date = date.AddDays(1);
            if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                daysAdded++;
        }
        return date;
    }

    public bool IsOverdue(DateTime deliveryDate)
        => DateTime.UtcNow.Date > GetExpectedPaymentDate(deliveryDate).Date;
}
