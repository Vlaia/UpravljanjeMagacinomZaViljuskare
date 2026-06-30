using Microsoft.EntityFrameworkCore;
using Inventory.Domain;
using WMS.Infrastructure;

namespace Inventory.Infrastructure;

public class InventoryEfRepository : IInventoryRepository
{
    private readonly WmsDbContext _db;

    public InventoryEfRepository(WmsDbContext db)
    {
        _db = db;
    }

    public async Task<StockItem?> GetByPartAndLocationAsync(Guid partId, string location, CancellationToken ct = default)
        => await _db.StockItems.FirstOrDefaultAsync(s => s.PartId == partId && s.Location == location, ct);

    public async Task<IReadOnlyList<StockItem>> GetAllAsync(CancellationToken ct = default)
        => await _db.StockItems.AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<StockItem>> GetByPartIdAsync(Guid partId, CancellationToken ct = default)
        => await _db.StockItems.AsNoTracking().Where(s => s.PartId == partId).ToListAsync(ct);

    public async Task AddAsync(StockItem item, CancellationToken ct = default)
    {
        await _db.StockItems.AddAsync(item, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(StockItem item, CancellationToken ct = default)
    {
        _db.StockItems.Update(item);
        await _db.SaveChangesAsync(ct);
    }

    public async Task AddTransactionAsync(StockTransaction transaction, CancellationToken ct = default)
    {
        await _db.StockTransactions.AddAsync(transaction, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<StockTransaction>> GetTransactionsByPartIdAsync(Guid partId, CancellationToken ct = default)
        => await _db.StockTransactions.AsNoTracking().Where(t => t.PartId == partId).ToListAsync(ct);
}
