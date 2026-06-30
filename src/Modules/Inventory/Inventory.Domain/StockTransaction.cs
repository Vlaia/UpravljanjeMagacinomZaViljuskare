using SharedKernel;

namespace Inventory.Domain;

public enum StockTransactionType { Receipt, Issue }

/// <summary>Istorija prometa po delu (audit trag) - omogucava use case "pregled istorije transakcija".</summary>
public class StockTransaction : Entity
{
    public Guid PartId { get; private set; }
    public string Location { get; private set; } = default!;
    public StockTransactionType Type { get; private set; }
    public int Quantity { get; private set; }
    public DateTime OccurredOnUtc { get; private set; }
    public string? Note { get; private set; }

    private StockTransaction() { }

    public StockTransaction(Guid partId, string location, StockTransactionType type, int quantity, string? note = null)
    {
        PartId = partId;
        Location = location;
        Type = type;
        Quantity = quantity;
        Note = note;
        OccurredOnUtc = DateTime.UtcNow;
    }
}
