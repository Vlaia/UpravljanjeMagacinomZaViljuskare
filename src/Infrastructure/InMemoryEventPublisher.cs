using Microsoft.Extensions.DependencyInjection;
using SharedKernel;

namespace WMS.Infrastructure;

/// <summary>
/// Adapter za port IEventPublisher. Jednostavan in-process event publisher:
/// pronalazi sve registrovane IEventHandler&lt;TEvent&gt; u DI kontejneru i poziva ih.
/// Ovo je mehanizam koji omogucava da Inventory modul emituje dogadjaj, a da
/// Procurement modul (ili bilo koji drugi modul) reaguje, bez direktne zavisnosti medju njima.
/// </summary>
public class InMemoryEventPublisher : IEventPublisher
{
    private readonly IServiceProvider _serviceProvider;

    public InMemoryEventPublisher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task PublishAsync(IDomainEvent domainEvent, CancellationToken ct = default)
    {
        var handlerType = typeof(IEventHandler<>).MakeGenericType(domainEvent.GetType());
        var handlers = _serviceProvider.GetServices(handlerType);

        foreach (var handler in handlers)
        {
            if (handler is null) continue;
            var method = handlerType.GetMethod("HandleAsync")!;
            var task = (Task)method.Invoke(handler, new object[] { domainEvent, ct })!;
            await task;
        }
    }
}
