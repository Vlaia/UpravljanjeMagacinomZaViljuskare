namespace Forklifts.Domain;

/// <summary>Zapis o zameni/upotrebi dela na konkretnom viljuskaru (servisna istorija).</summary>
public class ServiceRecord
{
    public Guid PartId { get; private set; }
    public int QuantityUsed { get; private set; }
    public string Description { get; private set; } = default!;
    public DateTime OccurredOnUtc { get; private set; }

    private ServiceRecord() { }

    public ServiceRecord(Guid partId, int quantityUsed, string description, DateTime occurredOnUtc)
    {
        PartId = partId;
        QuantityUsed = quantityUsed;
        Description = description;
        OccurredOnUtc = occurredOnUtc;
    }
}
