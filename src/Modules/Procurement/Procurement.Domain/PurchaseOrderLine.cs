namespace Procurement.Domain;

public class PurchaseOrderLine
{
    public Guid PartId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    private PurchaseOrderLine() { }

    public PurchaseOrderLine(Guid partId, int quantity, decimal unitPrice)
    {
        if (quantity <= 0) throw new ArgumentException("Kolicina mora biti pozitivna.");
        if (unitPrice < 0) throw new ArgumentException("Cena ne moze biti negativna.");

        PartId = partId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public decimal Total => Quantity * UnitPrice;
}
