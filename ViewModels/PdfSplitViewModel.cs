using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Godineitor.Commands;
using Godineitor.Models;
using Godineitor.Services;
using Microsoft.Win32;
using WinForms = System.Windows.Forms;

namespace Godineitor.ViewModels;

public sealed class PdfSplitViewModel : ToolDetailViewModel
{
    private readonly PdfService _pdfService = new();
    private string? _inputFile;
    private string? _outputDirectory;
    private string? _rangeStart;
    private string? _rangeEnd;
    private string _statusKey;

    public PdfSplitViewModel(ToolItem tool) : base(tool)
    {
        _statusKey = "Pdf.Split.Status.Idle";

        BrowseInputCommand = new RelayCommand(_ => BrowseInput());
        BrowseOutputCommand = new RelayCommand(_ => BrowseOutput());
        SplitCommand = new RelayCommand(_ => Split(), _ => !string.IsNullOrWhiteSpace(InputFile) && !string.IsNullOrWhiteSpace(OutputDirectory));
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

    public string? OutputDirectory
    {
        get => _outputDirectory;
        set
        {
            if (_outputDirectory != value)
            {
                _outputDirectory = value;
                OnPropertyChanged();
            }
        }
    }

    public string? RangeStart
    {
        get => _rangeStart;
        set
        {
            if (_rangeStart != value)
            {
                _rangeStart = value;
                OnPropertyChanged();
            }
        }
    }

    public string? RangeEnd
    {
        get => _rangeEnd;
        set
        {
            if (_rangeEnd != value)
            {
                _rangeEnd = value;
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

    public ICommand SplitCommand { get; }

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
            StatusKey = "Pdf.Split.Status.Ready";
        }
    }

    private void BrowseOutput()
    {
        using var dialog = new WinForms.FolderBrowserDialog
        {
            Description = "Seleccionar carpeta de salida"
        };

        if (dialog.ShowDialog() == WinForms.DialogResult.OK)
        {
            OutputDirectory = dialog.SelectedPath;
        }
    }

    private void Split()
    {
        if (string.IsNullOrWhiteSpace(InputFile) || string.IsNullOrWhiteSpace(OutputDirectory))
        {
            return;
        }

        try
        {
            var start = ParseRange(RangeStart);
            var end = ParseRange(RangeEnd);
            var count = _pdfService.Split(InputFile, OutputDirectory, start, end);
            StatusKey = count > 0 ? "Pdf.Split.Status.Done" : "Pdf.Split.Status.Error";
        }
        catch
        {
            StatusKey = "Pdf.Split.Status.Error";
        }
    }

    private static int? ParseRange(string? value)
    {
        if (int.TryParse(value, out var parsed))
        {
            return parsed;
        }

        return null;
    }
}
