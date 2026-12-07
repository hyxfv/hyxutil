using System.IO;
using Microsoft.Win32;
using hyxutil.Models;

namespace hyxutil.Services;

public sealed class StorageCleanupService
{
    public Task<List<CleanupCandidate>> ScanAsync(CancellationToken ct = default)
    {
        return Task.Run(() =>
        {
            var results = new List<CleanupCandidate>();

            var tempTargets = new (string Id, string Name, string Path, string Reason, bool DefaultSel)[]
            {
                ("temp-user", "User Temporary Files", Path.GetTempPath(), "Safe temporary installer and app scratch files.", true),
                ("temp-win", "Windows Temp Folder", @"C:\Windows\Temp", "System-wide temporary files from installers and updates.", true),
                ("cache-wer", "Windows Error Reporting Logs", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\Windows\WER"), "Crash report queues and diagnostic logs.", true),
                ("cache-dx", "DirectX Shader Cache", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "D3DSCache"), "Compiled GPU shaders (rebuilt automatically on launch).", false)
            };

            foreach (var t in tempTargets)
            {
                ct.ThrowIfCancellationRequested();
                if (!Directory.Exists(t.Path)) continue;
                long size = GetDirectorySizeSafe(t.Path, maxDepth: 3);
                if (size > 0)
                    results.Add(new CleanupCandidate(t.Id, t.Name, t.Path, "Temp & Cache", size, t.Reason, t.DefaultSel));
            }

            var installedKeywords = GetInstalledAppKeywords();
            string[] appDataRoots =
            [
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
            ];

            HashSet<string> exclusions = new(StringComparer.OrdinalIgnoreCase)
            {
                "Microsoft", "Windows", "Packages", "Temp", "Programs", "ConnectedDevicesPlatform",
                "D3DSCache", "Publishers", "hyxutil", "CrashDumps", "PeerDistRepub",
                "Intel", "AMD", "NVIDIA", "NVIDIA Corporation", "Google", "Mozilla", "BraveSoftware"
            };

            foreach (var root in appDataRoots)
            {
                if (!Directory.Exists(root)) continue;
                foreach (var dir in Directory.EnumerateDirectories(root))
                {
                    ct.ThrowIfCancellationRequested();
                    string folderName = Path.GetFileName(dir);
                    if (exclusions.Contains(folderName) || folderName.StartsWith('.')) continue;

                    bool matchesInstalled = installedKeywords.Any(k =>
                        k.Contains(folderName, StringComparison.OrdinalIgnoreCase) ||
                        folderName.Contains(k, StringComparison.OrdinalIgnoreCase));

                    if (!matchesInstalled)
                    {
                        long size = GetDirectorySizeSafe(dir, maxDepth: 2);
                        if (size >= 5_242_880)
                        {
                            results.Add(new CleanupCandidate(
                                Id: $"leftover-{folderName.ToLowerInvariant()}",
                                Name: $"Leftover Folder: {folderName}",
                                Path: dir,
                                Category: "Uninstalled App Leftover",
                                SizeBytes: size,
                                Reason: "Not matched in installed Uninstall registry entries. Review before removing.",
                                IsSelected: false
                            ));
                        }
                    }
                }
            }

            return results.OrderByDescending(r => r.SizeBytes).ToList();
        }, ct);
    }

    public Task<(int DeletedCount, long FreedBytes)> CleanSelectedAsync(IEnumerable<string> selectedIds)
    {
        return Task.Run(() =>
        {
            var idSet = selectedIds.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var scanned = ScanAsync().GetAwaiter().GetResult().Where(c => idSet.Contains(c.Id)).ToList();

            int count = 0;
            long freed = 0;

            foreach (var item in scanned)
            {
                if (!Directory.Exists(item.Path)) continue;
                try
                {
                    if (item.Category == "Temp & Cache")
                    {
                        foreach (var file in Directory.EnumerateFiles(item.Path, "*", SearchOption.TopDirectoryOnly))
                        {
                            try { long len = new FileInfo(file).Length; File.Delete(file); freed += len; } catch { }
                        }
                        foreach (var sub in Directory.EnumerateDirectories(item.Path))
                        {
                            try { long len = GetDirectorySizeSafe(sub, 2); Directory.Delete(sub, true); freed += len; } catch { }
                        }
                        count++;
                    }
                    else
                    {
                        long len = GetDirectorySizeSafe(item.Path, 3);
                        Directory.Delete(item.Path, true);
                        freed += len;
                        count++;
                    }
                }
                catch { }
            }

            return (count, freed);
        });
    }

    private static HashSet<string> GetInstalledAppKeywords()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string[] uninstallPaths =
        [
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
        ];

        foreach (var hive in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
        {
            using var baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
            foreach (var path in uninstallPaths)
            {
                using var key = baseKey.OpenSubKey(path, false);
                if (key is null) continue;
                foreach (var subName in key.GetSubKeyNames())
                {
                    using var sub = key.OpenSubKey(subName, false);
                    string? disp = sub?.GetValue("DisplayName")?.ToString();
                    string? pub = sub?.GetValue("Publisher")?.ToString();
                    if (!string.IsNullOrWhiteSpace(disp) && disp.Length >= 3) set.Add(disp);
                    if (!string.IsNullOrWhiteSpace(pub) && pub.Length >= 3) set.Add(pub);
                }
            }
        }
        return set;
    }

    private static long GetDirectorySizeSafe(string path, int maxDepth, int currentDepth = 0)
    {
        long total = 0;
        try
        {
            foreach (var f in Directory.EnumerateFiles(path))
            {
                try { total += new FileInfo(f).Length; } catch { }
            }
            if (currentDepth < maxDepth)
            {
                foreach (var d in Directory.EnumerateDirectories(path))
                    total += GetDirectorySizeSafe(d, maxDepth, currentDepth + 1);
            }
        }
        catch { }
        return total;
    }
}
