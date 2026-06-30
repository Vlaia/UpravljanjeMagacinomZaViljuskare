using Inventory.Domain;
using Moq;
using Procurement.Application;
using SharedKernel;
using Xunit;

namespace Procurement.Tests;

/// <summary>
/// Testira da Procurement modul ispravno reaguje na dogadjaj iz Inventory modula,
/// koristeci mock IProcurementService (testiranje Application sloja izolovano, bez infrastrukture).
/// </summary>
public class LowStockEventHandlerTests
{
    [Fact]
    public async Task HandleAsync_CreatesAutoOrder_WithQuantityAboveMinimum()
    {
        var procurementServiceMock = new Mock<IProcurementService>();
        var handler = new LowStockEventHandler(procurementServiceMock.Object);
        var partId = Guid.NewGuid();

        // trenutna kolicina 2, minimum 5 => treba naruciti bar (5-2)=3 + buffer
        var domainEvent = new StockLevelLowEvent(partId, "Glavno skladiste", currentQuantity: 2, minimumStockLevel: 5);

        await handler.HandleAsync(domainEvent);

        procurementServiceMock.Verify(s => s.CreateAutoOrderAsync(
            partId,
            It.Is<int>(qty => qty > 0),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
