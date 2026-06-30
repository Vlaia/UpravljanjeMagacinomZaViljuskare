using SharedKernel;

namespace Forklifts.Domain;

/// <summary>Viljuskar registrovan u sistemu - povezan sa delovima preko kompatibilnosti i servisne istorije.</summary>
public class Forklift : Entity
{
    public string Model { get; private set; } = default!;
    public string SerialNumber { get; private set; } = default!;
    public DateTime PurchaseDate { get; private set; }

    private readonly List<ServiceRecord> _serviceHistory = new();
    public IReadOnlyCollection<ServiceRecord> ServiceHistory => _serviceHistory.AsReadOnly();

    private Forklift() { }

    public Forklift(string model, string serialNumber, DateTime purchaseDate)
    {
        if (string.IsNullOrWhiteSpace(model)) throw new ArgumentException("Model je obavezan.", nameof(model));
        if (string.IsNullOrWhiteSpace(serialNumber)) throw new ArgumentException("Serijski broj je obavezan.", nameof(serialNumber));

        Model = model;
        SerialNumber = serialNumber;
        PurchaseDate = purchaseDate;
    }

    public void LogServiceEvent(Guid partId, int quantityUsed, string description)
    {
        _serviceHistory.Add(new ServiceRecord(partId, quantityUsed, description, DateTime.UtcNow));
    }
}
