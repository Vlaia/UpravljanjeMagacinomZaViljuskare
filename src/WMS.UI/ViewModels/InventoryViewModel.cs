using System.Collections.ObjectModel;
using System.Windows;
using Inventory.Application;
using Parts.Application;
using WMS.UI.Common;

namespace WMS.UI.ViewModels;

public record StockItemRow(string PartName, string Location, int Quantity, int MinimumStockLevel);

public class InventoryViewModel : ViewModelBase
{
    private readonly IInventoryService _inventoryService;
    private readonly IPartService _partService;

    public ObservableCollection<StockItemRow> StockItems { get; } = new();
    public ObservableCollection<PartDto> AvailableParts { get; } = new();

    private PartDto? _selectedPart;
    public PartDto? SelectedPart { get => _selectedPart; set => SetField(ref _selectedPart, value); }

    private string _location = "Glavno skladiste";
    public string Location { get => _location; set => SetField(ref _location, value); }

    private int _quantity = 1;
    public int Quantity { get => _quantity; set => SetField(ref _quantity, value); }

    public RelayCommand ReceiveCommand { get; }
    public RelayCommand IssueCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public InventoryViewModel(IInventoryService inventoryService, IPartService partService)
    {
        _inventoryService = inventoryService;
        _partService = partService;
        ReceiveCommand = new RelayCommand(async _ => await ReceiveAsync());
        IssueCommand = new RelayCommand(async _ => await IssueAsync());
        RefreshCommand = new RelayCommand(async _ => await LoadAsync());
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        AvailableParts.Clear();
        foreach (var p in await _partService.GetAllPartsAsync())
            AvailableParts.Add(p);

        var partNames = AvailableParts.ToDictionary(p => p.Id, p => p.Name);

        StockItems.Clear();
        foreach (var s in await _inventoryService.GetAllStockAsync())
            StockItems.Add(new StockItemRow(
                partNames.TryGetValue(s.PartId, out var name) ? name : s.PartId.ToString(),
                s.Location, s.Quantity, s.MinimumStockLevel));
    }

    private async Task ReceiveAsync()
    {
        if (SelectedPart is null) { MessageBox.Show("Izaberite deo."); return; }

        var result = await _inventoryService.ReceiveStockAsync(SelectedPart.Id, Location, Quantity, SelectedPart.MinimumStockLevel, "Prijem preko UI-a");
        if (!result.IsSuccess) { MessageBox.Show(result.Error, "Greska"); return; }
        await LoadAsync();
    }

    private async Task IssueAsync()
    {
        if (SelectedPart is null) { MessageBox.Show("Izaberite deo."); return; }

        var result = await _inventoryService.IssueStockAsync(SelectedPart.Id, Location, Quantity, "Izdavanje preko UI-a");
        if (!result.IsSuccess) { MessageBox.Show(result.Error, "Greska"); return; }

        await LoadAsync();
        MessageBox.Show("Deo izdat. Ako je zaliha pala ispod minimuma, automatski je kreiran predlog narudzbenice (vidi tab Nabavka).",
            "Info", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
