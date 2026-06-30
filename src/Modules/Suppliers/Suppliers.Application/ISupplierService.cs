using SharedKernel;

namespace Suppliers.Application;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierDto>> GetAllAsync(CancellationToken ct = default);
    Task<Result<SupplierDto>> CreateSupplierAsync(string name, string email, int leadTimeDays, CancellationToken ct = default);
    Task<Result> SetPartPriceAsync(Guid supplierId, Guid partId, decimal price, CancellationToken ct = default);

    /// <summary>Pronalazi najjeftinijeg dobavljaca za dati deo - koristi ga Procurement modul.</summary>
    Task<SupplierPriceDto?> GetBestOfferAsync(Guid partId, CancellationToken ct = default);
}
