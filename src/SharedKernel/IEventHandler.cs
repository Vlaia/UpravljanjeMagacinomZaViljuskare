namespace SharedKernel;

/// <summary>
/// Port koji modul implementira da bi reagovao na dogadjaj iz drugog modula.
/// </summary>
public interface IEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken ct = default);
}
