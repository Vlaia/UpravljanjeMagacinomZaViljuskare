using Inventory.Domain;
using SharedKernel;

namespace Procurement.Application;

/// <summary>
/// EVENT MEHANIZAM: Procurement modul reaguje na StockLevelLowEvent koji emituje Inventory modul.
/// Ovo je "druga strana" dogadjaja iz zahteva: "bar jedan dogadjaj + reakcija drugog modula na taj dogadjaj".
/// Modul ne zavisi direktno od Inventory.Application, samo od Inventory.Domain (event tipa) - 
/// komunikacija je odvojena (decoupled) preko IEventPublisher/IEventHandler portova.
/// </summary>
public class LowStockEventHandler : IEventHandler<StockLevelLowEvent>
{
    private readonly IProcurementService _procurementService;

    // Kolicina koju automatski naručujemo da bismo se vratili iznad minimuma + "bezbednosna" rezerva.
    private const int ReorderBuffer = 10;

    public LowStockEventHandler(IProcurementService procurementService)
    {
        _procurementService = procurementService;
    }

    public async Task HandleAsync(StockLevelLowEvent domainEvent, CancellationToken ct = default)
    {
        int suggestedQuantity = (domainEvent.MinimumStockLevel - domainEvent.CurrentQuantity) + ReorderBuffer;
        if (suggestedQuantity <= 0) suggestedQuantity = ReorderBuffer;

        await _procurementService.CreateAutoOrderAsync(domainEvent.PartId, suggestedQuantity, ct);
    }
}
