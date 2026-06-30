using Procurement.Application;
using Suppliers.Application;
using Moq;
using Xunit;

namespace Procurement.Tests;

public class ProcurementServiceTests
{
    [Fact]
    public async Task CreateManualOrderAsync_Succeeds_WithValidLines()
    {
        var repo = new FakeProcurementRepository();
        var supplierServiceMock = new Mock<ISupplierService>();
        var service = new ProcurementService(repo, supplierServiceMock.Object);

        var lines = new List<PurchaseOrderLineDto> { new(Guid.NewGuid(), 5, 10.5m) };
        var result = await service.CreateManualOrderAsync(Guid.NewGuid(), lines);

        Assert.True(result.IsSuccess);
        Assert.Equal(52.5m, result.Value!.TotalAmount);
    }

    [Fact]
    public async Task CreateAutoOrderAsync_Fails_WhenNoSupplierHasPrice()
    {
        var repo = new FakeProcurementRepository();
        var supplierServiceMock = new Mock<ISupplierService>();
        supplierServiceMock
            .Setup(s => s.GetBestOfferAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SupplierPriceDto?)null);

        var service = new ProcurementService(repo, supplierServiceMock.Object);
        var result = await service.CreateAutoOrderAsync(Guid.NewGuid(), 10);

        Assert.False(result.IsSuccess);
    }
}
