using Parts.Domain;
using SharedKernel;

namespace Parts.Application;

public class PartService : IPartService
{
    private readonly IPartRepository _repository;

    public PartService(IPartRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<PartDto>> GetAllPartsAsync(CancellationToken ct = default)
    {
        var parts = await _repository.GetAllAsync(ct);
        return parts.Select(ToDto).ToList();
    }

    public async Task<Result<PartDto>> CreatePartAsync(string code, string name, string manufacturer, string compatibleModels, string unit, int minimumStockLevel, CancellationToken ct = default)
    {
        var existing = await _repository.GetByCodeAsync(code, ct);
        if (existing is not null)
            return Result.Failure<PartDto>($"Deo sa sifrom '{code}' vec postoji.");

        try
        {
            var part = new Part(code, name, manufacturer, compatibleModels, unit, minimumStockLevel);
            await _repository.AddAsync(part, ct);
            return Result.Success(ToDto(part));
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<PartDto>(ex.Message);
        }
    }

    public async Task<Result> UpdatePartAsync(Guid id, string name, string manufacturer, string compatibleModels, int minimumStockLevel, CancellationToken ct = default)
    {
        var part = await _repository.GetByIdAsync(id, ct);
        if (part is null)
            return Result.Failure("Deo nije pronadjen.");

        try
        {
            part.UpdateDetails(name, manufacturer, compatibleModels, minimumStockLevel);
            await _repository.UpdateAsync(part, ct);
            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    private static PartDto ToDto(Part p) => new(p.Id, p.Code, p.Name, p.Manufacturer, p.CompatibleModels, p.Unit, p.MinimumStockLevel);
}
