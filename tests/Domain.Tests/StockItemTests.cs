using Inventory.Domain;
using Xunit;

namespace Domain.Tests;

/// <summary>
/// Testira poslovnu logiku StockItem agregata direktno (kompleksnija operacija Issue/Receive),
/// bez repozitorijuma ili event publisher-a.
/// </summary>
public class StockItemTests
{
    [Fact]
    public void Receive_IncreasesQuantity()
    {
        var item = new StockItem(Guid.NewGuid(), "Glavno skladiste", initialQuantity: 5, minimumStockLevel: 2);

        item.Receive(10);

        Assert.Equal(15, item.Quantity);
    }

    [Fact]
    public void Receive_Throws_WhenQuantityIsNotPositive()
    {
        var item = new StockItem(Guid.NewGuid(), "Glavno skladiste", 5, 2);

        Assert.Throws<ArgumentException>(() => item.Receive(0));
    }

    [Fact]
    public void Issue_DecreasesQuantity_AndReturnsFalse_WhenAboveMinimum()
    {
        var item = new StockItem(Guid.NewGuid(), "Glavno skladiste", initialQuantity: 10, minimumStockLevel: 2);

        bool isLow = item.Issue(3);

        Assert.Equal(7, item.Quantity);
        Assert.False(isLow);
    }

    [Fact]
    public void Issue_ReturnsTrue_WhenResultDropsBelowMinimum()
    {
        var item = new StockItem(Guid.NewGuid(), "Glavno skladiste", initialQuantity: 10, minimumStockLevel: 5);

        bool isLow = item.Issue(8); // ostaje 2, ispod minimuma 5

        Assert.Equal(2, item.Quantity);
        Assert.True(isLow);
    }

    [Fact]
    public void Issue_Throws_WhenInsufficientQuantity()
    {
        var item = new StockItem(Guid.NewGuid(), "Glavno skladiste", initialQuantity: 3, minimumStockLevel: 1);

        Assert.Throws<InvalidOperationException>(() => item.Issue(10));
    }
}
