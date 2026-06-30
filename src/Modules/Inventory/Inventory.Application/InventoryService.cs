using Inventory.Domain;
using SharedKernel;

namespace Inventory.Application;

/// <summary>
/// Application sloj Inventory modula. Orkestrira Domain logiku, repozitorijum i
/// publish-uje dogadjaje preko porta IEventPublisher (Hexagonal - ne zna nista o
/// konkretnoj implementaciji publishera niti o tome ko se na njega pretplacuje).
/// </summary>
public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;
    private readonly IEventPublisher _eventPublisher;

    public InventoryService(IInventoryRepository repository, IEventPublisher eventPublisher)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
    }

    public async Task<IReadOnlyList<StockItemDto>> GetAllStockAsync(CancellationToken ct = default)
    {
        var items = await _repository.GetAllAsync(ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<StockItemDto>> GetStockByPartAsync(Guid partId, CancellationToken ct = default)
    {
        var items = await _repository.GetByPartIdAsync(partId, ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<Result> ReceiveStockAsync(Guid partId, string location, int quantity, int minimumStockLevel, string? note = null, CancellationToken ct = default)
    {
        try
        {
            var item = await _repository.GetByPartAndLocationAsync(partId, location, ct);
            if (item is null)
            {
                item = new StockItem(partId, location, 0, minimumStockLevel);
                await _repository.AddAsync(item, ct);
            }

            item.Receive(quantity);
            await _repository.UpdateAsync(item, ct);
            await _repository.AddTransactionAsync(new StockTransaction(partId, location, StockTransactionType.Receipt, quantity, note), ct);

            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Kompleksnija operacija: izdavanje dela. Proverava dostupnost, azurira zalihu,
    /// belezi transakciju, i ako zaliha padne ispod minimuma - emituje StockLevelLowEvent
    /// na koji reaguje Procurement modul (event mehanizam izmedju modula).
    /// </summary>
    public async Task<Result> IssueStockAsync(Guid partId, string location, int quantity, string? note = null, CancellationToken ct = default)
    {
        var item = await _repository.GetByPartAndLocationAsync(partId, location, ct);
        if (item is null)
            return Result.Failure("Ne postoji zaliha za dati deo na toj lokaciji.");

        try
        {
            bool isLow = item.Issue(quantity);
            await _repository.UpdateAsync(item, ct);
            await _repository.AddTransactionAsync(new StockTransaction(partId, location, StockTransactionType.Issue, quantity, note), ct);

            if (isLow)
            {
                await _eventPublisher.PublishAsync(
                    new StockLevelLowEvent(partId, location, item.Quantity, item.MinimumStockLevel), ct);
            }

            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<IReadOnlyList<StockTransactionDto>> GetHistoryAsync(Guid partId, CancellationToken ct = default)
    {
        var transactions = await _repository.GetTransactionsByPartIdAsync(partId, ct);
        return transactions
            .OrderByDescending(t => t.OccurredOnUtc)
            .Select(t => new StockTransactionDto(t.Id, t.PartId, t.Location, t.Type.ToString(), t.Quantity, t.OccurredOnUtc, t.Note))
            .ToList();
    }

    private static StockItemDto ToDto(StockItem s) => new(s.Id, s.PartId, s.Location, s.Quantity, s.MinimumStockLevel);
}
