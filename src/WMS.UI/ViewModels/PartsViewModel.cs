using System.Collections.ObjectModel;
using System.Windows;
using Parts.Application;
using WMS.UI.Common;

namespace WMS.UI.ViewModels;

public class PartsViewModel : ViewModelBase
{
    private readonly IPartService _partService;

    public ObservableCollection<PartDto> Parts { get; } = new();

    private string _code = "";
    public string Code { get => _code; set => SetField(ref _code, value); }

    private string _name = "";
    public string Name { get => _name; set => SetField(ref _name, value); }

    private string _manufacturer = "";
    public string Manufacturer { get => _manufacturer; set => SetField(ref _manufacturer, value); }

    private string _compatibleModels = "";
    public string CompatibleModels { get => _compatibleModels; set => SetField(ref _compatibleModels, value); }

    private string _unit = "kom";
    public string Unit { get => _unit; set => SetField(ref _unit, value); }

    private int _minimumStockLevel = 5;
    public int MinimumStockLevel { get => _minimumStockLevel; set => SetField(ref _minimumStockLevel, value); }

    public RelayCommand AddPartCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public PartsViewModel(IPartService partService)
    {
        _partService = partService;
        AddPartCommand = new RelayCommand(async _ => await AddPartAsync());
        RefreshCommand = new RelayCommand(async _ => await LoadAsync());
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        Parts.Clear();
        foreach (var p in await _partService.GetAllPartsAsync())
            Parts.Add(p);
    }

    private async Task AddPartAsync()
    {
        var result = await _partService.CreatePartAsync(Code, Name, Manufacturer, CompatibleModels, Unit, MinimumStockLevel);
        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Error, "Greska", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Code = Name = Manufacturer = CompatibleModels = "";
        MinimumStockLevel = 5;
        await LoadAsync();
    }
}
