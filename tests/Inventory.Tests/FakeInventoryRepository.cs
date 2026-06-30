using Inventory.Domain;

namespace Inventory.Tests;

/// <summary>
/// Fake (in-memory) implementacija IInventoryRepository - koristi se za testiranje
/// Application sloja bez zavisnosti od infrastrukture (baze podataka).
/// </summary>
public class FakeInventoryRepository : IInventoryRepository
{
    private readonly List<StockItem> _items = new();
    private readonly List<StockTransaction> _transactions = new();

    public Task<StockItem?> GetByPartAndLocationAsync(Guid partId, string location, CancellationToken ct = default)
        => Task.FromResult(_items.FirstOrDefault(i => i.PartId == partId && i.Location == location));

    public Task<IReadOnlyList<StockItem>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<StockItem>)_items.ToList());

    public Task<IReadOnlyList<StockItem>> GetByPartIdAsync(Guid partId, CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<StockItem>)_items.Where(i => i.PartId == partId).ToList());

    public Task AddAsync(StockItem item, CancellationToken ct = default)
    {
        _items.Add(item);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(StockItem item, CancellationToken ct = default) => Task.CompletedTask;

    public Task AddTransactionAsync(StockTransaction transaction, CancellationToken ct = default)
    {
        _transactions.Add(transaction);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<StockTransaction>> GetTransactionsByPartIdAsync(Guid partId, CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<StockTransaction>)_transactions.Where(t => t.PartId == partId).ToList());
}
