namespace Inventory.Domain;

public interface IInventoryRepository
{
    Task<StockItem?> GetByPartAndLocationAsync(Guid partId, string location, CancellationToken ct = default);
    Task<IReadOnlyList<StockItem>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<StockItem>> GetByPartIdAsync(Guid partId, CancellationToken ct = default);
    Task AddAsync(StockItem item, CancellationToken ct = default);
    Task UpdateAsync(StockItem item, CancellationToken ct = default);

    Task AddTransactionAsync(StockTransaction transaction, CancellationToken ct = default);
    Task<IReadOnlyList<StockTransaction>> GetTransactionsByPartIdAsync(Guid partId, CancellationToken ct = default);
}
