using SharedKernel;

namespace Procurement.Application;

public interface IProcurementService
{
    Task<IReadOnlyList<PurchaseOrderDto>> GetAllAsync(CancellationToken ct = default);
    Task<Result<PurchaseOrderDto>> CreateManualOrderAsync(Guid supplierId, List<PurchaseOrderLineDto> lines, CancellationToken ct = default);
    Task<Result> ConfirmOrderAsync(Guid orderId, CancellationToken ct = default);

    /// <summary>
    /// Kreira automatski predlog narudzbenice za dati deo - poziva ga LowStockEventHandler
    /// kada Inventory modul emituje StockLevelLowEvent.
    /// </summary>
    Task<Result<PurchaseOrderDto>> CreateAutoOrderAsync(Guid partId, int suggestedQuantity, CancellationToken ct = default);
}
