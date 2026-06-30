namespace Suppliers.Application;

public record SupplierDto(Guid Id, string Name, string ContactEmail, int DeliveryLeadTimeDays);

public record SupplierPriceDto(Guid SupplierId, string SupplierName, Guid PartId, decimal Price, int DeliveryLeadTimeDays);
