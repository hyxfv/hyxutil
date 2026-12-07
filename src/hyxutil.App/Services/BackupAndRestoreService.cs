using System.IO;
using System.Management;
using System.Text.Json;

namespace hyxutil.Services;

public sealed record TweakBackupRecord(
    string TweakId,
    string TweakName,
    string TargetPath,
    string TargetName,
    object? PreviousValue,
    bool ExistedBefore,
    DateTimeOffset CapturedAt
);

public sealed class BackupAndRestoreService
{
    private readonly string _snapshotPath;
    private readonly Dictionary<string, TweakBackupRecord> _records = new();
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    public BackupAndRestoreService()
    {
        string baseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "hyxutil",
            "Backups");
        Directory.CreateDirectory(baseDir);
        _snapshotPath = Path.Combine(baseDir, "tweak_snapshots.json");
        Load();
    }

    public bool HasBackup(string tweakId) => _records.ContainsKey(tweakId);
    public IReadOnlyCollection<TweakBackupRecord> GetAllBackups() => _records.Values.ToList();

    public void CaptureBaseline(TweakBackupRecord record)
    {
        if (!_records.ContainsKey(record.TweakId))
        {
            _records[record.TweakId] = record;
            Save();
        }
    }

    public TweakBackupRecord? ConsumeBackup(string tweakId)
    {
        if (_records.Remove(tweakId, out var record))
        {
            Save();
            return record;
        }
        return null;
    }

    public Task<(bool Success, string Message)> CreateSystemRestorePointAsync(string description)
    {
        return Task.Run(() =>
        {
            try
            {
                var scope = new ManagementScope(@"\\localhost\root\default");
                var path = new ManagementPath("SystemRestore");
                using var process = new ManagementClass(scope, path, new ObjectGetOptions());
                using var inParams = process.GetMethodParameters("CreateRestorePoint");
                inParams["Description"] = description;
                inParams["RestorePointType"] = 12;
                inParams["EventType"] = 100;

                using var outParams = process.InvokeMethod("CreateRestorePoint", inParams, null);
                uint code = Convert.ToUInt32(outParams["ReturnValue"]);
                return code == 0
                    ? (true, $"System Restore Point '{description}' created successfully.")
                    : (false, $"Windows returned code {code}. Enable System Protection on C: and run as Administrator.");
            }
            catch (Exception ex)
            {
                return (false, $"Restore Point requires Administrator privileges: {ex.Message}");
            }
        });
    }

    private void Load()
    {
        if (!File.Exists(_snapshotPath)) return;
        try
        {
            var list = JsonSerializer.Deserialize<List<TweakBackupRecord>>(File.ReadAllText(_snapshotPath));
            if (list is null) return;
            foreach (var item in list) _records[item.TweakId] = item;
        }
        catch { }
    }

    private void Save()
    {
        File.WriteAllText(_snapshotPath, JsonSerializer.Serialize(_records.Values.ToList(), _jsonOptions));
    }
}
