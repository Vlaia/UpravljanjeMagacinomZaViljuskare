namespace Parts.Application;

public record PartDto(
    Guid Id,
    string Code,
    string Name,
    string Manufacturer,
    string CompatibleModels,
    string Unit,
    int MinimumStockLevel);
