using SharedKernel;

namespace Inventory.Domain;

/// <summary>
/// Stanje zalihe jednog dela na odredjenoj lokaciji u skladistu.
/// Sadrzi poslovnu logiku za prijem/izdavanje (kompleksnija operacija) i emituje dogadjaj
/// kada zaliha padne ispod minimuma.
/// </summary>
public class StockItem : Entity
{
    public Guid PartId { get; private set; }
    public string Location { get; private set; } = default!;
    public int Quantity { get; private set; }
    public int MinimumStockLevel { get; private set; }

    private StockItem() { }

    public StockItem(Guid partId, string location, int initialQuantity, int minimumStockLevel)
    {
        if (string.IsNullOrWhiteSpace(location)) throw new ArgumentException("Lokacija je obavezna.", nameof(location));
        if (initialQuantity < 0) throw new ArgumentException("Kolicina ne moze biti negativna.");

        PartId = partId;
        Location = location;
        Quantity = initialQuantity;
        MinimumStockLevel = minimumStockLevel;
    }

    /// <summary>Prijem robe na skladiste (povecava zalihu).</summary>
    public void Receive(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Kolicina prijema mora biti pozitivna.");
        Quantity += quantity;
    }

    /// <summary>
    /// Izdavanje dela sa skladista (kompleksnija operacija):
    /// proverava dostupnost, umanjuje zalihu i, ako je nakon izdavanja
    /// zaliha ispod minimuma, oznacava da treba emitovati StockLevelLowEvent
    /// (event se zapravo publishuje iz Application sloja nakon SaveChanges).
    /// </summary>
    public bool Issue(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Kolicina izdavanja mora biti pozitivna.");
        if (quantity > Quantity) throw new InvalidOperationException("Nedovoljna kolicina na zalihi.");

        Quantity -= quantity;
        return Quantity < MinimumStockLevel; // true => treba pokrenuti narudzbinu
    }

    public void UpdateMinimumLevel(int minimumStockLevel)
    {
        if (minimumStockLevel < 0) throw new ArgumentException("Minimalna zaliha ne moze biti negativna.");
        MinimumStockLevel = minimumStockLevel;
    }
}
