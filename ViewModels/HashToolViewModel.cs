using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Godineitor.Commands;
using Godineitor.Models;
using Godineitor.Services;
using Microsoft.Win32;

namespace Godineitor.ViewModels;

public sealed class HashToolViewModel : ToolDetailViewModel
{
    private readonly HashService _hashService = new();
    private string? _selectedFile;
    private string? _generatedHash;
    private string? _inputHash;
    private string _selectedAlgorithm;
    private string _statusKey;

    public HashToolViewModel(ToolItem tool) : base(tool)
    {
        Algorithms = new ObservableCollection<string> { "SHA256", "SHA1", "SHA512", "SHA384", "MD5" };
        _selectedAlgorithm = Algorithms[0];
        _statusKey = "Hash.Status.Idle";

        BrowseFileCommand = new RelayCommand(_ => BrowseFile());
        GenerateHashCommand = new RelayCommand(_ => GenerateHash(), _ => !string.IsNullOrWhiteSpace(SelectedFile));
        ValidateHashCommand = new RelayCommand(_ => ValidateHash(), _ => !string.IsNullOrWhiteSpace(SelectedFile) && !string.IsNullOrWhiteSpace(InputHash));
        CopyHashCommand = new RelayCommand(_ => CopyHash(), _ => !string.IsNullOrWhiteSpace(GeneratedHash));
        
        PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(SelectedFile))
            {
                ((RelayCommand)GenerateHashCommand).RaiseCanExecuteChanged();
                ((RelayCommand)ValidateHashCommand).RaiseCanExecuteChanged();
            }
        };
    }

    public ObservableCollection<string> Algorithms { get; }

    public string? SelectedFile
    {
        get => _selectedFile;
        set
        {
            if (_selectedFile != value)
            {
                _selectedFile = value;
                OnPropertyChanged();
            }
        }
    }

    public string? GeneratedHash
    {
        get => _generatedHash;
        private set
        {
            if (_generatedHash != value)
            {
                _generatedHash = value;
                OnPropertyChanged();
            }
        }
    }

    public string? InputHash
    {
        get => _inputHash;
        set
        {
            if (_inputHash != value)
            {
                _inputHash = value;
                OnPropertyChanged();
                ((RelayCommand)ValidateHashCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public string SelectedAlgorithm
    {
        get => _selectedAlgorithm;
        set
        {
            if (_selectedAlgorithm != value)
            {
                _selectedAlgorithm = value;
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

    public ICommand BrowseFileCommand { get; }

    public ICommand GenerateHashCommand { get; }

    public ICommand ValidateHashCommand { get; }

    public ICommand CopyHashCommand { get; }

    private void BrowseFile()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Seleccionar archivo",
            Filter = "Todos los archivos|*.*"
        };

        if (dialog.ShowDialog() == true)
        {
            SelectedFile = dialog.FileName;
            StatusKey = "Hash.Status.Ready";
        }
    }

    private void GenerateHash()
    {
        if (string.IsNullOrWhiteSpace(SelectedFile))
        {
            return;
        }

        try
        {
            GeneratedHash = _hashService.ComputeHash(SelectedFile, SelectedAlgorithm);
            StatusKey = "Hash.Status.Generated";
        }
        catch
        {
            StatusKey = "Hash.Status.Error";
        }
    }

    private void ValidateHash()
    {
        if (string.IsNullOrWhiteSpace(SelectedFile) || string.IsNullOrWhiteSpace(InputHash))
        {
            return;
        }

        try
        {
            var computed = _hashService.ComputeHash(SelectedFile, SelectedAlgorithm);
            GeneratedHash = computed;
            var isMatch = string.Equals(computed, InputHash?.Trim(), System.StringComparison.OrdinalIgnoreCase);
            StatusKey = isMatch ? "Hash.Status.Match" : "Hash.Status.Mismatch";
        }
        catch
        {
            StatusKey = "Hash.Status.Error";
        }
    }

    private void CopyHash()
    {
        if (string.IsNullOrWhiteSpace(GeneratedHash))
        {
            return;
        }

        System.Windows.Clipboard.SetText(GeneratedHash);
        StatusKey = "Hash.Status.Copied";
    }
}
