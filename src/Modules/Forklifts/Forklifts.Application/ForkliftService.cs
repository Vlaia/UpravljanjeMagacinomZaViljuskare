using Forklifts.Domain;
using SharedKernel;

namespace Forklifts.Application;

public class ForkliftService : IForkliftService
{
    private readonly IForkliftRepository _repository;

    public ForkliftService(IForkliftRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ForkliftDto>> GetAllAsync(CancellationToken ct = default)
    {
        var forklifts = await _repository.GetAllAsync(ct);
        return forklifts.Select(ToDto).ToList();
    }

    public async Task<Result<ForkliftDto>> RegisterForkliftAsync(string model, string serialNumber, DateTime purchaseDate, CancellationToken ct = default)
    {
        try
        {
            var forklift = new Forklift(model, serialNumber, purchaseDate);
            await _repository.AddAsync(forklift, ct);
            return Result.Success(ToDto(forklift));
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<ForkliftDto>(ex.Message);
        }
    }

    public async Task<Result> LogServiceEventAsync(Guid forkliftId, Guid partId, int quantityUsed, string description, CancellationToken ct = default)
    {
        var forklift = await _repository.GetByIdAsync(forkliftId, ct);
        if (forklift is null) return Result.Failure("Viljuskar nije pronadjen.");

        forklift.LogServiceEvent(partId, quantityUsed, description);
        await _repository.UpdateAsync(forklift, ct);
        return Result.Success();
    }

    private static ForkliftDto ToDto(Forklift f) => new(
        f.Id, f.Model, f.SerialNumber, f.PurchaseDate,
        f.ServiceHistory.Select(s => new ServiceRecordDto(s.PartId, s.QuantityUsed, s.Description, s.OccurredOnUtc)).ToList());
}
