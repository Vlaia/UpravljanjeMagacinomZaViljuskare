namespace Forklifts.Domain;

public interface IForkliftRepository
{
    Task<Forklift?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Forklift>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Forklift forklift, CancellationToken ct = default);
    Task UpdateAsync(Forklift forklift, CancellationToken ct = default);
}
