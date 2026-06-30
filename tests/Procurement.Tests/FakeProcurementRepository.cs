using Procurement.Domain;

namespace Procurement.Tests;

public class FakeProcurementRepository : IProcurementRepository
{
    private readonly Dictionary<Guid, PurchaseOrder> _orders = new();

    public Task<PurchaseOrder?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(_orders.GetValueOrDefault(id));

    public Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<PurchaseOrder>)_orders.Values.ToList());

    public Task AddAsync(PurchaseOrder order, CancellationToken ct = default)
    {
        _orders[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(PurchaseOrder order, CancellationToken ct = default)
    {
        _orders[order.Id] = order;
        return Task.CompletedTask;
    }
}
