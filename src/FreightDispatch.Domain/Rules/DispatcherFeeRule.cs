using FreightDispatch.Domain.Enums;
using FreightDispatch.Domain.Exceptions;

namespace FreightDispatch.Domain.Rules;

public static class DispatcherFeeRule
{
    public static decimal Calculate(decimal grossAmount, BusinessModelType model)
        => model switch
        {
            BusinessModelType.RECIFE => Math.Round(grossAmount * 0.10m, 2),
            BusinessModelType.SLV => Math.Round(grossAmount * 0.11m, 2),
            _ => throw new DomainException($"Modelo de negócio inválido: {model}")
        };
}
