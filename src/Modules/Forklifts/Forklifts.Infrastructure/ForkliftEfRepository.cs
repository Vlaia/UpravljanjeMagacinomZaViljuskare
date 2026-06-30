using Microsoft.EntityFrameworkCore;
using Forklifts.Domain;
using WMS.Infrastructure;

namespace Forklifts.Infrastructure;

public class ForkliftEfRepository : IForkliftRepository
{
    private readonly WmsDbContext _db;

    public ForkliftEfRepository(WmsDbContext db)
    {
        _db = db;
    }

    public async Task<Forklift?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Forklifts.Include(f => f.ServiceHistory).FirstOrDefaultAsync(f => f.Id == id, ct);

    public async Task<IReadOnlyList<Forklift>> GetAllAsync(CancellationToken ct = default)
        => await _db.Forklifts.Include(f => f.ServiceHistory).AsNoTracking().ToListAsync(ct);

    public async Task AddAsync(Forklift forklift, CancellationToken ct = default)
    {
        await _db.Forklifts.AddAsync(forklift, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Forklift forklift, CancellationToken ct = default)
    {
        _db.Forklifts.Update(forklift);
        await _db.SaveChangesAsync(ct);
    }
}
