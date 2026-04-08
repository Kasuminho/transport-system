using FluentAssertions;
using FreightDispatch.Domain.Entities;
using Xunit;

namespace FreightDispatch.Domain.Tests;

public class BrokerTests
{
    [Fact]
    public void ExpectedPaymentDate_ShouldSkipWeekend()
    {
        var broker = new Broker("X", 2);
        var friday = new DateTime(2026, 4, 3);
        broker.GetExpectedPaymentDate(friday).Should().Be(new DateTime(2026, 4, 7));
    }
}
