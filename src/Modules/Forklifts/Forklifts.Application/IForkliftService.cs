using SharedKernel;

namespace Forklifts.Application;

public interface IForkliftService
{
    Task<IReadOnlyList<ForkliftDto>> GetAllAsync(CancellationToken ct = default);
    Task<Result<ForkliftDto>> RegisterForkliftAsync(string model, string serialNumber, DateTime purchaseDate, CancellationToken ct = default);
    Task<Result> LogServiceEventAsync(Guid forkliftId, Guid partId, int quantityUsed, string description, CancellationToken ct = default);
}
