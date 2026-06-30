namespace Suppliers.Domain;

/// <summary>Cena dela kod konkretnog dobavljaca (value object u okviru Supplier agregata).</summary>
public class SupplierPartPrice
{
    public Guid PartId { get; private set; }
    public decimal Price { get; private set; }

    private SupplierPartPrice() { }

    public SupplierPartPrice(Guid partId, decimal price)
    {
        PartId = partId;
        Price = price;
    }
}
