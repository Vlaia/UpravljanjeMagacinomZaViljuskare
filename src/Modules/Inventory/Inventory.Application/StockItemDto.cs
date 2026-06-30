namespace Inventory.Application;

public record StockItemDto(Guid Id, Guid PartId, string Location, int Quantity, int MinimumStockLevel);

public record StockTransactionDto(Guid Id, Guid PartId, string Location, string Type, int Quantity, DateTime OccurredOnUtc, string? Note);
