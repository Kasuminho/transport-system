using FluentAssertions;
using FreightDispatch.Domain.Enums;
using FreightDispatch.Domain.Rules;
using Xunit;

namespace FreightDispatch.Domain.Tests;

public class DriverPaymentRuleTests
{
    [Fact] public void DriverOnly_ShouldReceive30Percent() => DriverPaymentRule.GetDriverCommission(1000m, ProfileType.DRIVER_ONLY).Should().Be(300m);
    [Fact] public void OwnerDriver_ShouldReturnNull() => DriverPaymentRule.GetDriverCommission(1000m, ProfileType.OWNER_DRIVER).Should().BeNull();
}
