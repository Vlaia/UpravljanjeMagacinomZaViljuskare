using System.Collections.ObjectModel;
using System.Windows;
using Suppliers.Application;
using Parts.Application;
using WMS.UI.Common;

namespace WMS.UI.ViewModels;

public class SuppliersViewModel : ViewModelBase
{
    private readonly ISupplierService _supplierService;
    private readonly IPartService _partService;

    public ObservableCollection<SupplierDto> Suppliers { get; } = new();
    public ObservableCollection<PartDto> AvailableParts { get; } = new();

    private string _name = "";
    public string Name { get => _name; set => SetField(ref _name, value); }

    private string _email = "";
    public string Email { get => _email; set => SetField(ref _email, value); }

    private int _leadTimeDays = 7;
    public int LeadTimeDays { get => _leadTimeDays; set => SetField(ref _leadTimeDays, value); }

    private SupplierDto? _selectedSupplier;
    public SupplierDto? SelectedSupplier { get => _selectedSupplier; set => SetField(ref _selectedSupplier, value); }

    private PartDto? _selectedPart;
    public PartDto? SelectedPart { get => _selectedPart; set => SetField(ref _selectedPart, value); }

    private decimal _price;
    public decimal Price { get => _price; set => SetField(ref _price, value); }

    public RelayCommand AddSupplierCommand { get; }
    public RelayCommand SetPriceCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public SuppliersViewModel(ISupplierService supplierService, IPartService partService)
    {
        _supplierService = supplierService;
        _partService = partService;
        AddSupplierCommand = new RelayCommand(async _ => await AddSupplierAsync());
        SetPriceCommand = new RelayCommand(async _ => await SetPriceAsync());
        RefreshCommand = new RelayCommand(async _ => await LoadAsync());
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        Suppliers.Clear();
        foreach (var s in await _supplierService.GetAllAsync())
            Suppliers.Add(s);

        AvailableParts.Clear();
        foreach (var p in await _partService.GetAllPartsAsync())
            AvailableParts.Add(p);
    }

    private async Task AddSupplierAsync()
    {
        var result = await _supplierService.CreateSupplierAsync(Name, Email, LeadTimeDays);
        if (!result.IsSuccess) { MessageBox.Show(result.Error, "Greska"); return; }

        Name = Email = "";
        LeadTimeDays = 7;
        await LoadAsync();
    }

    private async Task SetPriceAsync()
    {
        if (SelectedSupplier is null || SelectedPart is null)
        {
            MessageBox.Show("Izaberite dobavljaca i deo.");
            return;
        }

        var result = await _supplierService.SetPartPriceAsync(SelectedSupplier.Id, SelectedPart.Id, Price);
        if (!result.IsSuccess) MessageBox.Show(result.Error, "Greska");
    }
}
