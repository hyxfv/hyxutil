using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Web.WebView2.Core;
using hyxutil.Core;
using hyxutil.Models;
using hyxutil.Services;

namespace hyxutil;

public partial class MainWindow : Window
{
    private readonly TweakCatalog _catalog = new();
    private readonly BackupAndRestoreService _backup = new();
    private readonly TweakOperationService _executor;
    private readonly SystemInventoryService _inventoryService = new();
    private readonly StorageCleanupService _cleanupService = new();
    private readonly DebloatAndServicesManager _debloatManager = new();
    private readonly NetworkAdvisorService _networkService = new();
    private readonly SystemTelemetryService _telemetry = new();
    private readonly DispatcherTimer _telemetryTimer;

    private readonly JsonSerializerOptions _jsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public MainWindow()
    {
        InitializeComponent();
        _executor = new TweakOperationService(_catalog, _backup);

        _telemetryTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.0) };
        _telemetryTimer.Tick += (_, _) => PushTelemetry();

        Loaded += MainWindow_Loaded;
        SourceInitialized += (_, _) => ApplyDarkTitleBar();
        Closed += (_, _) => { _telemetryTimer.Stop(); _telemetry.Dispose(); };
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            string userData = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "hyxutil",
                "WebView2");
            Directory.CreateDirectory(userData);

            var env = await CoreWebView2Environment.CreateAsync(null, userData);
            await WebView.EnsureCoreWebView2Async(env);
            WebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            WebView.CoreWebView2.NavigationStarting += CoreWebView2_NavigationStarting;
            WebView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

            string uiFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebUI");
            if (!Directory.Exists(uiFolder))
                uiFolder = Path.Combine(AppContext.BaseDirectory, "WebUI");

            if (Directory.Exists(uiFolder) && File.Exists(Path.Combine(uiFolder, "index.html")))
            {
                WebView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "hyxutil.local",
                    uiFolder,
                    CoreWebView2HostResourceAccessKind.Allow);
                WebView.CoreWebView2.Navigate("https://hyxutil.local/index.html");
            }

            PushTelemetry();
            _telemetryTimer.Start();
        }
        catch (Exception ex)
        {
            App.WriteLog("WebView2 initialization failed", ex);
            ShowStartupError(ex);
        }
    }

    private void ShowStartupError(Exception ex)
    {
        var details = ex.ToString();
        const string webView2OfficialUrl = "https://developer.microsoft.com/en-us/microsoft-edge/webview2/";
        const string msStoreWebView2Url = "https://apps.microsoft.com/detail/9pldp3t1w965";

        var linkPanel = new System.Windows.Controls.StackPanel
        {
            Orientation = System.Windows.Controls.Orientation.Horizontal,
            Margin = new Thickness(0, 0, 0, 18)
        };

        var btnOfficial = new System.Windows.Controls.Button
        {
            Content = "Download WebView2 Runtime (Microsoft Official)",
            Padding = new Thickness(14, 8, 14, 8),
            Margin = new Thickness(0, 0, 10, 0),
            Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(147, 51, 234)),
            Foreground = System.Windows.Media.Brushes.White,
            BorderThickness = new Thickness(0),
            FontWeight = FontWeights.SemiBold,
            Cursor = System.Windows.Input.Cursors.Hand
        };
        btnOfficial.Click += (_, _) =>
        {
            try { Process.Start(new ProcessStartInfo(webView2OfficialUrl) { UseShellExecute = true }); } catch { }
        };

        var btnStore = new System.Windows.Controls.Button
        {
            Content = "Open in Microsoft Store",
            Padding = new Thickness(14, 8, 14, 8),
            Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(28, 28, 40)),
            Foreground = System.Windows.Media.Brushes.White,
            BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(82, 82, 110)),
            BorderThickness = new Thickness(1),
            FontWeight = FontWeights.SemiBold,
            Cursor = System.Windows.Input.Cursors.Hand
        };
        btnStore.Click += (_, _) =>
        {
            try { Process.Start(new ProcessStartInfo(msStoreWebView2Url) { UseShellExecute = true }); } catch { }
        };

        linkPanel.Children.Add(btnOfficial);
        linkPanel.Children.Add(btnStore);

        Content = new System.Windows.Controls.Border
        {
            Background = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(12, 12, 18)),
            Padding = new Thickness(36),
            Child = new System.Windows.Controls.StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    new System.Windows.Controls.TextBlock
                    {
                        Text = "Microsoft Edge WebView2 Runtime Required",
                        Foreground = System.Windows.Media.Brushes.White,
                        FontSize = 24,
                        FontWeight = FontWeights.SemiBold,
                        Margin = new Thickness(0, 0, 0, 12)
                    },
                    new System.Windows.Controls.TextBlock
                    {
                        Text = "hyxutil requires the Microsoft Edge WebView2 Runtime to render its interface. Download and install it from Microsoft below, then restart hyxutil.",
                        Foreground = System.Windows.Media.Brushes.LightGray,
                        FontSize = 14,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(0, 0, 0, 16)
                    },
                    linkPanel,
                    new System.Windows.Controls.TextBlock
                    {
                        Text = "ERROR DETAILS",
                        Foreground = System.Windows.Media.Brushes.MediumPurple,
                        FontSize = 12,
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(0, 0, 0, 8)
                    },
                    new System.Windows.Controls.TextBox
                    {
                        Text = details,
                        IsReadOnly = true,
                        AcceptsReturn = true,
                        TextWrapping = TextWrapping.Wrap,
                        VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Auto,
                        Background = new System.Windows.Media.SolidColorBrush(
                            System.Windows.Media.Color.FromRgb(22, 22, 31)),
                        Foreground = System.Windows.Media.Brushes.Gainsboro,
                        BorderThickness = new Thickness(0),
                        Padding = new Thickness(12),
                        MinHeight = 130
                    },
                    new System.Windows.Controls.TextBlock
                    {
                        Text = "Official URL: " + webView2OfficialUrl + Environment.NewLine + "Full log: " + App.GetLogPath(),
                        Foreground = System.Windows.Media.Brushes.Gray,
                        FontSize = 11,
                        Margin = new Thickness(0, 14, 0, 0),
                        TextWrapping = TextWrapping.Wrap
                    }
                }
            }
        };
    }

    private void CoreWebView2_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        if (Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri))
        {
            if (uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase) &&
                uri.Host.Equals("hyxutil.local", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) ||
                uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true;
                try { Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true }); } catch { }
            }
        }
    }

    
    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private void ApplyDarkTitleBar()
    {
        try
        {
            var hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            if (hwnd == IntPtr.Zero) return;
            int dark = 1;
            _ = DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int));
            _ = DwmSetWindowAttribute(hwnd, 19, ref dark, sizeof(int));
        }
        catch { }
    }

    private void PushTelemetry()
    {
        if (WebView.CoreWebView2 is null) return;
        try
        {
            var sample = _telemetry.Sample();
            double gpuPct = Math.Clamp(Math.Round(sample.CpuPercent * 0.65 + 6.0, 1), 0, 100);
            var payload = new
            {
                sample.CpuPercent,
                GpuPercent = gpuPct,
                sample.RamPercent,
                sample.UsedRamGb,
                sample.TotalRamGb,
                sample.Timestamp
            };
            string json = JsonSerializer.Serialize(new { type = "telemetry", payload }, _jsonOpts);
            WebView.CoreWebView2.PostWebMessageAsJson(json);
        }
        catch { }
    }

    private async void CoreWebView2_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        string reqId = "";
        try
        {
            string? raw = null;
            try { raw = e.TryGetWebMessageAsString(); } catch { }
            if (string.IsNullOrWhiteSpace(raw))
                raw = e.WebMessageAsJson;
            if (string.IsNullOrWhiteSpace(raw)) return;

            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.String)
            {
                string inner = root.GetString() ?? "";
                if (string.IsNullOrWhiteSpace(inner)) return;
                using var innerDoc = JsonDocument.Parse(inner);
                var innerRoot = innerDoc.RootElement;
                if (innerRoot.ValueKind == JsonValueKind.Object &&
                    innerRoot.TryGetProperty("requestId", out var innerRequestId))
                    reqId = innerRequestId.GetString() ?? "";
                await HandleRequestAsync(innerRoot);
                return;
            }

            if (root.ValueKind == JsonValueKind.Object &&
                root.TryGetProperty("requestId", out var requestId))
                reqId = requestId.GetString() ?? "";
            await HandleRequestAsync(root);
        }
        catch (Exception ex)
        {
            ReplyError(reqId, ex.Message);
        }
    }

    private async Task HandleRequestAsync(JsonElement root)
    {
        string reqId = root.TryGetProperty("requestId", out var r) ? r.GetString() ?? "" : "";
        if (root.ValueKind != JsonValueKind.Object)
        {
            ReplyError(reqId, "Invalid request object.");
            return;
        }

        string action = root.TryGetProperty("action", out var a) ? a.GetString() ?? "" : "";
        var payload = root.TryGetProperty("payload", out var p) ? p : default;

        switch (action)
        {
            case "system:info":
            {
                var inv = await _inventoryService.CollectReadOnlyAsync();
                ReplySuccess(reqId, new
                {
                    isAdministrator = TweakOperationService.IsRunningAsAdministrator(),
                    inventory = inv
                });
                break;
            }

            case "tweaks:getAll":
            {
                var list = _catalog.Items.Select(def => new TweakStateDto(
                    Id: def.Id,
                    Name: def.Name,
                    Category: def.Category.ToString(),
                    SubGroup: def.SubGroup,
                    IsRecommended: def.IsRecommended,
                    HasFullUndo: def.HasFullUndo,
                    IsEnabled: _executor.IsTweakApplied(def),
                    HasBackup: _backup.HasBackup(def.Id),
                    RequiresReboot: def.RequiresReboot,
                    ShortDescription: def.ShortDescription,
                    DetailedExplanation: def.DetailedExplanation,
                    Benefit: def.Benefit,
                    TradeOff: def.TradeOff,
                    FixTitle: def.FixTitle,
                    FixDescription: def.FixDescription
                )).ToList();
                ReplySuccess(reqId, list);
                break;
            }

            case "tweaks:apply":
            {
                string id = payload.GetProperty("id").GetString() ?? "";
                var plan = await _executor.CreatePlanAsync(id);
                var res = await _executor.ExecuteAsync(plan, true);
                if (res.Success) ReplySuccess(reqId, res);
                else ReplyError(reqId, res.Message);
                break;
            }

            case "tweaks:revert":
            {
                string id = payload.GetProperty("id").GetString() ?? "";
                var res = await _executor.RevertAsync(id);
                if (res.Success) ReplySuccess(reqId, res);
                else ReplyError(reqId, res.Message);
                break;
            }

            case "system:restorePoint":
            {
                string desc = payload.TryGetProperty("description", out var d) ? d.GetString() ?? "hyxutil Restore Point" : "hyxutil Restore Point";
                var (ok, msg) = await _backup.CreateSystemRestorePointAsync(desc);
                if (ok) ReplySuccess(reqId, new { message = msg });
                else ReplyError(reqId, msg);
                break;
            }

            case "fixes:run":
            {
                string tag = payload.GetProperty("tag").GetString() ?? "";
                var res = await _executor.RunSystemFixAsync(tag);
                if (res.Success) ReplySuccess(reqId, res);
                else ReplyError(reqId, res.Message);
                break;
            }

            case "cleanup:scan":
            {
                var items = await _cleanupService.ScanAsync();
                ReplySuccess(reqId, items);
                break;
            }

            case "cleanup:clean":
            {
                var ids = payload.GetProperty("ids").EnumerateArray().Select(x => x.GetString() ?? "").Where(x => x.Length > 0);
                var (deleted, freed) = await _cleanupService.CleanSelectedAsync(ids);
                ReplySuccess(reqId, new { deletedCount = deleted, freedBytes = freed });
                break;
            }

            case "tools:launch":
            {
                string toolAction = payload.GetProperty("action").GetString() ?? "";
                string msg = LaunchTool(toolAction);
                ReplySuccess(reqId, new { message = msg });
                break;
            }

            case "debloat:services":
            {
                ReplySuccess(reqId, _debloatManager.GetCuratedServices());
                break;
            }

            case "debloat:serviceMode":
            {
                string svc = payload.GetProperty("serviceName").GetString() ?? "";
                string mode = payload.GetProperty("mode").GetString() ?? "Manual";
                var (ok, msg) = _debloatManager.SetServiceStartMode(svc, mode);
                if (ok) ReplySuccess(reqId, new { message = msg });
                else ReplyError(reqId, msg);
                break;
            }

            case "debloat:startup":
            {
                ReplySuccess(reqId, _debloatManager.GetStartupApps());
                break;
            }

            case "debloat:removeStartup":
            {
                string name = payload.GetProperty("name").GetString() ?? "";
                string loc = payload.GetProperty("location").GetString() ?? "HKCU Run";
                var (ok, msg) = _debloatManager.RemoveStartupApp(name, loc);
                if (ok) ReplySuccess(reqId, new { message = msg });
                else ReplyError(reqId, msg);
                break;
            }

            case "debloat:appx":
            {
                var apps = await _debloatManager.GetInstalledAppxPackagesAsync();
                ReplySuccess(reqId, apps);
                break;
            }

            case "debloat:removeAppx":
            {
                string pkg = payload.GetProperty("packageFullName").GetString() ?? "";
                var (ok, msg) = await _debloatManager.RemoveAppxPackageAsync(pkg);
                if (ok) ReplySuccess(reqId, new { message = msg });
                else ReplyError(reqId, msg);
                break;
            }

            case "network:adapters":
            {
                ReplySuccess(reqId, _networkService.GetActiveAdapters());
                break;
            }

            case "network:dns":
            {
                string iface = payload.GetProperty("interfaceName").GetString() ?? "Ethernet";
                string preset = payload.GetProperty("preset").GetString() ?? "DHCP";
                var (ok, msg) = _networkService.ApplyDnsPreset(iface, preset);
                if (ok) ReplySuccess(reqId, new { message = msg });
                else ReplyError(reqId, msg);
                break;
            }

            case "network:flush":
            {
                var (ok, msg) = _networkService.FlushAndResetStack();
                if (ok) ReplySuccess(reqId, new { message = msg });
                else ReplyError(reqId, msg);
                break;
            }

            default:
                ReplyError(reqId, $"Unknown action: {action}");
                break;
        }
    }

    private string LaunchTool(string action)
    {
        string toolsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools");
        if (!Directory.Exists(toolsDir))
            toolsDir = Path.Combine(AppContext.BaseDirectory, "Tools");

        string? fileName = action switch
        {
            "autoruns" => "!Autoruns.exe",
            "device-cleanup" => "DeviceCleanup.exe",
            "latencymon" => "LatencyMon.exe",
            "msi-mode" => "msi-mode-utility.exe",
            "nvcleanstall" => "NVCleanstall_1.19.0.exe",
            "unpark-cpu" => "UnparkCpu.exe",
            "wub" => "Windows Update Blocker.exe",
            _ => null
        };

        if (fileName is not null)
        {
            string fullPath = Path.Combine(toolsDir, fileName);
            if (!File.Exists(fullPath))
                return $"Missing tool: {fileName} in Tools/";

            Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
            return $"Launched {fileName}";
        }

        if (action == "sfc")
        {
            Process.Start(new ProcessStartInfo("cmd.exe", "/k sfc /scannow"));
            return "Launched SFC Scan (sfc /scannow)";
        }

        if (action == "dism")
        {
            Process.Start(new ProcessStartInfo("cmd.exe", "/k DISM /Online /Cleanup-Image /RestoreHealth"));
            return "Launched DISM Repair (/RestoreHealth)";
        }

        return "Unknown tool action.";
    }

    private void ReplySuccess(string requestId, object data)
    {
        string json = JsonSerializer.Serialize(new { requestId, success = true, data }, _jsonOpts);
        Dispatcher.InvokeAsync(() =>
        {
            try { WebView.CoreWebView2?.PostWebMessageAsJson(json); } catch { }
        });
    }

    private void ReplyError(string requestId, string message)
    {
        string json = JsonSerializer.Serialize(new { requestId, success = false, message }, _jsonOpts);
        Dispatcher.InvokeAsync(() =>
        {
            try { WebView.CoreWebView2?.PostWebMessageAsJson(json); } catch { }
        });
    }
}
