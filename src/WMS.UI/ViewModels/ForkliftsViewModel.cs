using System.Collections.ObjectModel;
using System.Windows;
using Forklifts.Application;
using Parts.Application;
using WMS.UI.Common;

namespace WMS.UI.ViewModels;

public record ServiceRecordRow(string PartName, int QuantityUsed, string Description, DateTime OccurredOnUtc);

public class ForkliftsViewModel : ViewModelBase
{
    private readonly IForkliftService _forkliftService;
    private readonly IPartService _partService;

    private Dictionary<Guid, string> _partNames = new();

    public ObservableCollection<ForkliftDto> Forklifts { get; } = new();
    public ObservableCollection<PartDto> AvailableParts { get; } = new();
    public ObservableCollection<ServiceRecordRow> SelectedForkliftServiceHistory { get; } = new();

    private string _model = "";
    public string Model { get => _model; set => SetField(ref _model, value); }

    private string _serialNumber = "";
    public string SerialNumber { get => _serialNumber; set => SetField(ref _serialNumber, value); }

    private ForkliftDto? _selectedForklift;
    public ForkliftDto? SelectedForklift
    {
        get => _selectedForklift;
        set
        {
            if (SetField(ref _selectedForklift, value))
                RefreshSelectedForkliftServiceHistory();
        }
    }

    private PartDto? _selectedPart;
    public PartDto? SelectedPart { get => _selectedPart; set => SetField(ref _selectedPart, value); }

    private int _quantityUsed = 1;
    public int QuantityUsed { get => _quantityUsed; set => SetField(ref _quantityUsed, value); }

    private string _serviceDescription = "";
    public string ServiceDescription { get => _serviceDescription; set => SetField(ref _serviceDescription, value); }

    public RelayCommand RegisterCommand { get; }
    public RelayCommand LogServiceCommand { get; }
    public RelayCommand RefreshCommand { get; }

    public ForkliftsViewModel(IForkliftService forkliftService, IPartService partService)
    {
        _forkliftService = forkliftService;
        _partService = partService;
        RegisterCommand = new RelayCommand(async _ => await RegisterAsync());
        LogServiceCommand = new RelayCommand(async _ => await LogServiceAsync());
        RefreshCommand = new RelayCommand(async _ => await LoadAsync());
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        AvailableParts.Clear();
        foreach (var p in await _partService.GetAllPartsAsync())
            AvailableParts.Add(p);
        _partNames = AvailableParts.ToDictionary(p => p.Id, p => p.Name);

        var selectedId = SelectedForklift?.Id;

        Forklifts.Clear();
        foreach (var f in await _forkliftService.GetAllAsync())
            Forklifts.Add(f);

        SelectedForklift = selectedId is null ? null : Forklifts.FirstOrDefault(f => f.Id == selectedId);
        RefreshSelectedForkliftServiceHistory();
    }

    private void RefreshSelectedForkliftServiceHistory()
    {
        SelectedForkliftServiceHistory.Clear();
        if (SelectedForklift is null) return;

        foreach (var s in SelectedForklift.ServiceHistory.OrderByDescending(s => s.OccurredOnUtc))
            SelectedForkliftServiceHistory.Add(new ServiceRecordRow(
                _partNames.TryGetValue(s.PartId, out var name) ? name : s.PartId.ToString(),
                s.QuantityUsed, s.Description, s.OccurredOnUtc));
    }

    private async Task RegisterAsync()
    {
        var result = await _forkliftService.RegisterForkliftAsync(Model, SerialNumber, DateTime.Today);
        if (!result.IsSuccess) { MessageBox.Show(result.Error, "Greska"); return; }

        Model = SerialNumber = "";
        await LoadAsync();
    }

    private async Task LogServiceAsync()
    {
        if (SelectedForklift is null || SelectedPart is null)
        {
            MessageBox.Show("Izaberite viljuskar i deo.");
            return;
        }

        var result = await _forkliftService.LogServiceEventAsync(SelectedForklift.Id, SelectedPart.Id, QuantityUsed, ServiceDescription);
        if (!result.IsSuccess) { MessageBox.Show(result.Error, "Greska"); return; }

        ServiceDescription = "";
        await LoadAsync();
    }
}
