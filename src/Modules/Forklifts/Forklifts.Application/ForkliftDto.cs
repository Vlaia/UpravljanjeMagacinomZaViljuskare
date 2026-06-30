namespace Forklifts.Application;

public record ServiceRecordDto(Guid PartId, int QuantityUsed, string Description, DateTime OccurredOnUtc);

public record ForkliftDto(Guid Id, string Model, string SerialNumber, DateTime PurchaseDate, IReadOnlyList<ServiceRecordDto> ServiceHistory);
