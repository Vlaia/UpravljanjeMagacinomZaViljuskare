using System.Collections.Concurrent;
using Parts.Domain;

namespace Parts.Infrastructure;

/// <summary>
/// Alternativna implementacija porta IPartRepository - drzi podatke u memoriji.
/// Korisna za testiranje Application sloja bez infrastrukture (baze podataka)
/// i kao primer zamenljive implementacije (DI bira koja se koristi, vidi ServiceCollectionExtensions).
/// </summary>
public class InMemoryPartRepository : IPartRepository
{
    private readonly ConcurrentDictionary<Guid, Part> _store = new();

    public Task<Part?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(_store.GetValueOrDefault(id));

    public Task<Part?> GetByCodeAsync(string code, CancellationToken ct = default)
        => Task.FromResult(_store.Values.FirstOrDefault(p => p.Code == code));

    public Task<IReadOnlyList<Part>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<Part>)_store.Values.ToList());

    public Task AddAsync(Part part, CancellationToken ct = default)
    {
        _store[part.Id] = part;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Part part, CancellationToken ct = default)
    {
        _store[part.Id] = part;
        return Task.CompletedTask;
    }
}
