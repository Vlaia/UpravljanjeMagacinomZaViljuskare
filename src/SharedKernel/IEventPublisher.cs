namespace SharedKernel;

/// <summary>
/// Port (interfejs) za objavljivanje dogadjaja izmedju modula.
/// Implementacija zivi u Infrastructure sloju (Hexagonal arhitektura - adapter).
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync(IDomainEvent domainEvent, CancellationToken ct = default);
}
