using FluentAssertions;
using FreightDispatch.Application.Interfaces;
using FreightDispatch.Application.Services;
using FreightDispatch.Domain.Entities;
using FreightDispatch.Domain.Enums;
using Moq;
using Xunit;

namespace FreightDispatch.Application.Tests;

public class FinancialEngineServiceTests
{
    [Fact]
    public async Task ProcessLoadDelivery_ShouldCreateExpectedTransactions()
    {
        var load = Load.Create("L-1", 1000m, BusinessModelType.RECIFE, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        load.MarkDelivered();
        var loadRepo = new Mock<ILoadRepository>();
        var txRepo = new Mock<ITransactionRepository>();
        var expenseRepo = new Mock<IExpenseRepository>();
        var resolver = new Mock<IPartyProfileResolver>();
        var uow = new Mock<IUnitOfWork>();
        loadRepo.Setup(x => x.GetByIdAsync(load.Id, It.IsAny<CancellationToken>())).ReturnsAsync(load);
        resolver.Setup(x => x.GetOwnerIdForLoadAsync(load.Id, It.IsAny<CancellationToken>())).ReturnsAsync(Guid.NewGuid());
        resolver.Setup(x => x.GetProfileAsync(load.DriverId!.Value, It.IsAny<CancellationToken>())).ReturnsAsync(ProfileType.DRIVER_ONLY);
        expenseRepo.Setup(x => x.GetPendingExpensesForLoadAsync(load.Id, It.IsAny<CancellationToken>())).ReturnsAsync(50m);
        uow.Setup(x => x.ExecuteInTransactionAsync(It.IsAny<Func<CancellationToken, Task>>(), It.IsAny<CancellationToken>()))
            .Returns<Func<CancellationToken, Task>, CancellationToken>((fn, ct) => fn(ct));

        var sut = new FinancialEngineService(loadRepo.Object, txRepo.Object, expenseRepo.Object, resolver.Object, uow.Object);
        await sut.ProcessLoadDeliveryAsync(load.Id);

        txRepo.Verify(x => x.AddRangeAsync(It.Is<IEnumerable<Transaction>>(t => t.Count() == 5), It.IsAny<CancellationToken>()), Times.Once);
    }
}
