using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;
using Godineitor.Commands;
using Godineitor.Models;
using Godineitor.Services;

namespace Godineitor.ViewModels;

public sealed class SystemToolsViewModel : ToolDetailViewModel
{
    private readonly TempCleanService _tempCleanService = new();
    private string _statusKey;
    private int _filesDeleted;
    private int _directoriesDeleted;
    private int _errors;
    private string _commandOutput;
    private bool _isRunningCommand;

    public SystemToolsViewModel(ToolItem tool) : base(tool)
    {
        _statusKey = "Temp.Clean.Status.Idle";
        _commandOutput = string.Empty;

        Targets = new ObservableCollection<CleanTargetItem>(
            _tempCleanService.GetTargets().Select(t => new CleanTargetItem(t)));

        SelectAllCommand = new RelayCommand(_ => SelectAll());
        ClearSelectionCommand = new RelayCommand(_ => ClearSelection());
        CleanCommand = new RelayCommand(_ => CleanTemporaryFiles(), _ => Targets.Any(t => t.IsSelected));
        RunSfcCommand = new RelayCommand(_ => RunSfc(), _ => !IsRunningCommand);
        RunDismCommand = new RelayCommand(_ => RunDism(), _ => !IsRunningCommand);
        RunIpconfigCommand = new RelayCommand(_ => RunIpconfig(), _ => !IsRunningCommand);
        RunIpconfigRenewCommand = new RelayCommand(_ => RunIpconfigRenew(), _ => !IsRunningCommand);
    }

    public ObservableCollection<CleanTargetItem> Targets { get; }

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

    public int FilesDeleted
    {
        get => _filesDeleted;
        private set
        {
            if (_filesDeleted != value)
            {
                _filesDeleted = value;
                OnPropertyChanged();
            }
        }
    }

    public int DirectoriesDeleted
    {
        get => _directoriesDeleted;
        private set
        {
            if (_directoriesDeleted != value)
            {
                _directoriesDeleted = value;
                OnPropertyChanged();
            }
        }
    }

    public int Errors
    {
        get => _errors;
        private set
        {
            if (_errors != value)
            {
                _errors = value;
                OnPropertyChanged();
            }
        }
    }

    public string CommandOutput
    {
        get => _commandOutput;
        private set
        {
            if (_commandOutput != value)
            {
                _commandOutput = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsRunningCommand
    {
        get => _isRunningCommand;
        private set
        {
            if (_isRunningCommand != value)
            {
                _isRunningCommand = value;
                OnPropertyChanged();
                ((RelayCommand)RunSfcCommand).RaiseCanExecuteChanged();
                ((RelayCommand)RunDismCommand).RaiseCanExecuteChanged();
                ((RelayCommand)RunIpconfigCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public ICommand SelectAllCommand { get; }

    public ICommand ClearSelectionCommand { get; }

    public ICommand CleanCommand { get; }

    public ICommand RunSfcCommand { get; }

    public ICommand RunDismCommand { get; }

    public ICommand RunIpconfigCommand { get; }

    public ICommand RunIpconfigRenewCommand { get; }

    private void SelectAll()
    {
        foreach (var target in Targets)
        {
            target.IsSelected = true;
        }
        ((RelayCommand)CleanCommand).RaiseCanExecuteChanged();
    }

    private void ClearSelection()
    {
        foreach (var target in Targets)
        {
            target.IsSelected = false;
        }
        ((RelayCommand)CleanCommand).RaiseCanExecuteChanged();
    }

    private void CleanTemporaryFiles()
    {
        var selected = Targets.Where(t => t.IsSelected).ToList();
        if (selected.Count == 0)
        {
            return;
        }

        StatusKey = "Temp.Clean.Status.Running";

        try
        {
            var summary = _tempCleanService.CleanTargets(selected);
            FilesDeleted = summary.FilesDeleted;
            DirectoriesDeleted = summary.DirectoriesDeleted;
            Errors = summary.Errors;
            StatusKey = "Temp.Clean.Status.Complete";
        }
        catch
        {
            StatusKey = "Temp.Clean.Status.Error";
        }
    }

    private async void RunSfc()
    {
        await RunSystemCommand("sfc", "/scannow", "SFC");
    }

    private async void RunDism()
    {
        await RunSystemCommand("dism", "/Online /Cleanup-Image /RestoreHealth", "DISM");
    }

    private async void RunIpconfig()
    {
        await RunSystemCommand("ipconfig", "/release", "ipconfig");
    }

    private async void RunIpconfigRenew()
    {
        await RunSystemCommand("ipconfig", "/renew", "ipconfig");
    }

    private async Task RunSystemCommand(string command, string arguments, string displayName)
    {
        IsRunningCommand = true;
        CommandOutput = $"Ejecutando {displayName}...\n\n";

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = command,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = startInfo };
            var output = new System.Text.StringBuilder();

            process.OutputDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    output.AppendLine(e.Data);
                }
            };

            process.ErrorDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    output.AppendLine($"ERROR: {e.Data}");
                }
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            await Task.Run(() => process.WaitForExit());

            CommandOutput = $"{displayName} completado (código: {process.ExitCode})\n\n{output}";
        }
        catch (Exception ex)
        {
            CommandOutput = $"Error ejecutando {displayName}: {ex.Message}";
        }
        finally
        {
            IsRunningCommand = false;
        }
    }
}
