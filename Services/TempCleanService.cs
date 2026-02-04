using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Godineitor.Models;

namespace Godineitor.Services;

public sealed class TempCleanService
{
    public IReadOnlyList<CleanTargetDefinition> GetTargets()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);

        return new List<CleanTargetDefinition>
        {
            new(
                "user-temp",
                "Temp.Target.UserTemp.Title",
                "Temp.Target.UserTemp.Desc",
                false,
                () => new[] { Path.GetTempPath(), Path.Combine(localAppData, "Temp") }
            ),
            new(
                "windows-temp",
                "Temp.Target.WindowsTemp.Title",
                "Temp.Target.WindowsTemp.Desc",
                true,
                () => new[] { Path.Combine(windows, "Temp") }
            ),
            new(
                "edge-cache",
                "Temp.Target.Edge.Title",
                "Temp.Target.Edge.Desc",
                true,
                () => new[]
                {
                    Path.Combine(localAppData, "Microsoft", "Edge", "User Data", "Default", "Cache"),
                    Path.Combine(localAppData, "Microsoft", "Edge", "User Data", "Default", "Code Cache")
                }
            ),
            new(
                "chrome-cache",
                "Temp.Target.Chrome.Title",
                "Temp.Target.Chrome.Desc",
                true,
                () => new[]
                {
                    Path.Combine(localAppData, "Google", "Chrome", "User Data", "Default", "Cache"),
                    Path.Combine(localAppData, "Google", "Chrome", "User Data", "Default", "Code Cache")
                }
            ),
            new(
                "firefox-cache",
                "Temp.Target.Firefox.Title",
                "Temp.Target.Firefox.Desc",
                false,
                () => ResolveFirefoxCaches(roaming)
            ),
            new(
                "opera-cache",
                "Temp.Target.Opera.Title",
                "Temp.Target.Opera.Desc",
                false,
                () => new[]
                {
                    Path.Combine(roaming, "Opera Software", "Opera Stable", "Cache"),
                    Path.Combine(roaming, "Opera Software", "Opera Stable", "Code Cache")
                }
            )
        };
    }

    public CleanSummary CleanTargets(IEnumerable<ViewModels.CleanTargetItem> targets)
    {
        var summary = new CleanSummary();

        foreach (var target in targets)
        {
            foreach (var path in target.ResolvePaths())
            {
                if (string.IsNullOrWhiteSpace(path))
                {
                    continue;
                }

                try
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                        summary.FilesDeleted++;
                    }
                    else if (Directory.Exists(path))
                    {
                        summary += DeleteDirectoryContents(path);
                    }
                }
                catch
                {
                    summary.Errors++;
                }
            }
        }

        return summary;
    }

    private static CleanSummary DeleteDirectoryContents(string directory)
    {
        var summary = new CleanSummary();

        try
        {
            foreach (var file in Directory.EnumerateFiles(directory))
            {
                try
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                    File.Delete(file);
                    summary.FilesDeleted++;
                }
                catch
                {
                    summary.Errors++;
                }
            }

            foreach (var dir in Directory.EnumerateDirectories(directory))
            {
                try
                {
                    Directory.Delete(dir, true);
                    summary.DirectoriesDeleted++;
                }
                catch
                {
                    summary.Errors++;
                }
            }
        }
        catch
        {
            summary.Errors++;
        }

        return summary;
    }

    private static IEnumerable<string> ResolveFirefoxCaches(string roaming)
    {
        var profilesRoot = Path.Combine(roaming, "Mozilla", "Firefox", "Profiles");
        if (!Directory.Exists(profilesRoot))
        {
            return Array.Empty<string>();
        }

        return Directory.EnumerateDirectories(profilesRoot)
            .Select(profile => Path.Combine(profile, "cache2"))
            .ToArray();
    }
}

public sealed class CleanSummary
{
    public int FilesDeleted { get; set; }

    public int DirectoriesDeleted { get; set; }

    public int Errors { get; set; }

    public static CleanSummary operator +(CleanSummary left, CleanSummary right)
    {
        return new CleanSummary
        {
            FilesDeleted = left.FilesDeleted + right.FilesDeleted,
            DirectoriesDeleted = left.DirectoriesDeleted + right.DirectoriesDeleted,
            Errors = left.Errors + right.Errors
        };
    }
}
