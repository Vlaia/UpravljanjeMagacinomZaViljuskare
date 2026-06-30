using SharedKernel;

namespace Inventory.Domain;

/// <summary>
/// Dogadjaj koji Inventory modul emituje kada zaliha dela padne ispod minimuma.
/// Procurement modul se pretplacuje na ovaj dogadjaj i automatski kreira predlog narudzbenice
/// (medju-modularna komunikacija ISKLJUCIVO preko dogadjaja, bez direktne zavisnosti modula).
/// </summary>
public class StockLevelLowEvent : IDomainEvent
{
    public Guid PartId { get; }
    public string Location { get; }
    public int CurrentQuantity { get; }
    public int MinimumStockLevel { get; }
    public DateTime OccurredOnUtc { get; }

    public StockLevelLowEvent(Guid partId, string location, int currentQuantity, int minimumStockLevel)
    {
        PartId = partId;
        Location = location;
        CurrentQuantity = currentQuantity;
        MinimumStockLevel = minimumStockLevel;
        OccurredOnUtc = DateTime.UtcNow;
    }
}
