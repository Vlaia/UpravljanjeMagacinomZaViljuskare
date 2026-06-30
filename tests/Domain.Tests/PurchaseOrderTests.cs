using Procurement.Domain;
using Xunit;

namespace Domain.Tests;

public class PurchaseOrderTests
{
    [Fact]
    public void AddLine_IncreasesTotalAmount()
    {
        var order = new PurchaseOrder(Guid.NewGuid());

        order.AddLine(Guid.NewGuid(), quantity: 3, unitPrice: 10m);
        order.AddLine(Guid.NewGuid(), quantity: 2, unitPrice: 5m);

        Assert.Equal(40m, order.TotalAmount); // 3*10 + 2*5
    }

    [Fact]
    public void Confirm_Throws_WhenNoLines()
    {
        var order = new PurchaseOrder(Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() => order.Confirm());
    }

    [Fact]
    public void Confirm_ChangesStatus_WhenHasLines()
    {
        var order = new PurchaseOrder(Guid.NewGuid());
        order.AddLine(Guid.NewGuid(), 1, 10m);

        order.Confirm();

        Assert.Equal(PurchaseOrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public void AddLine_Throws_AfterOrderIsConfirmed()
    {
        var order = new PurchaseOrder(Guid.NewGuid());
        order.AddLine(Guid.NewGuid(), 1, 10m);
        order.Confirm();

        Assert.Throws<InvalidOperationException>(() => order.AddLine(Guid.NewGuid(), 1, 5m));
    }
}
