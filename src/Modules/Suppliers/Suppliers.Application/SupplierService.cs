using Suppliers.Domain;
using SharedKernel;

namespace Suppliers.Application;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _repository;

    public SupplierService(ISupplierRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<SupplierDto>> GetAllAsync(CancellationToken ct = default)
    {
        var suppliers = await _repository.GetAllAsync(ct);
        return suppliers.Select(ToDto).ToList();
    }

    public async Task<Result<SupplierDto>> CreateSupplierAsync(string name, string email, int leadTimeDays, CancellationToken ct = default)
    {
        try
        {
            var supplier = new Supplier(name, email, leadTimeDays);
            await _repository.AddAsync(supplier, ct);
            return Result.Success(ToDto(supplier));
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<SupplierDto>(ex.Message);
        }
    }

    public async Task<Result> SetPartPriceAsync(Guid supplierId, Guid partId, decimal price, CancellationToken ct = default)
    {
        var supplier = await _repository.GetByIdAsync(supplierId, ct);
        if (supplier is null) return Result.Failure("Dobavljac nije pronadjen.");

        try
        {
            supplier.SetPartPrice(partId, price);
            await _repository.UpdateAsync(supplier, ct);
            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<SupplierPriceDto?> GetBestOfferAsync(Guid partId, CancellationToken ct = default)
    {
        var suppliers = await _repository.GetBySupplyingPartAsync(partId, ct);
        if (suppliers.Count == 0) return null;

        var best = suppliers
            .Select(s => new { Supplier = s, Price = s.GetPriceFor(partId) })
            .Where(x => x.Price is not null)
            .OrderBy(x => x.Price!.Price)
            .FirstOrDefault();

        if (best is null) return null;

        return new SupplierPriceDto(best.Supplier.Id, best.Supplier.Name, partId, best.Price!.Price, best.Supplier.DeliveryLeadTimeDays);
    }

    private static SupplierDto ToDto(Supplier s) => new(s.Id, s.Name, s.ContactEmail, s.DeliveryLeadTimeDays);
}
