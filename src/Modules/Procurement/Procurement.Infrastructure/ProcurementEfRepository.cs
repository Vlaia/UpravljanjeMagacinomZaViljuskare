using Microsoft.EntityFrameworkCore;
using Procurement.Domain;
using WMS.Infrastructure;

namespace Procurement.Infrastructure;

public class ProcurementEfRepository : IProcurementRepository
{
    private readonly WmsDbContext _db;

    public ProcurementEfRepository(WmsDbContext db)
    {
        _db = db;
    }

    public async Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.PurchaseOrders.Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken ct = default)
        => await _db.PurchaseOrders.Include(o => o.Lines).AsNoTracking().ToListAsync(ct);

    public async Task AddAsync(PurchaseOrder order, CancellationToken ct = default)
    {
        await _db.PurchaseOrders.AddAsync(order, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(PurchaseOrder order, CancellationToken ct = default)
    {
        _db.PurchaseOrders.Update(order);
        await _db.SaveChangesAsync(ct);
    }
}
