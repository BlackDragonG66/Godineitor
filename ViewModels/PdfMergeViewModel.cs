using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Godineitor.Commands;
using Godineitor.Models;
using Godineitor.Services;
using Microsoft.Win32;

namespace Godineitor.ViewModels;

public sealed class PdfMergeViewModel : ToolDetailViewModel
{
    private readonly PdfService _pdfService = new();
    private string? _outputFile;
    private string _statusKey;

    public PdfMergeViewModel(ToolItem tool) : base(tool)
    {
        SelectedFiles = new ObservableCollection<string>();
        _statusKey = "Pdf.Merge.Status.Idle";

        AddFilesCommand = new RelayCommand(_ => AddFiles());
        RemoveFileCommand = new RelayCommand(file => RemoveFile(file as string));
        ChooseOutputCommand = new RelayCommand(_ => ChooseOutput());
        MergeCommand = new RelayCommand(_ => Merge(), _ => SelectedFiles.Any() && !string.IsNullOrWhiteSpace(OutputFile));
    }

    public ObservableCollection<string> SelectedFiles { get; }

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

    public ICommand AddFilesCommand { get; }

    public ICommand RemoveFileCommand { get; }

    public ICommand ChooseOutputCommand { get; }

    public ICommand MergeCommand { get; }

    private void AddFiles()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Seleccionar PDFs",
            Filter = "PDF (*.pdf)|*.pdf",
            Multiselect = true
        };

        if (dialog.ShowDialog() == true)
        {
            foreach (var file in dialog.FileNames)
            {
                if (!SelectedFiles.Contains(file))
                {
                    SelectedFiles.Add(file);
                }
            }

            StatusKey = SelectedFiles.Any() ? "Pdf.Merge.Status.Ready" : "Pdf.Merge.Status.Idle";
        }
    }

    private void RemoveFile(string? file)
    {
        if (string.IsNullOrWhiteSpace(file))
        {
            return;
        }

        SelectedFiles.Remove(file);
        StatusKey = SelectedFiles.Any() ? "Pdf.Merge.Status.Ready" : "Pdf.Merge.Status.Idle";
    }

    private void ChooseOutput()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = "Guardar PDF",
            Filter = "PDF (*.pdf)|*.pdf",
            FileName = "merge.pdf"
        };

        if (dialog.ShowDialog() == true)
        {
            OutputFile = dialog.FileName;
        }
    }

    private void Merge()
    {
        if (!SelectedFiles.Any() || string.IsNullOrWhiteSpace(OutputFile))
        {
            return;
        }

        try
        {
            _pdfService.Merge(SelectedFiles, OutputFile);
            StatusKey = "Pdf.Merge.Status.Done";
        }
        catch
        {
            StatusKey = "Pdf.Merge.Status.Error";
        }
    }
}
