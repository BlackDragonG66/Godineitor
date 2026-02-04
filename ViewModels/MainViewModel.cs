using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Godineitor.Commands;
using Godineitor.Models;
using Godineitor.Services;

namespace Godineitor.ViewModels;

public sealed class MainViewModel : BaseViewModel
{
    private readonly AdminService _adminService = new();
    private readonly LocalizationService _localizationService = new();
    private readonly Dictionary<string, ToolDetailViewModel> _toolDetails;
    private ToolItem? _selectedTool;
    private ToolDetailViewModel? _selectedToolDetail;
    private string _adminStatusKey;

    public MainViewModel()
    {
        Tools = new ObservableCollection<ToolItem>(ToolCatalog.All);
        _adminStatusKey = _adminService.IsRunningAsAdmin()
            ? "Admin.Status.Yes"
            : "Admin.Status.No";

        _toolDetails = BuildToolDetails();
        SelectedTool = Tools.Count > 0 ? Tools[0] : null;
        SelectedToolDetail = SelectedTool != null && _toolDetails.TryGetValue(SelectedTool.Id, out var detail)
            ? detail
            : null;

        RunToolCommand = new RelayCommand(_ => ExecuteTool(), _ => SelectedTool != null);
        RestartAsAdminCommand = new RelayCommand(_ => RestartAsAdmin());
        SetLanguageCommand = new RelayCommand(culture => SetLanguage(culture as string));
    }

    public ObservableCollection<ToolItem> Tools { get; }

    public ToolItem? SelectedTool
    {
        get => _selectedTool;
        set
        {
            if (_selectedTool != value)
            {
                _selectedTool = value;
                OnPropertyChanged();
                UpdateSelectedToolDetail();
            }
        }
    }

    public ToolDetailViewModel? SelectedToolDetail
    {
        get => _selectedToolDetail;
        private set
        {
            if (_selectedToolDetail != value)
            {
                _selectedToolDetail = value;
                OnPropertyChanged();
            }
        }
    }

    public string AdminStatusKey
    {
        get => _adminStatusKey;
        private set
        {
            if (_adminStatusKey != value)
            {
                _adminStatusKey = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand RunToolCommand { get; }

    public ICommand RestartAsAdminCommand { get; }

    public ICommand SetLanguageCommand { get; }

    private void ExecuteTool()
    {
        if (SelectedTool == null)
        {
            return;
        }

        System.Windows.MessageBox.Show("Funcionalidad pendiente", "Godineitor", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void RestartAsAdmin()
    {
        if (_adminService.IsRunningAsAdmin())
        {
            return;
        }

        var started = _adminService.RestartAsAdmin();
        if (started)
        {
            System.Windows.Application.Current.Shutdown();
        }
    }

    private void SetLanguage(string? culture)
    {
        if (string.IsNullOrWhiteSpace(culture))
        {
            return;
        }

        _localizationService.SetLanguage(culture);
    }

    private Dictionary<string, ToolDetailViewModel> BuildToolDetails()
    {
        var map = new Dictionary<string, ToolDetailViewModel>();
        foreach (var tool in ToolCatalog.All)
        {
            ToolDetailViewModel detail = tool.Id switch
            {
                "compress-pdf" => new PdfCompressViewModel(tool),
                "excel-clean" => new ExcelCleanViewModel(tool),
                "hash" => new HashToolViewModel(tool),
                "pdf-split" => new PdfSplitViewModel(tool),
                "pdf-merge" => new PdfMergeViewModel(tool),
                "system-tools" => new SystemToolsViewModel(tool),
                _ => new DefaultToolViewModel(tool)
            };

            map[tool.Id] = detail;
        }

        return map;
    }

    private void UpdateSelectedToolDetail()
    {
        if (SelectedTool == null)
        {
            SelectedToolDetail = null;
            return;
        }

        if (_toolDetails.TryGetValue(SelectedTool.Id, out var detail))
        {
            detail.UpdateTool(SelectedTool);
            SelectedToolDetail = detail;
        }
    }
}
