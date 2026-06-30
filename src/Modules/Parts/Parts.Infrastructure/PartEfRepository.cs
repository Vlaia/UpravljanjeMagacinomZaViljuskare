using Microsoft.EntityFrameworkCore;
using Parts.Domain;
using WMS.Infrastructure;

namespace Parts.Infrastructure;

/// <summary>
/// "Prava" (perzistentna) implementacija porta IPartRepository, preko EF Core / SQLite.
/// Adapter u Hexagonal arhitekturi.
/// </summary>
public class PartEfRepository : IPartRepository
{
    private readonly WmsDbContext _db;

    public PartEfRepository(WmsDbContext db)
    {
        _db = db;
    }

    public async Task<Part?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Parts.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Part?> GetByCodeAsync(string code, CancellationToken ct = default)
        => await _db.Parts.FirstOrDefaultAsync(p => p.Code == code, ct);

    public async Task<IReadOnlyList<Part>> GetAllAsync(CancellationToken ct = default)
        => await _db.Parts.AsNoTracking().ToListAsync(ct);

    public async Task AddAsync(Part part, CancellationToken ct = default)
    {
        await _db.Parts.AddAsync(part, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Part part, CancellationToken ct = default)
    {
        _db.Parts.Update(part);
        await _db.SaveChangesAsync(ct);
    }
}
