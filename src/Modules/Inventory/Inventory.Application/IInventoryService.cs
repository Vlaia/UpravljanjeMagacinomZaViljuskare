using SharedKernel;

namespace Inventory.Application;

public interface IInventoryService
{
    Task<IReadOnlyList<StockItemDto>> GetAllStockAsync(CancellationToken ct = default);
    Task<IReadOnlyList<StockItemDto>> GetStockByPartAsync(Guid partId, CancellationToken ct = default);
    Task<Result> ReceiveStockAsync(Guid partId, string location, int quantity, int minimumStockLevel, string? note = null, CancellationToken ct = default);
    Task<Result> IssueStockAsync(Guid partId, string location, int quantity, string? note = null, CancellationToken ct = default);
    Task<IReadOnlyList<StockTransactionDto>> GetHistoryAsync(Guid partId, CancellationToken ct = default);
}
