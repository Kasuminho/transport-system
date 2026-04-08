using FreightDispatch.Domain.Enums;

namespace FreightDispatch.Domain.Rules;

public static class DriverPaymentRule
{
    public static decimal? GetDriverCommission(decimal grossAmount, ProfileType profile)
        => profile == ProfileType.DRIVER_ONLY ? Math.Round(grossAmount * 0.30m, 2) : null;
}
