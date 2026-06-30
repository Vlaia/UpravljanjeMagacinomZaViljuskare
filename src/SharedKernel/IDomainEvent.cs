namespace SharedKernel;

/// <summary>
/// Marker interfejs za sve dogadjaje u sistemu (event mehanizam).
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}
