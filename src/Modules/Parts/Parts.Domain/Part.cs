using SharedKernel;

namespace Parts.Domain;

public class Part : Entity
{
    public string Code { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public string Manufacturer { get; private set; } = default!;
    public string CompatibleModels { get; private set; } = default!;
    public string Unit { get; private set; } = "kom";
    public int MinimumStockLevel { get; private set; }

    private Part() { }

    public Part(string code, string name, string manufacturer, string compatibleModels, string unit, int minimumStockLevel)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Sifra dela je obavezna.", nameof(code));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Naziv dela je obavezan.", nameof(name));
        if (minimumStockLevel < 0) throw new ArgumentException("Minimalna zaliha ne moze biti negativna.");

        Code = code;
        Name = name;
        Manufacturer = manufacturer;
        CompatibleModels = compatibleModels;
        Unit = string.IsNullOrWhiteSpace(unit) ? "kom" : unit;
        MinimumStockLevel = minimumStockLevel;
    }

    public void UpdateDetails(string name, string manufacturer, string compatibleModels, int minimumStockLevel)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Naziv dela je obavezan.", nameof(name));
        if (minimumStockLevel < 0) throw new ArgumentException("Minimalna zaliha ne moze biti negativna.");

        Name = name;
        Manufacturer = manufacturer;
        CompatibleModels = compatibleModels;
        MinimumStockLevel = minimumStockLevel;
    }
}
