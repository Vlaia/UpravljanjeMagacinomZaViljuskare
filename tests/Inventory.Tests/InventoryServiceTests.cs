using Inventory.Application;
using Inventory.Domain;
using Moq;
using SharedKernel;
using Xunit;

namespace Inventory.Tests;

public class InventoryServiceTests
{
    private static (InventoryService service, FakeInventoryRepository repo, Mock<IEventPublisher> publisher) CreateSut()
    {
        var repo = new FakeInventoryRepository();
        var publisher = new Mock<IEventPublisher>();
        var service = new InventoryService(repo, publisher.Object);
        return (service, repo, publisher);
    }

    [Fact]
    public async Task ReceiveStockAsync_CreatesNewStockItem_WhenNoneExists()
    {
        var (service, _, _) = CreateSut();
        var partId = Guid.NewGuid();

        var result = await service.ReceiveStockAsync(partId, "Glavno skladiste", 10, minimumStockLevel: 5);

        Assert.True(result.IsSuccess);
        var stock = await service.GetStockByPartAsync(partId);
        Assert.Single(stock);
        Assert.Equal(10, stock[0].Quantity);
    }

    [Fact]
    public async Task ReceiveStockAsync_IncreasesQuantity_WhenItemAlreadyExists()
    {
        var (service, _, _) = CreateSut();
        var partId = Guid.NewGuid();
        await service.ReceiveStockAsync(partId, "Glavno skladiste", 10, 5);

        await service.ReceiveStockAsync(partId, "Glavno skladiste", 5, 5);

        var stock = await service.GetStockByPartAsync(partId);
        Assert.Equal(15, stock[0].Quantity);
    }

    [Fact]
    public async Task IssueStockAsync_DecreasesQuantity_WhenEnoughStock()
    {
        var (service, _, _) = CreateSut();
        var partId = Guid.NewGuid();
        await service.ReceiveStockAsync(partId, "Glavno skladiste", 10, 5);

        var result = await service.IssueStockAsync(partId, "Glavno skladiste", 4);

        Assert.True(result.IsSuccess);
        var stock = await service.GetStockByPartAsync(partId);
        Assert.Equal(6, stock[0].Quantity);
    }

    [Fact]
    public async Task IssueStockAsync_FailsGracefully_WhenInsufficientStock()
    {
        var (service, _, _) = CreateSut();
        var partId = Guid.NewGuid();
        await service.ReceiveStockAsync(partId, "Glavno skladiste", 5, 2);

        var result = await service.IssueStockAsync(partId, "Glavno skladiste", 10);

        Assert.False(result.IsSuccess);
        Assert.Equal("Nedovoljna kolicina na zalihi.", result.Error);
    }

    [Fact]
    public async Task IssueStockAsync_PublishesStockLevelLowEvent_WhenQuantityDropsBelowMinimum()
    {
        var (service, _, publisher) = CreateSut();
        var partId = Guid.NewGuid();
        await service.ReceiveStockAsync(partId, "Glavno skladiste", 10, minimumStockLevel: 5);

        // 10 - 8 = 2, sto je ispod minimuma od 5 => event mora biti emitovan
        await service.IssueStockAsync(partId, "Glavno skladiste", 8);

        publisher.Verify(p => p.PublishAsync(It.IsAny<StockLevelLowEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task IssueStockAsync_DoesNotPublishEvent_WhenQuantityStaysAboveMinimum()
    {
        var (service, _, publisher) = CreateSut();
        var partId = Guid.NewGuid();
        await service.ReceiveStockAsync(partId, "Glavno skladiste", 10, minimumStockLevel: 2);

        await service.IssueStockAsync(partId, "Glavno skladiste", 3); // ostaje 7, iznad minimuma 2

        publisher.Verify(p => p.PublishAsync(It.IsAny<StockLevelLowEvent>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
