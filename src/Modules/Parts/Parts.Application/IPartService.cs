using SharedKernel;

namespace Parts.Application;

public interface IPartService
{
    Task<IReadOnlyList<PartDto>> GetAllPartsAsync(CancellationToken ct = default);
    Task<Result<PartDto>> CreatePartAsync(string code, string name, string manufacturer, string compatibleModels, string unit, int minimumStockLevel, CancellationToken ct = default);
    Task<Result> UpdatePartAsync(Guid id, string name, string manufacturer, string compatibleModels, int minimumStockLevel, CancellationToken ct = default);
}
