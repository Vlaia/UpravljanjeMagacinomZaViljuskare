namespace WMS.UI.ViewModels;

/// <summary>Korenski ViewModel - drzi sve module/tabove zajedno.</summary>
public class MainViewModel
{
    public PartsViewModel Parts { get; }
    public InventoryViewModel Inventory { get; }
    public SuppliersViewModel Suppliers { get; }
    public ProcurementViewModel Procurement { get; }
    public ForkliftsViewModel Forklifts { get; }

    public MainViewModel(
        PartsViewModel parts,
        InventoryViewModel inventory,
        SuppliersViewModel suppliers,
        ProcurementViewModel procurement,
        ForkliftsViewModel forklifts)
    {
        Parts = parts;
        Inventory = inventory;
        Suppliers = suppliers;
        Procurement = procurement;
        Forklifts = forklifts;
    }
}
