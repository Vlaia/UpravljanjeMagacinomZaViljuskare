using Microsoft.EntityFrameworkCore;
using Suppliers.Domain;
using WMS.Infrastructure;

namespace Suppliers.Infrastructure;

public class SupplierEfRepository : ISupplierRepository
{
    private readonly WmsDbContext _db;

    public SupplierEfRepository(WmsDbContext db)
    {
        _db = db;
    }

    public async Task<Supplier?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Suppliers.Include(s => s.PartPrices).FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IReadOnlyList<Supplier>> GetAllAsync(CancellationToken ct = default)
        => await _db.Suppliers.Include(s => s.PartPrices).AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<Supplier>> GetBySupplyingPartAsync(Guid partId, CancellationToken ct = default)
        => await _db.Suppliers
            .Include(s => s.PartPrices)
            .AsNoTracking()
            .Where(s => s.PartPrices.Any(p => p.PartId == partId))
            .ToListAsync(ct);

    public async Task AddAsync(Supplier supplier, CancellationToken ct = default)
    {
        await _db.Suppliers.AddAsync(supplier, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Supplier supplier, CancellationToken ct = default)
    {
        _db.Suppliers.Update(supplier);
        await _db.SaveChangesAsync(ct);
    }
}
