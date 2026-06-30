using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel;
using WMS.Infrastructure;

using Parts.Domain;
using Parts.Application;
using Parts.Infrastructure;

using Inventory.Domain;
using Inventory.Application;
using Inventory.Infrastructure;

using Suppliers.Domain;
using Suppliers.Application;
using Suppliers.Infrastructure;

using Procurement.Domain;
using Procurement.Application;
using Procurement.Infrastructure;

using Forklifts.Domain;
using Forklifts.Application;
using Forklifts.Infrastructure;

namespace WMS.UI;

/// <summary>
/// Kompozicioni koren (composition root) cele aplikacije.
/// Ovde se sve zavisnosti povezuju preko DI kontejnera - moduli medjusobno
/// ne znaju jedni za druge (osim preko portova/dogadjaja), samo ovaj sloj ih sastavlja.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWmsModules(this IServiceCollection services, IConfiguration configuration)
    {
        var wmsOptions = configuration.GetSection("Wms").Get<WmsOptions>() ?? new WmsOptions();
        services.AddSingleton(wmsOptions);

        services.AddDbContext<WmsDbContext>(options =>
            options.UseSqlite(wmsOptions.ConnectionString));

        // ---- Event mehanizam (port + adapter) ----
        services.AddScoped<IEventPublisher, InMemoryEventPublisher>();

        // ---- Parts modul ----
        if (wmsOptions.RepositoryMode == RepositoryMode.InMemory)
            services.AddSingleton<IPartRepository, InMemoryPartRepository>();
        else
            services.AddScoped<IPartRepository, PartEfRepository>();
        services.AddScoped<IPartService, PartService>();

        // ---- Inventory modul ----
        services.AddScoped<IInventoryRepository, InventoryEfRepository>();
        services.AddScoped<IInventoryService, InventoryService>();

        // ---- Suppliers modul ----
        services.AddScoped<ISupplierRepository, SupplierEfRepository>();
        services.AddScoped<ISupplierService, SupplierService>();

        // ---- Procurement modul ----
        services.AddScoped<IProcurementRepository, ProcurementEfRepository>();
        services.AddScoped<IProcurementService, ProcurementService>();

        // Registracija handlera za StockLevelLowEvent - ovo je "veza" izmedju Inventory i
        // Procurement modula, ali ISKLJUCIVO preko event mehanizma (bez direktne zavisnosti modula).
        services.AddScoped<IEventHandler<StockLevelLowEvent>, LowStockEventHandler>();

        // ---- Forklifts modul ----
        services.AddScoped<IForkliftRepository, ForkliftEfRepository>();
        services.AddScoped<IForkliftService, ForkliftService>();

        return services;
    }
}
