using SharedKernel;

namespace Suppliers.Domain;

/// <summary>Dobavljac delova za viljuskare.</summary>
public class Supplier : Entity
{
    public string Name { get; private set; } = default!;
    public string ContactEmail { get; private set; } = default!;
    public int DeliveryLeadTimeDays { get; private set; }

    private readonly List<SupplierPartPrice> _partPrices = new();
    public IReadOnlyCollection<SupplierPartPrice> PartPrices => _partPrices.AsReadOnly();

    private Supplier() { }

    public Supplier(string name, string contactEmail, int deliveryLeadTimeDays)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Naziv dobavljaca je obavezan.", nameof(name));
        Name = name;
        ContactEmail = contactEmail;
        DeliveryLeadTimeDays = deliveryLeadTimeDays;
    }

    public void SetPartPrice(Guid partId, decimal price)
    {
        if (price < 0) throw new ArgumentException("Cena ne moze biti negativna.");
        var existing = _partPrices.FirstOrDefault(p => p.PartId == partId);
        if (existing is not null)
            _partPrices.Remove(existing);

        _partPrices.Add(new SupplierPartPrice(partId, price));
    }

    public SupplierPartPrice? GetPriceFor(Guid partId) => _partPrices.FirstOrDefault(p => p.PartId == partId);
}
