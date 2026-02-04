using System.Collections.ObjectModel;
using System.Windows.Input;
using Godineitor.Commands;
using Godineitor.Models;
using Godineitor.Services;
using Microsoft.Win32;

namespace Godineitor.ViewModels;

public sealed class PdfCompressViewModel : ToolDetailViewModel
{
    private readonly PdfService _pdfService = new();
    private string? _inputFile;
    private string? _outputFile;
    private string _statusKey;
    private string _selectedQuality;

    public PdfCompressViewModel(ToolItem tool) : base(tool)
    {
        _statusKey = "Pdf.Compress.Status.Idle";
        QualityLevels = new ObservableCollection<string> { "Alta", "Media", "Baja" };
        _selectedQuality = QualityLevels[1]; // Media por defecto

        BrowseInputCommand = new RelayCommand(_ => BrowseInput());
        BrowseOutputCommand = new RelayCommand(_ => BrowseOutput());
        CompressCommand = new RelayCommand(_ => Compress(), _ => !string.IsNullOrWhiteSpace(InputFile) && !string.IsNullOrWhiteSpace(OutputFile));
    }

    public ObservableCollection<string> QualityLevels { get; }

    public string SelectedQuality
    {
        get => _selectedQuality;
        set
        {
            if (_selectedQuality != value)
            {
                _selectedQuality = value;
                OnPropertyChanged();
            }
        }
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

    public ICommand CompressCommand { get; }

    private void BrowseInput()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Seleccionar PDF",
            Filter = "PDF (*.pdf)|*.pdf"
        };

        if (dialog.ShowDialog() == true)
        {
            InputFile = dialog.FileName;
            StatusKey = "Pdf.Compress.Status.Ready";
        }
    }

    private void BrowseOutput()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = "Guardar PDF",
            Filter = "PDF (*.pdf)|*.pdf",
            FileName = "compressed.pdf"
        };

        if (dialog.ShowDialog() == true)
        {
            OutputFile = dialog.FileName;
        }
    }

    private void Compress()
    {
        if (string.IsNullOrWhiteSpace(InputFile) || string.IsNullOrWhiteSpace(OutputFile))
        {
            return;
        }

        try
        {
            _pdfService.Compress(InputFile, OutputFile);
            StatusKey = "Pdf.Compress.Status.Done";
        }
        catch
        {
            StatusKey = "Pdf.Compress.Status.Error";
        }
    }
}
