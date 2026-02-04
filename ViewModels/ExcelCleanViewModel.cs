using System.Windows.Input;
using Godineitor.Commands;
using Godineitor.Models;
using Godineitor.Services;

namespace Godineitor.ViewModels;

public sealed class ExcelCleanViewModel : ToolDetailViewModel
{
    private readonly ExcelCleanService _excelCleanService = new();
    private string? _inputFile;
    private string? _outputFile;
    private string _statusKey;

    public ExcelCleanViewModel(ToolItem tool) : base(tool)
    {
        _statusKey = "Excel.Clean.Status.Idle";

        BrowseInputCommand = new RelayCommand(_ => BrowseInput());
        BrowseOutputCommand = new RelayCommand(_ => BrowseOutput());
        CleanCommand = new RelayCommand(_ => Clean(), _ => !string.IsNullOrWhiteSpace(InputFile) && !string.IsNullOrWhiteSpace(OutputFile));
    }

    public string? InputFile
    {
        get => _inputFile;
        set
        {
            if (_inputFile != value)
            {
                _inputFile = value;
                OnPropertyChanged();
            }
        }
    }

    public string? OutputFile
    {
        get => _outputFile;
        set
        {
            if (_outputFile != value)
            {
                _outputFile = value;
                OnPropertyChanged();
            }
        }
    }

    public string StatusKey
    {
        get => _statusKey;
        private set
        {
            if (_statusKey != value)
            {
                _statusKey = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand BrowseInputCommand { get; }

    public ICommand BrowseOutputCommand { get; }

    public ICommand CleanCommand { get; }

    private void BrowseInput()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Seleccionar Excel",
            Filter = "Excel (*.xlsx)|*.xlsx"
        };

        if (dialog.ShowDialog() == true)
        {
            InputFile = dialog.FileName;
            StatusKey = "Excel.Clean.Status.Ready";
        }
    }

    private void BrowseOutput()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = "Guardar Excel",
            Filter = "Excel (*.xlsx)|*.xlsx",
            FileName = "clean.xlsx"
        };

        if (dialog.ShowDialog() == true)
        {
            OutputFile = dialog.FileName;
        }
    }

    private void Clean()
    {
        if (string.IsNullOrWhiteSpace(InputFile) || string.IsNullOrWhiteSpace(OutputFile))
        {
            return;
        }

        try
        {
            _excelCleanService.CleanWorkbook(InputFile, OutputFile);
            StatusKey = "Excel.Clean.Status.Done";
        }
        catch
        {
            StatusKey = "Excel.Clean.Status.Error";
        }
    }
}
