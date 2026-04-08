using FluentAssertions;
using FreightDispatch.Domain.Enums;
using FreightDispatch.Domain.Rules;
using Xunit;

namespace FreightDispatch.Domain.Tests;

public class DispatcherFeeRuleTests
{
    [Fact] public void Recife_ShouldBe10Percent() => DispatcherFeeRule.Calculate(1000m, BusinessModelType.RECIFE).Should().Be(100m);
    [Fact] public void Slv_ShouldBe11Percent() => DispatcherFeeRule.Calculate(1000m, BusinessModelType.SLV).Should().Be(110m);
    [Fact] public void Zero_ShouldReturnZero() => DispatcherFeeRule.Calculate(0m, BusinessModelType.RECIFE).Should().Be(0m);
    [Fact] public void NegativeInput_ShouldKeepRule() => DispatcherFeeRule.Calculate(-100m, BusinessModelType.RECIFE).Should().Be(-10m);
}
