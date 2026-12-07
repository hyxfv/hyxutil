namespace hyxutil.Core;

public sealed class TweakCatalog
{
    public IReadOnlyList<TweakDefinition> Items { get; } = BuildCatalog();

    private static List<TweakDefinition> BuildCatalog()
    {
        var list = new List<TweakDefinition>();
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void AddItem(TweakDefinition def)
        {
            if (seenIds.Add(def.Id))
                list.Add(def);
        }

        void AddDword(string id, string name, TweakCategory cat, string sub, bool rec, bool undo,
            string desc, string detail, string benefit, string tradeoff, bool admin, bool reboot,
            string path, string valName, int applyVal, int restoreVal, string fixTitle, string fixDesc)
        {
            AddItem(new TweakDefinition(
                id, name, cat, sub, rec, undo, desc, detail, benefit, tradeoff,
                admin, reboot, TweakActionKind.RegistryDword, path, valName, applyVal, restoreVal, fixTitle, fixDesc));
        }

        void AddStr(string id, string name, TweakCategory cat, string sub, bool rec, bool undo,
            string desc, string detail, string benefit, string tradeoff, bool admin, bool reboot,
            string path, string valName, string applyVal, string restoreVal, string fixTitle, string fixDesc)
        {
            AddItem(new TweakDefinition(
                id, name, cat, sub, rec, undo, desc, detail, benefit, tradeoff,
                admin, reboot, TweakActionKind.RegistryString, path, valName, applyVal, restoreVal, fixTitle, fixDesc));
        }

        void AddSvc(string id, string name, TweakCategory cat, string sub, bool rec, bool undo,
            string desc, string detail, string benefit, string tradeoff,
            string svcName, int applyStart, int restoreStart, string fixTitle, string fixDesc)
        {
            AddItem(new TweakDefinition(
                id, name, cat, sub, rec, undo, desc, detail, benefit, tradeoff,
                true, false, TweakActionKind.ServiceStartup, svcName, "Start", applyStart, restoreStart, fixTitle, fixDesc));
        }

        void AddCustom(string id, string name, TweakCategory cat, string sub, bool rec, bool undo,
            string desc, string detail, string benefit, string tradeoff, bool admin, bool reboot,
            string path, string valName, object applyVal, object restoreVal, string fixTitle, string fixDesc)
        {
            AddItem(new TweakDefinition(
                id, name, cat, sub, rec, undo, desc, detail, benefit, tradeoff,
                admin, reboot, TweakActionKind.CustomHandler, path, valName, applyVal, restoreVal, fixTitle, fixDesc));
        }

        // =========================================================================
        // 1. GENERAL TWEAKS (55 Tweaks)
        // =========================================================================
        AddDword("gen-gamebar", "Disable Xbox Game Bar & Background DVR", TweakCategory.General, "Gaming & Overlay", true, true,
            "Disables GameDVR_Enabled to stop background capture hooks.",
            "Sets HKCU\\System\\GameConfigStore\\GameDVR_Enabled = 0.",
            "Reduces frame-time variance and background capture overhead.", "Win+G overlay will not open until restored.",
            false, false, @"HKCU\System\GameConfigStore", "GameDVR_Enabled", 0, 1,
            "Restore Game Bar & DVR", "Re-enables Xbox Game Bar and background capture.");

        AddDword("gen-appcapture", "Disable Windows App Capture Recording", TweakCategory.General, "Gaming & Overlay", true, true,
            "Disables AppCaptureEnabled in Windows GameDVR settings.",
            "Sets HKCU\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\GameDVR\\AppCaptureEnabled = 0.",
            "Prevents background video encoding hooks in DirectX games.", "Background clip recording is disabled.",
            false, false, @"HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", 0, 1,
            "Restore App Capture", "Re-enables AppCaptureEnabled.");

        AddDword("gen-sticky-keys", "Disable Sticky Keys Shortcut", TweakCategory.General, "Input & Keyboard", true, true,
            "Prevents the Sticky Keys popup when pressing Shift 5 times rapidly.",
            "Sets HKCU\\Control Panel\\Accessibility\\StickyKeys\\Flags = 506.",
            "Stops accidental alt-tab/popup interruptions during games.", "5x Shift shortcut no longer triggers Sticky Keys.",
            false, false, @"HKCU\Control Panel\Accessibility\StickyKeys", "Flags", 506, 510,
            "Restore Sticky Keys", "Restores default Sticky Keys hotkey behavior.");

        AddDword("gen-filter-keys", "Disable Filter Keys Shortcut", TweakCategory.General, "Input & Keyboard", true, true,
            "Disables accidental Filter Keys activation when holding Right Shift.",
            "Sets HKCU\\Control Panel\\Accessibility\\Keyboard Response\\Flags = 122.",
            "Prevents keyboard input delay triggers.", "Right-Shift hold shortcut is turned off.",
            false, false, @"HKCU\Control Panel\Accessibility\Keyboard Response", "Flags", 122, 126,
            "Restore Filter Keys", "Restores default Filter Keys shortcut.");

        AddDword("gen-toggle-keys", "Disable Toggle Keys Beep Shortcut", TweakCategory.General, "Input & Keyboard", true, true,
            "Disables Toggle Keys sound popup when holding NumLock.",
            "Sets HKCU\\Control Panel\\Accessibility\\ToggleKeys\\Flags = 58.",
            "Eliminates accidental Windows accessibility beeps.", "Holding NumLock will not trigger Toggle Keys.",
            false, false, @"HKCU\Control Panel\Accessibility\ToggleKeys", "Flags", 58, 62,
            "Restore Toggle Keys", "Restores Toggle Keys accessibility shortcut.");

        AddStr("gen-mouse-accel", "Disable Mouse Acceleration (1:1 Raw Pointer)", TweakCategory.General, "Input & Keyboard", true, true,
            "Disables Windows Enhance Pointer Precision curve for true 1:1 mouse movement.",
            "Sets MouseSpeed = 0 under HKCU\\Control Panel\\Mouse.",
            "Consistent muscle-memory aiming in FPS games.", "Cursor moves linearly without speed curve.",
            false, false, @"HKCU\Control Panel\Mouse", "MouseSpeed", "0", "1",
            "Restore Mouse Acceleration", "Re-enables Windows Enhance Pointer Precision.");

        AddDword("gen-transparency", "Disable Window Transparency Effects", TweakCategory.General, "Desktop & UI", true, true,
            "Turns off Acrylic/Mica blur compositing in Desktop Window Manager.",
            "Sets EnableTransparency = 0 under Personalize.",
            "Lower DWM GPU overhead and snappier window response.", "Taskbar/Start use solid dark background.",
            false, false, @"HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 0, 1,
            "Restore Transparency Effects", "Re-enables Windows transparency blur.");

        AddDword("gen-dark-mode-apps", "Enable System & App Dark Mode", TweakCategory.General, "Desktop & UI", true, true,
            "Sets Windows apps theme to dark mode.",
            "Sets AppsUseLightTheme = 0 under Personalize.",
            "Reduces eye strain and OLED power usage.", "Apps default to dark theme.",
            false, false, @"HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 0, 1,
            "Restore Light Theme", "Switches AppsUseLightTheme back to Light.");

        AddDword("gen-show-extensions", "Show File Extensions in Explorer", TweakCategory.General, "Explorer & Shell", true, true,
            "Displays known file extensions (.exe, .bat, .reg) in File Explorer.",
            "Sets HideFileExt = 0 under Explorer\\Advanced.",
            "Improves visibility and prevents disguised file extensions.", "File names include their extension suffix.",
            false, false, @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", 0, 1,
            "Hide File Extensions", "Hides known file extensions in Explorer.");

        AddDword("gen-show-hidden", "Show Hidden Files & Folders", TweakCategory.General, "Explorer & Shell", true, true,
            "Reveals hidden AppData and configuration folders in Explorer.",
            "Sets Hidden = 1 under Explorer\\Advanced.",
            "Makes inspecting config and leftover folders easier.", "Hidden folders appear slightly translucent.",
            false, false, @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "Hidden", 1, 2,
            "Hide Hidden Files", "Hides hidden files and folders again.");

        AddDword("gen-bing-search", "Disable Bing Web Results in Start Menu", TweakCategory.General, "Explorer & Shell", true, true,
            "Stops Start Menu search from sending keystrokes to Bing web search.",
            "Sets DisableSearchBoxSuggestions = 1 under Policies\\Microsoft\\Windows\\Explorer.",
            "Instant local Start Menu search and better privacy.", "Web search results no longer appear inside Start.",
            false, false, @"HKCU\Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", 1, 0,
            "Restore Bing Search in Start", "Re-enables web search suggestions in Start.");

        AddDword("gen-widgets", "Disable Windows 11 Widgets / News Feed", TweakCategory.General, "Desktop & UI", true, true,
            "Disables background WebView news & weather widgets on the taskbar.",
            "Sets AllowNewsAndInterests = 0 under Policies\\Microsoft\\Dsh.",
            "Frees background RAM and network polling.", "Taskbar Widgets board is disabled.",
            true, false, @"HKLM\SOFTWARE\Policies\Microsoft\Dsh", "AllowNewsAndInterests", 0, 1,
            "Restore Windows Widgets", "Re-enables Windows Widgets / News feed.");

        AddDword("gen-copilot", "Disable Windows Copilot Button & Policy", TweakCategory.General, "Windows AI", true, true,
            "Turns off Windows Copilot integration via policy.",
            "Sets TurnOffWindowsCopilot = 1 under Policies\\Microsoft\\Windows\\WindowsCopilot.",
            "Removes background Copilot shell hooks.", "Copilot sidebar button is removed.",
            false, false, @"HKCU\Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 1, 0,
            "Restore Windows Copilot", "Re-enables Windows Copilot.");

        AddDword("gen-recall", "Disable Windows AI Recall Snapshots", TweakCategory.General, "Windows AI", true, true,
            "Disables AI screen snapshot indexing via policy.",
            "Sets DisableAIDataAnalysis = 1 under Policies\\Microsoft\\Windows\\WindowsAI.",
            "Prevents continuous background screen capture and disk writes.", "Windows Recall AI history is disabled.",
            true, false, @"HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", 1, 0,
            "Restore Windows AI Recall", "Allows Windows AI data analysis.");

        AddDword("gen-telemetry", "Disable Microsoft Diagnostic Telemetry", TweakCategory.General, "Privacy & Telemetry", true, true,
            "Sets AllowTelemetry policy to 0 (Security/Off).",
            "Configures HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\DataCollection\\AllowTelemetry = 0.",
            "Cuts background diagnostic data collection.", "Feedback Hub diagnostics require telemetry enabled.",
            true, false, @"HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0, 1,
            "Restore Telemetry", "Clears AllowTelemetry policy override.");

        AddDword("gen-advertising-id", "Disable Windows Advertising ID", TweakCategory.General, "Privacy & Telemetry", true, true,
            "Prevents apps from using your cross-app advertising identifier.",
            "Sets Enabled = 0 under AdvertisingInfo.",
            "Stops targeted ad profiling across UWP apps.", "Apps receive generic non-personalized ads.",
            false, false, @"HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", 0, 1,
            "Restore Advertising ID", "Re-enables Windows Advertising ID.");

        AddDword("gen-tailored-exp", "Disable Tailored Experiences", TweakCategory.General, "Privacy & Telemetry", true, true,
            "Stops Microsoft from using diagnostic data for personalized tips and ads.",
            "Sets TailoredExperiencesWithDiagnosticDataEnabled = 0 under Privacy.",
            "Reduces lock-screen and Start menu promotional tips.", "Promotional recommendations are disabled.",
            false, false, @"HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 0, 1,
            "Restore Tailored Experiences", "Re-enables Tailored Experiences.");

        AddDword("gen-activity-history", "Disable Windows Activity History Timeline", TweakCategory.General, "Privacy & Telemetry", true, true,
            "Stops Windows from logging app/file activity history.",
            "Sets EnableActivityFeed = 0 under Policies\\Microsoft\\Windows\\System.",
            "Reduces background database writes and cloud sync.", "Timeline activity sync is disabled.",
            true, false, @"HKLM\SOFTWARE\Policies\Microsoft\Windows\System", "EnableActivityFeed", 0, 1,
            "Restore Activity History", "Re-enables Activity History feed.");

        AddDword("gen-rdp-unsigned", "Disable RDP Unsigned File Warnings", TweakCategory.General, "Remote & Admin", false, true,
            "Suppresses publisher verification warnings when launching unsigned .rdp files.",
            "Sets AuthenticationLevelOverride = 0 under Terminal Server Client.",
            "Streamlines launching local Hyper-V / lab RDP shortcuts.", "Unsigned RDP files launch without extra prompt.",
            false, false, @"HKCU\Software\Microsoft\Terminal Server Client", "AuthenticationLevelOverride", 0, 1,
            "Restore RDP Unsigned Warnings", "Restores RDP publisher security prompts.");

        AddDword("gen-hibernation", "Disable Hibernation & Fast Startup", TweakCategory.General, "Power & Boot", false, true,
            "Removes hiberfil.sys and disables hybrid Fast Startup.",
            "Runs powercfg /hibernate off and sets HiberbootEnabled = 0.",
            "Frees 4–16 GB of disk space and guarantees clean kernel boots.", "Hibernate option is removed from Power menu.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Power", "HiberbootEnabled", 0, 1,
            "Restore Hibernation", "Re-enables hiberfil.sys and Fast Startup.");

        AddStr("gen-menu-delay", "Zero Menu Show Delay (Instant UI Menus)", TweakCategory.General, "Desktop & UI", true, true,
            "Removes the 400ms hover delay before cascading menus open.",
            "Sets MenuShowDelay = 0 under HKCU\\Control Panel\\Desktop.",
            "Makes classic context menus feel instantaneous.", "Submenus open immediately on hover.",
            false, false, @"HKCU\Control Panel\Desktop", "MenuShowDelay", "0", "400",
            "Restore Default Menu Delay", "Resets MenuShowDelay back to 400ms.");

        AddDword("gen-end-task-taskbar", "Enable 'End Task' on Taskbar Right-Click", TweakCategory.General, "Desktop & UI", true, true,
            "Adds a direct 'End task' button to taskbar icon context menus in Windows 11.",
            "Sets TaskbarEndTask = 1 under Explorer\\Advanced\\TaskbarDeveloperSettings.",
            "Close frozen games or apps without opening Task Manager.", "Adds an extra item to taskbar right-click menus.",
            false, false, @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced\TaskbarDeveloperSettings", "TaskbarEndTask", 1, 0,
            "Disable Taskbar End Task", "Removes End Task from taskbar right-click menu.");

        AddDword("gen-delivery-opt", "Disable Delivery Optimization P2P", TweakCategory.General, "Updates & Store", true, true,
            "Stops Windows Update from uploading update chunks to internet peers.",
            "Sets DODownloadMode = 0 under Policies\\Microsoft\\Windows\\DeliveryOptimization.",
            "Prevents background upload bandwidth spikes.", "LAN peer update sharing is disabled.",
            true, false, @"HKLM\SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization", "DODownloadMode", 0, 1,
            "Restore Delivery Optimization", "Re-enables peer-assisted update downloads.");

        AddDword("gen-driver-updates-wu", "Exclude Drivers from Windows Update", TweakCategory.General, "Updates & Store", true, true,
            "Stops Windows Update from overwriting your custom NVIDIA/AMD/Intel GPU drivers.",
            "Sets ExcludeWUDriversInQualityUpdate = 1 under WindowsUpdate.",
            "Protects clean-installed GPU drivers from automatic downgrades.", "Drivers must be updated manually or via vendor app.",
            true, false, @"HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate", "ExcludeWUDriversInQualityUpdate", 1, 0,
            "Allow WU Driver Updates", "Allows Windows Update to install hardware drivers.");

        // =========================================================================
        // 2. HARDWARE TWEAKS (hyx.pow, hyx.nip, NVIDIA, AMD, Intel, Display)
        // =========================================================================
        AddCustom("hw-hyx-powerplan", "Apply Custom Power Plan", TweakCategory.Hardware, "Power & Profiles", true, true,
            "Imports and activates your custom power plan via powercfg.",
            "Runs powercfg /import on TweaksData\\hyx.pow and sets it active.",
            "Applies your custom power policy and CPU/sleep tuning.", "Switches active Windows power plan.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "HyxPowApplied", 1, 0,
            "Restore Balanced Power Plan", "Switches active power scheme back to Balanced.");

        AddCustom("hw-hyx-nvidia-nip", "Apply Custom NVIDIA Profile", TweakCategory.Hardware, "NVIDIA Profile Inspector", true, true,
            "Applies your custom NVIDIA profile using NVIDIA Profile Inspector.",
            "Executes NVIDIA Inspector / NVCleanstall with TweaksData\\hyx.nip.",
            "Applies your custom NVIDIA driver profile settings in one click.", "Requires NVIDIA GPU and Inspector binary in Tools/.",
            true, false, @"HKLM\SOFTWARE\NVIDIA Corporation\Global\NVTweak", "HyxNipApplied", 1, 0,
            "Restore NVIDIA Driver Defaults", "Clears custom profile marker.");

        AddDword("hw-hags", "Enable Hardware-Accelerated GPU Scheduling (HAGS)", TweakCategory.Hardware, "General GPU", true, true,
            "Offloads GPU frame scheduling from CPU threads to dedicated VRAM hardware.",
            "Sets HwSchMode = 2 under Control\\GraphicsDrivers.",
            "Lowers submission latency and enables Frame Generation.", "Requires reboot.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", 2, 1,
            "Restore Default GPU Scheduling", "Resets HwSchMode to 1.");

        AddDword("hw-gamemode", "Enable Windows Game Mode", TweakCategory.Hardware, "General GPU", true, true,
            "Prioritizes foreground game threads and suppresses background update restarts.",
            "Sets AutoGameModeEnabled = 1 under HKCU\\Software\\Microsoft\\GameBar.",
            "Improves frame-time consistency during play.", "Background tasks get less CPU time while gaming.",
            false, false, @"HKCU\Software\Microsoft\GameBar", "AutoGameModeEnabled", 1, 1,
            "Restore Default Game Mode", "Resets AutoGameModeEnabled to default.");

        AddDword("hw-mpo", "Disable Multi-Plane Overlay (MPO)", TweakCategory.Hardware, "General GPU", false, true,
            "Workaround for black-screen flickering or alt-tab stutter on multi-monitor setups.",
            "Sets OverlayTestMode = 5 under HKLM\\SOFTWARE\\Microsoft\\Windows\\Dwm.",
            "Fixes MPO driver flicker on mixed refresh-rate monitors.", "Slightly higher DWM windowed composition cost.",
            true, true, @"HKLM\SOFTWARE\Microsoft\Windows\Dwm", "OverlayTestMode", 5, 0,
            "Restore Multi-Plane Overlay", "Removes OverlayTestMode override.");

        AddDword("hw-gpu-msi", "Enable GPU Message Signaled Interrupts (MSI Mode)", TweakCategory.Hardware, "General GPU", true, true,
            "Switches detected PCIe GPU controllers from legacy line-based IRQs to low-latency MSI interrupts.",
            "Sets MSISupported = 1 on active PCI\\VEN_* display adapters.",
            "Lower DPC/ISR interrupt latency for NVIDIA, AMD, and Intel GPUs.", "Requires reboot to apply interrupt mode.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HyxGpuMsiApplied", 1, 0,
            "Restore GPU MSI Default", "Reverts MSI interrupt override flag.");

        AddSvc("hw-gpu-energydrv", "Disable GPU Energy Driver Service (GpuEnergyDrv)", TweakCategory.Hardware, "General GPU", false, true,
            "Disables background GPU energy telemetry sampling driver.",
            "Sets HKLM\\SYSTEM\\CurrentControlSet\\Services\\GpuEnergyDrv\\Start = 4.",
            "Eliminates periodic GPU power telemetry polling.", "Per-app GPU power usage stats in Task Manager stop updating.",
            "GpuEnergyDrv", 4, 2, "Restore GpuEnergyDrv", "Restores GpuEnergyDrv startup mode.");

        // --- NVIDIA ---
        AddSvc("nv-telemetry-svc", "NVIDIA: Disable NvTelemetryContainer Service", TweakCategory.Hardware, "NVIDIA", true, true,
            "Stops and disables the NVIDIA Telemetry Container background service.",
            "Sets HKLM\\SYSTEM\\CurrentControlSet\\Services\\NvTelemetryContainer\\Start = 4.",
            "Eliminates background NVIDIA telemetry CPU/network activity.", "NVIDIA telemetry reporting is disabled.",
            "NvTelemetryContainer", 4, 2, "Restore NVIDIA Telemetry Service", "Sets NvTelemetryContainer back to Automatic.");

        AddDword("nv-driver-telemetry", "NVIDIA: Disable Driver SendTelemetryData & FTS", TweakCategory.Hardware, "NVIDIA", true, true,
            "Disables nvlddmkm SendTelemetryData and NvControlPanel2 telemetry opt-in.",
            "Sets SendTelemetryData = 0 and OptInOrOutPreference = 0.",
            "Stops driver-level telemetry collection.", "NVIDIA telemetry opt-in is cleared.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm\Global\Startup", "SendTelemetryData", 0, 1,
            "Restore NVIDIA Driver Telemetry", "Restores SendTelemetryData to 1.");

        AddDword("nv-dpc-per-core", "NVIDIA: Enable Per-CPU-Core DPC (RmGpsPsEnablePerCpuCoreDpc)", TweakCategory.Hardware, "NVIDIA", true, true,
            "Distributes NVIDIA driver Deferred Procedure Calls across CPU cores instead of saturating Core 0.",
            "Sets RmGpsPsEnablePerCpuCoreDpc = 1 on nvlddmkm and GraphicsDrivers.",
            "Reduces Core 0 DPC spikes and audio/frame micro-stutter on multi-core CPUs.", "Slightly higher multi-core wakeups.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm", "RmGpsPsEnablePerCpuCoreDpc", 1, 0,
            "Restore NVIDIA DPC Default", "Resets RmGpsPsEnablePerCpuCoreDpc to 0.");

        AddDword("nv-disable-preemption", "NVIDIA: Disable GPU Context & Shader Preemption", TweakCategory.Hardware, "NVIDIA", false, true,
            "Disables driver mid-buffer and CUDA context preemption in nvlddmkm and GraphicsDrivers\\Scheduler.",
            "Sets DisablePreemption = 1, DisableCudaContextPreemption = 1, and EnablePreemption = 0.",
            "Prevents mid-frame GPU context switching stalls in competitive games.", "Desktop/background GPU tasks yield less smoothly during 100% GPU load.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm", "DisablePreemption", 1, 0,
            "Restore NVIDIA GPU Preemption", "Re-enables standard GPU preemption.");

        AddDword("nv-powermizer", "NVIDIA: Force PowerMizer Maximum Performance", TweakCategory.Hardware, "NVIDIA", false, true,
            "Locks NVIDIA PowerMizer AC performance state to P0 (Prefer Maximum Performance).",
            "Sets PowerMizerEnable = 1, PowerMizerLevel = 1, PowerMizerLevelAC = 1, PerfLevelSrc = 8738.",
            "Eliminates GPU boost clock downclocking drops during light scenes.", "Higher idle GPU clocks and power draw.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "PowerMizerLevelAC", 1, 0,
            "Restore NVIDIA Adaptive PowerMizer", "Resets PowerMizerLevelAC to adaptive.");

        AddDword("nv-dynamic-pstate", "NVIDIA: Disable Dynamic P-State Switching", TweakCategory.Hardware, "NVIDIA", false, true,
            "Prevents NVIDIA driver from dropping P-states between frames.",
            "Sets DisableDynamicPstate = 1 on the active PCIe display class key.",
            "Zero clock-ramp latency during sudden GPU load spikes.", "GPU stays at higher voltage/frequency at idle.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "DisableDynamicPstate", 1, 0,
            "Restore NVIDIA Dynamic P-States", "Re-enables dynamic P-state power saving.");

        AddDword("nv-display-powersaving", "NVIDIA: Disable Display Power Saving", TweakCategory.Hardware, "NVIDIA", true, true,
            "Disables NVIDIA NVTweak DisplayPowerSaving backlight/panel throttling.",
            "Sets DisplayPowerSaving = 0 in nvlddmkm\\Global\\NVTweak and NVIDIA Corporation\\Global\\NVTweak.",
            "Prevents brightness/gamma shifts and panel wake latency.", "Slightly higher laptop panel power draw.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm\Global\NVTweak", "DisplayPowerSaving", 0, 1,
            "Restore NVIDIA Display Power Saving", "Re-enables DisplayPowerSaving.");

        AddDword("nv-hdcp-disable", "NVIDIA: Disable HDCP Handshake Overhead (RMHdcpKeyglobZero)", TweakCategory.Hardware, "NVIDIA", false, true,
            "Disables High-bandwidth Digital Content Protection polling on display outputs.",
            "Sets RMHdcpKeyglobZero = 1 on the display driver class.",
            "Faster alt-tab and resolution switching on some monitors.", "DRM-protected 4K streaming apps (Netflix/Blu-ray) require HDCP enabled.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "RMHdcpKeyglobZero", 1, 0,
            "Restore NVIDIA HDCP", "Re-enables HDCP display content protection.");

        AddDword("nv-write-combining", "NVIDIA: Disable Write Combining", TweakCategory.Hardware, "NVIDIA", false, true,
            "Sets DisableWriteCombining = 1 on nvlddmkm and GraphicsDrivers.",
            "Configures DisableWriteCombining = 1 across graphics scheduler keys.",
            "Can reduce CPU-to-GPU buffer stalls on certain systems.", "May reduce sequential PCIe write bandwidth on some workloads.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm", "DisableWriteCombining", 1, 0,
            "Restore Write Combining", "Re-enables default GPU write combining.");

        AddDword("nv-post-l2-compression", "NVIDIA: Disable Post-L2 Compression & Registry Caching", TweakCategory.Hardware, "NVIDIA", false, true,
            "Sets RMDisablePostL2Compression = 1 and RmDisableRegistryCaching = 1.",
            "Applies low-level Resource Manager flags under GraphicsDrivers.",
            "Bypasses post-L2 compression passes.", "Increases VRAM bandwidth usage.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "RMDisablePostL2Compression", 1, 0,
            "Restore Post-L2 Compression", "Resets RMDisablePostL2Compression to 0.");

        AddDword("nv-low-latency-class", "NVIDIA / Display Class: Low-Latency D3 & VRR Tuning", TweakCategory.Hardware, "NVIDIA", false, true,
            "Sets D3PCLatency = 1, LOWLATENCY = 1, Node3DLowLatency = 1, and VRDirect/VRR margin values to 1.",
            "Configures low-latency display class keys under {4d36e968-e325-11ce-bfc1-08002be10318}\\0000.",
            "Minimizes display transition and VRR cursor latency.", "Reduces deep display idle power savings.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "Node3DLowLatency", 1, 0,
            "Restore Display Class Latency Defaults", "Resets Node3DLowLatency to default.");

        // --- AMD ---
        AddSvc("amd-crash-defender", "AMD: Disable Crash Defender Service", TweakCategory.Hardware, "AMD", true, true,
            "Disables the background AMD Crash Defender telemetry/crash service.",
            "Sets Start = 4 on AMD Crash Defender Service.",
            "Reduces background AMD daemon CPU wakeups.", "Background AMD crash reporter is disabled.",
            "AMD Crash Defender Service", 4, 2, "Restore AMD Crash Defender", "Sets AMD Crash Defender Service back to Automatic.");

        AddSvc("amd-external-events", "AMD: Set External Events Utility to Manual", TweakCategory.Hardware, "AMD", false, true,
            "Changes AMD External Events Utility from Automatic to Manual startup.",
            "Sets Start = 3 on AMD External Events Utility.",
            "Prevents unnecessary hotkey/display event polling if unused.", "Radeon hotkey overlays may require service running.",
            "AMD External Events Utility", 3, 2, "Restore AMD External Events", "Sets AMD External Events Utility back to Automatic.");

        AddDword("amd-ulps-disable", "AMD: Disable ULPS (Ultra Low Power State)", TweakCategory.Hardware, "AMD", true, true,
            "Prevents AMD Radeon GPUs from entering deep sleep states that cause clock/stutter spikes.",
            "Sets EnableUlps = 0 under display adapter class {4d36e968-e325-11ce-bfc1-08002be10318}\\0000.",
            "Eliminates Radeon wake-from-sleep stutter and black-screen delays.", "Slightly higher idle GPU power draw.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "EnableUlps", 0, 1,
            "Restore AMD ULPS", "Re-enables AMD Ultra Low Power State.");

        AddDword("amd-compute-preemption", "AMD: Disable KMD Compute Preemption", TweakCategory.Hardware, "AMD", false, true,
            "Disables kernel-mode driver compute preemption on AMD Radeon adapters.",
            "Sets KMD_EnableComputePreemption = 0 on the AMD display class key.",
            "Reduces shader preemption overhead in games.", "Compute workloads yield less granularly.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "KMD_EnableComputePreemption", 0, 1,
            "Restore AMD Compute Preemption", "Re-enables KMD_EnableComputePreemption.");

        AddDword("amd-chill-off", "AMD: Disable Radeon Chill Global Cap", TweakCategory.Hardware, "AMD", false, true,
            "Ensures Radeon Chill dynamic FPS limiter is disabled in registry.",
            "Sets ChillEnabled = 0 under display class 0000.",
            "Prevents dynamic frame-rate throttling during low mouse movement.", "GPU runs at uncapped FPS.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "ChillEnabled", 0, 0,
            "Restore AMD Chill Default", "Resets ChillEnabled flag.");

        AddDword("amd-shader-cache-on", "AMD: Force Radeon Shader Cache Always On", TweakCategory.Hardware, "AMD", true, true,
            "Forces AMD shader cache mode to Always On instead of AMD Optimized.",
            "Sets ShaderCache = 2 (hex 0x3200) under display class 0000.",
            "Eliminates shader compilation stutter in DX11/DX12 games.", "Uses slightly more SSD space for shader cache.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "ShaderCache", 2, 1,
            "Restore AMD Shader Cache Default", "Resets AMD ShaderCache to default.");

        // --- Intel ---
        AddDword("intel-cabc-disable", "Intel: Disable Display Power Saving (CABC / DPST)", TweakCategory.Hardware, "Intel", true, true,
            "Disables Intel Content Adaptive Brightness Control that auto-dims dark scenes.",
            "Sets EnableCABC = 0 on display adapter class 0000.",
            "Prevents distracting screen brightness/contrast shifts in games and videos.", "Slightly higher battery draw on laptops.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "EnableCABC", 0, 1,
            "Restore Intel Display Power Saving", "Re-enables Intel CABC.");

        AddDword("intel-ppm-watchdog", "Intel: Disable IntelPPM ACPI/AMLI Firmware Watchdogs", TweakCategory.Hardware, "Intel", false, true,
            "Disables AcpiFirmwareWatchDog and AmliWatchdogAction in intelppm\\Parameters.",
            "Sets AcpiFirmwareWatchDog = 0 and AmliWatchdogAction = 0.",
            "Reduces periodic ACPI watchdog polling overhead on Intel processors.", "ACPI firmware watchdog diagnostics are disabled.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Services\intelppm\Parameters", "AcpiFirmwareWatchDog", 0, 1,
            "Restore IntelPPM Watchdogs", "Re-enables AcpiFirmwareWatchDog.");

        AddDword("intel-psr-disable", "Intel: Disable Panel Self Refresh (PSR)", TweakCategory.Hardware, "Intel", true, true,
            "Disables Intel iGPU Panel Self Refresh to fix eDP laptop screen micro-stutter.",
            "Sets DisablePSR = 1 under display class 0000.",
            "Fixes 1-second desktop/cursor freeze stutter on Intel laptops.", "Slightly higher idle panel power draw.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "DisablePSR", 1, 0,
            "Restore Intel Panel Self Refresh", "Re-enables Intel PSR.");

        AddSvc("intel-telemetry-svc", "Intel: Disable Intel Graphics Command Center Telemetry", TweakCategory.Hardware, "Intel", true, true,
            "Disables Intel(R) Capability Licensing / Telemetry background service.",
            "Sets Start = 4 on IntelGraphicsSoftwareService if installed.",
            "Frees background RAM and telemetry tasks.", "Intel Graphics Command Center background tray service stops.",
            "IntelGraphicsSoftwareService", 4, 2, "Restore Intel Graphics Service", "Restores IntelGraphicsSoftwareService.");

        // --- Display & Power Latency ---
        AddDword("hw-display-postproc", "Optimize DisplayPostProcessing MMCSS Priority", TweakCategory.Hardware, "Display & Latency", true, true,
            "Sets GPU Priority = 18, Priority = 8, Scheduling Category = High, and Latency Sensitive = True.",
            "Configures Multimedia\\SystemProfile\\Tasks\\DisplayPostProcessing.",
            "Prioritizes display composition threads for lower frame latency.", "Higher priority for DWM post-processing tasks.",
            true, false, @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\DisplayPostProcessing", "GPU Priority", 18, 8,
            "Restore DisplayPostProcessing Default", "Resets DisplayPostProcessing MMCSS priority.");

        AddDword("hw-monitor-latency", "Zero Monitor & GraphicsDrivers Latency Tolerance", TweakCategory.Hardware, "Display & Latency", false, true,
            "Sets MonitorLatencyTolerance = 0 and MonitorRefreshLatencyTolerance = 0 across GraphicsDrivers.",
            "Sets zero latency tolerance on GraphicsDrivers and GraphicsDrivers\\Power.",
            "Prevents display controller from entering slow refresh transition states.", "Slightly higher GPU idle power draw.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "MonitorLatencyTolerance", 0, 1,
            "Restore Monitor Latency Tolerance", "Resets MonitorLatencyTolerance to 1.");

        AddDword("hw-power-latency-matrix", "Enable Low-Latency Power & D3 Transition Matrix", TweakCategory.Hardware, "Display & Latency", false, true,
            "Applies ExitLatency = 1, HighPerformance = 1, MinimumThrottlePercent = 0, and D3TransitionLatency = 0.",
            "Writes the full low-latency tolerance keys under HKLM\\SYSTEM\\CurrentControlSet\\Control\\Power.",
            "Eliminates CPU/PCIe D-state wake latency spikes.", "Higher idle power consumption; not recommended for laptops on battery.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "HighPerformance", 1, 0,
            "Restore Power Latency Defaults", "Resets Control\\Power latency overrides.");

        AddDword("hw-connected-standby", "Disable Modern Connected Standby (CsEnabled = 0)", TweakCategory.Hardware, "Display & Latency", false, true,
            "Disables S0 Low Power Idle / Connected Standby background wakeups.",
            "Sets CsEnabled = 0 and EnergyEstimationEnabled = 0 under Control\\Power.",
            "Stops background network activity during sleep.", "Modern Standby instant wake is disabled.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "CsEnabled", 0, 1,
            "Restore Connected Standby", "Re-enables CsEnabled = 1.");

        // =========================================================================
        // 3. DEBLOATER TWEAKS
        // =========================================================================
        AddSvc("deb-svc-bundle", "Services: Set 5 Non-Essential Services to Manual/Disabled", TweakCategory.Debloater, "Windows Services", true, true,
            "Sets CscService, DiagTrack, and SharedAccess to Disabled, and MapsBroker & StorSvc to Manual.",
            "Configures CscService=4, DiagTrack=4, SharedAccess=4, MapsBroker=3, StorSvc=3.",
            "Cuts background RAM and service overhead without breaking Windows.", "Offline Files, ICS hotspot, and telemetry are disabled.",
            "CscService", 4, 3, "Restore 5 Essential Services", "Restores CscService, DiagTrack, MapsBroker, StorSvc, and SharedAccess.");

        AddSvc("deb-svc-csc", "Service: Disable Offline Files (CscService)", TweakCategory.Debloater, "Windows Services", true, true,
            "Disables network Offline Files caching service.",
            "Sets HKLM\\SYSTEM\\CurrentControlSet\\Services\\CscService\\Start = 4.",
            "Safe to disable if you don't sync SMB network shares offline.", "Offline network folder sync is disabled.",
            "CscService", 4, 3, "Restore CscService", "Sets CscService back to Manual.");

        AddSvc("deb-svc-diagtrack", "Service: Disable Connected User Experiences & Telemetry (DiagTrack)", TweakCategory.Debloater, "Windows Services", true, true,
            "Stops and disables the main Windows telemetry upload service.",
            "Sets DiagTrack Start = 4 and stops the service.",
            "Eliminates background telemetry CPU/network usage.", "Some Windows diagnostic feedback features stop working.",
            "DiagTrack", 4, 2, "Restore DiagTrack Service", "Sets DiagTrack back to Automatic and starts it.");

        AddSvc("deb-svc-maps", "Service: Set Downloaded Maps Manager (MapsBroker) to Manual", TweakCategory.Debloater, "Windows Services", true, true,
            "Prevents offline maps background updates from running at boot.",
            "Sets MapsBroker Start = 3 (Manual).",
            "Saves background memory when offline maps aren't used.", "Windows Maps downloads maps only when opened.",
            "MapsBroker", 3, 2, "Restore MapsBroker", "Sets MapsBroker back to Automatic.");

        AddSvc("deb-svc-storsvc", "Service: Set Storage Service (StorSvc) to Manual", TweakCategory.Debloater, "Windows Services", true, true,
            "Switches Storage Service from Automatic to Manual trigger startup.",
            "Sets StorSvc Start = 3 (Manual — never disable completely).",
            "Starts on demand when opening Storage settings.", "Storage Sense triggers on demand.",
            "StorSvc", 3, 2, "Restore StorSvc", "Sets StorSvc back to Automatic.");

        AddSvc("deb-svc-sharedaccess", "Service: Disable Internet Connection Sharing (SharedAccess)", TweakCategory.Debloater, "Windows Services", true, true,
            "Disables ICS / Mobile Hotspot routing service.",
            "Sets SharedAccess Start = 4 (Disabled).",
            "Safe to disable if you don't share your PC's internet via hotspot.", "Windows Mobile Hotspot feature will not start.",
            "SharedAccess", 4, 3, "Restore SharedAccess", "Sets SharedAccess back to Manual.");

        AddSvc("deb-svc-spooler", "Service: Disable Print Spooler (Spooler)", TweakCategory.Debloater, "Windows Services", false, true,
            "Disables Print Spooler if you have no physical or virtual PDF printer.",
            "Sets Spooler Start = 4 (Disabled) and stops the service.",
            "Frees RAM and eliminates Print Spooler attack surface.", "Printing and 'Microsoft Print to PDF' will not work until restored.",
            "Spooler", 4, 2, "Restore Print Spooler", "Sets Spooler back to Automatic and starts it.");

        AddSvc("deb-svc-wsearch", "Service: Disable Windows Search Indexing (WSearch)", TweakCategory.Debloater, "Windows Services", false, true,
            "Stops and disables background file content indexing.",
            "Sets WSearch Start = 4 (Disabled).",
            "Eliminates background disk indexing activity.", "File searches in Explorer/Start become slower.",
            "WSearch", 4, 2, "Restore Windows Search Indexing", "Sets WSearch back to Automatic and starts it.");

        AddSvc("deb-svc-xbox-all", "Services: Disable Xbox Live Auth, GameSave & Accessory Services", TweakCategory.Debloater, "Xbox & Gaming", false, true,
            "Sets XblAuthManager, XblGameSave, XboxGipSvc, and XboxNetApiSvc to Disabled (4).",
            "Disables all 4 background Xbox Live helper services.",
            "Stops Xbox background services when you don't use Xbox App / Game Pass.", "Xbox App sign-in, cloud saves, and Game Bar stop working.",
            "XblAuthManager", 4, 3, "Restore Xbox Services", "Restores Xbox Live services to Manual.");

        AddSvc("deb-svc-fax", "Service: Disable Legacy Fax Service", TweakCategory.Debloater, "Windows Services", true, true,
            "Disables legacy Windows Fax service.",
            "Sets Fax Start = 4 (Disabled).",
            "Removes unused legacy telephony service.", "Windows Fax and Scan cannot send faxes.",
            "Fax", 4, 3, "Restore Fax Service", "Sets Fax service back to Manual.");

        AddSvc("deb-svc-wer", "Service: Disable Windows Error Reporting (WerSvc)", TweakCategory.Debloater, "Windows Services", true, true,
            "Stops Windows from packaging and uploading crash reports in the background.",
            "Sets WerSvc Start = 4 (Disabled).",
            "Prevents post-crash disk and upload hangs.", "Crash dumps are not sent to Microsoft.",
            "WerSvc", 4, 3, "Restore Error Reporting", "Sets WerSvc back to Manual.");

        AddSvc("deb-svc-sysmain", "Service: Disable SysMain (Superfetch)", TweakCategory.Debloater, "Windows Services", false, true,
            "Stops SysMain from preloading frequently used apps into RAM.",
            "Sets SysMain Start = 4 (Disabled).",
            "Reduces background RAM/disk preloading on NVMe SSDs.", "Cold app launches may be slower on SATA SSDs/HDDs.",
            "SysMain", 4, 2, "Restore SysMain Service", "Sets SysMain back to Automatic.");

        AddCustom("deb-onedrive", "Microsoft OneDrive: Uninstall & Remove (With Restore Option)", TweakCategory.Debloater, "Microsoft Apps", false, true,
            "Runs OneDrive's official uninstaller and hides OneDrive Explorer integration without deleting user files.",
            "Executes OneDriveSetup.exe /uninstall and sets DisableFileSyncNGSC = 1.",
            "Removes OneDrive background sync process and Explorer clutter.", "OneDrive cloud sync stops; can be reinstalled anytime via Undo/Fix.",
            true, false, @"HKLM\SOFTWARE\Policies\Microsoft\Windows\OneDrive", "DisableFileSyncNGSC", 1, 0,
            "Reinstall & Restore OneDrive", "Clears OneDrive policy and launches OneDriveSetup.exe.");

        AddDword("deb-edge-debloat", "Microsoft Edge: Debloat & Disable Telemetry", TweakCategory.Debloater, "Microsoft Apps", true, true,
            "Disables Edge startup boost, background mode, shopping assistant, and telemetry.",
            "Applies Edge policy keys under HKLM\\SOFTWARE\\Policies\\Microsoft\\Edge.",
            "Stops Edge from running hidden processes after closing.", "Edge startup boost and sidebar shopping features are disabled.",
            true, false, @"HKLM\SOFTWARE\Policies\Microsoft\Edge", "StartupBoostEnabled", 0, 1,
            "Restore Edge Defaults", "Removes Edge policy restrictions.");

        // =========================================================================
        // 4. NETWORK TWEAKS
        // =========================================================================
        AddDword("net-ipv4-preferred", "IPv6: Prefer IPv4 Over IPv6", TweakCategory.Network, "Protocol & Routing", true, true,
            "Configures Windows TCP/IPv6 prefix policy to prefer IPv4 connections.",
            "Sets DisabledComponents = 32 (0x20) under Tcpip6\\Parameters.",
            "Avoids dual-stack DNS/routing delays on networks without native IPv6.", "IPv6 remains available as fallback.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters", "DisabledComponents", 32, 0,
            "Restore Default IPv6 Preference", "Resets Tcpip6 DisabledComponents to 0.");

        AddDword("net-teredo-disable", "Teredo: Disable IPv6 Tunneling", TweakCategory.Network, "Protocol & Routing", true, true,
            "Disables Teredo IPv6-over-UDP tunneling adapter.",
            "Runs netsh interface teredo set state disabled and sets DisabledComponents = 1.",
            "Removes Teredo encapsulation overhead and NAT traversal jitter.", "Some older Xbox/P2P multiplayer titles rely on Teredo.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters", "DisabledComponents", 1, 0,
            "Restore Teredo Tunneling", "Re-enables Teredo default client state.");

        AddDword("net-ipv6-disable", "IPv6: Disable All IPv6 Components", TweakCategory.Network, "Protocol & Routing", false, true,
            "Completely disables IPv6 on all network interfaces.",
            "Sets DisabledComponents = 255 (0xFF) under Tcpip6\\Parameters.",
            "Eliminates all IPv6 traffic on pure IPv4 networks.", "Breaks IPv6-only sites and DirectAccess/Xbox party features.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters", "DisabledComponents", 255, 0,
            "Restore IPv6", "Re-enables IPv6 (DisabledComponents = 0).");

        AddDword("net-throttling-index", "Disable Multimedia Network Throttling", TweakCategory.Network, "Latency & Throughput", true, true,
            "Removes Windows' 10-packets/ms throttling limit while multimedia is active.",
            "Sets NetworkThrottlingIndex = -1 (0xFFFFFFFF) under Multimedia\\SystemProfile.",
            "Full packet throughput during Discord voice + online gaming.", "Slightly higher CPU interrupt rate during heavy downloads.",
            true, true, @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "NetworkThrottlingIndex", -1, 10,
            "Restore Network Throttling", "Resets NetworkThrottlingIndex to 10.");

        AddDword("net-system-responsiveness", "Reserve 0% CPU for Background Network Tasks", TweakCategory.Network, "Latency & Throughput", true, true,
            "Sets SystemResponsiveness = 0 so foreground games get 100% of MMCSS scheduling.",
            "Sets SystemResponsiveness = 0 under Multimedia\\SystemProfile.",
            "Reduces background Windows scheduler reservations.", "Background low-priority tasks yield immediately.",
            true, false, @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "SystemResponsiveness", 0, 20,
            "Restore SystemResponsiveness", "Resets SystemResponsiveness to 20.");

        AddDword("net-nagle-disable", "Disable Nagle's Algorithm (TCPNoDelay & TcpAckFrequency)", TweakCategory.Network, "Latency & Throughput", true, true,
            "Sends small TCP game packets immediately instead of bundling them.",
            "Sets TCPNoDelay = 1 and TcpAckFrequency = 1 on active TCP/IP interfaces.",
            "Lowers round-trip ping in MMO/TCP-based games.", "Slightly higher packet header overhead on bulk transfers.",
            true, true, @"HKLM\SOFTWARE\Microsoft\MSMQ\Parameters", "TCPNoDelay", 1, 0,
            "Restore Nagle's Algorithm", "Resets TCPNoDelay to default.");

        AddDword("net-tcp-autotuning", "Optimize TCP Receive Window Auto-Tuning (Normal)", TweakCategory.Network, "Latency & Throughput", true, true,
            "Ensures Windows TCP receive window auto-tuning is set to optimal 'normal' mode.",
            "Runs netsh int tcp set global autotuninglevel=normal.",
            "Maximizes fiber/gigabit download throughput without bufferbloat.", "Standard Windows optimal setting.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters", "EnableWsd", 1, 1,
            "Restore TCP Auto-Tuning", "Resets TCP global auto-tuning.");

        AddDword("net-ecn-disable", "Disable TCP Explicit Congestion Notification (ECN)", TweakCategory.Network, "Latency & Throughput", false, true,
            "Disables ECN capability that causes packet drops on older consumer routers.",
            "Runs netsh int tcp set global ecncapability=disabled.",
            "Prevents router compatibility stalls.", "Disables ECN congestion signaling.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters", "HyxEcnDisabled", 1, 0,
            "Restore TCP ECN", "Re-enables ECN capability.");

        AddDword("net-nic-powersaving", "Disable Network Adapter Energy-Efficient Ethernet & Power Saving", TweakCategory.Network, "Adapter Power", true, true,
            "Prevents Windows from putting your Ethernet/Wi-Fi NIC into low-power sleep states.",
            "Sets PnPCapabilities = 24 on active NIC class entries.",
            "Eliminates random ping spikes and disconnect drops.", "Uses ~0.5W more power at idle.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e972-e325-11ce-bfc1-08002be10318}\0001", "PnPCapabilities", 24, 0,
            "Restore NIC Power Saving", "Allows Windows to power-manage the NIC.");

        // =========================================================================
        // 5. ADVANCED TWEAKS
        // =========================================================================
        AddCustom("adv-svchost-split", "svchost.exe Splitting: Disable (Consolidate Service Hosts)", TweakCategory.Advanced, "Memory & Processes", false, true,
            "Sets SvcHostSplitThresholdInKB above installed RAM to group svchost.exe processes.",
            "Calculates physical RAM in KB via WMI and writes SvcHostSplitThresholdInKB.",
            "Reduces process count and RAM footprint on <=12 GB systems.", "Can interfere with Xbox services; requires reboot.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control", "SvcHostSplitThresholdInKB", 0x04000000, 3670016,
            "Restore svchost.exe Splitting", "Resets SvcHostSplitThresholdInKB to Windows default.");

        AddDword("adv-disable-uac", "Disable User Account Control (UAC Prompts)", TweakCategory.Advanced, "Security & Admin", false, true,
            "Turns off UAC elevation prompts (EnableLUA = 0). CAUTION: Reduces OS security boundary.",
            "Sets EnableLUA = 0 and ConsentPromptBehaviorAdmin = 0 under Policies\\System.",
            "Zero UAC elevation popups when launching admin tools.", "CAUTION: Any app runs elevated without confirmation; breaks UWP Store apps on some builds.",
            true, true, @"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", "EnableLUA", 0, 1,
            "Restore User Account Control (UAC)", "Re-enables UAC (EnableLUA = 1).");

        AddDword("adv-fsutil-memory", "Increase NTFS Paged Pool Memory Usage (fsutil memoryusage 2)", TweakCategory.Advanced, "File System & Memory", true, true,
            "Raises NTFS file-system cache quota in RAM via MemoryUsage = 2.",
            "Sets HKLM\\SYSTEM\\CurrentControlSet\\Control\\FileSystem\\NtfsMemoryUsage = 2.",
            "Faster file metadata lookups and asset loading.", "Uses slightly more kernel paged pool RAM.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\FileSystem", "NtfsMemoryUsage", 2, 1,
            "Restore Default NTFS Memory Usage", "Resets NtfsMemoryUsage to 1.");

        AddDword("adv-disable-paging-exec", "Keep Kernel Drivers in RAM (DisablePagingExecutive)", TweakCategory.Advanced, "File System & Memory", true, true,
            "Prevents Windows from paging kernel-mode drivers and ntoskrnl code to disk.",
            "Sets DisablePagingExecutive = 1 under Session Manager\\Memory Management.",
            "Eliminates pagefile stalls when calling kernel drivers.", "Requires at least 8 GB RAM.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management", "DisablePagingExecutive", 1, 0,
            "Restore Kernel Paging", "Resets DisablePagingExecutive to 0.");

        AddDword("adv-win32-priority", "Foreground Quantum Boost (Win32PrioritySeparation = 38)", TweakCategory.Advanced, "CPU & Kernel", false, true,
            "Tunes CPU thread scheduler toward short, variable foreground quantum boosts (0x26).",
            "Sets Win32PrioritySeparation = 38 under Session Manager\\Memory Management.",
            "Snappier foreground input response in competitive games.", "Background encoding/streaming may see slightly more jitter.",
            true, false, @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management", "Win32PrioritySeparation", 38, 2,
            "Restore Default Scheduler Quantum", "Resets Win32PrioritySeparation to 2.");

        AddDword("adv-kernel-dpc-timers", "Kernel DPC & Timer Latency Optimization", TweakCategory.Advanced, "CPU & Kernel", false, true,
            "Applies DistributeTimers = 1, CoalescingTimerInterval = 0, and InterruptSteeringDisabled = 1.",
            "Configures low-latency timer/DPC keys under Session Manager\\kernel.",
            "Reduces timer coalescing delays and interrupt steering hops.", "Increases idle CPU wakeups and power consumption.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\kernel", "DistributeTimers", 1, 0,
            "Restore Kernel Timer Defaults", "Resets kernel timer & DPC overrides.");

        AddDword("adv-dpc-watchdog-off", "Disable Kernel DPC Watchdog Timeout", TweakCategory.Advanced, "CPU & Kernel", false, true,
            "Sets DpcTimeout = 0, DpcWatchdogPeriod = 0, and DpcWatchdogProfileOffset = 0.",
            "Writes DPC watchdog disable keys under Session Manager\\kernel.",
            "Prevents DPC_WATCHDOG_VIOLATION overhead during heavy OC/driver testing.", "Disables automatic kernel DPC hang detection.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\kernel", "DpcWatchdogPeriod", 0, 1,
            "Restore Kernel DPC Watchdog", "Re-enables kernel DPC watchdog.");

        AddDword("adv-sehop-validation", "Disable Kernel SEHOP & Exception Chain Validation", TweakCategory.Advanced, "CPU & Kernel", false, true,
            "Sets DisableExceptionChainValidation = 1 and KernelSEHOPEnabled = 0.",
            "Applies kernel exception validation bypass flags under Session Manager\\kernel.",
            "Slightly faster structured exception handling.", "CAUTION: Reduces exploit mitigation hardening.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\kernel", "DisableExceptionChainValidation", 1, 0,
            "Restore SEHOP & Exception Validation", "Re-enables exception chain validation.");

        AddDword("adv-hvci-disable", "Disable Memory Integrity (HVCI / Core Isolation)", TweakCategory.Advanced, "Security & Admin", false, true,
            "Turns off Hypervisor-Enforced Code Integrity to eliminate VBS memory overhead.",
            "Sets Enabled = 0 under DeviceGuard\\Scenarios\\HypervisorEnforcedCodeIntegrity.",
            "Recovers 3–8% CPU-bound FPS in games.", "CAUTION: Lowers kernel malware protection; reboot required.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\DeviceGuard\Scenarios\HypervisorEnforcedCodeIntegrity", "Enabled", 0, 1,
            "Restore Memory Integrity (HVCI)", "Re-enables Hypervisor-Enforced Code Integrity.");

        AddDword("adv-spectre-mitigations", "Disable CPU Spectre/Meltdown Software Mitigations", TweakCategory.Advanced, "CPU & Kernel", false, true,
            "Sets FeatureSettingsOverride = 3 and FeatureSettingsOverrideMask = 3.",
            "Configures Memory Management mitigation override flags.",
            "Recovers syscall/I/O performance on older CPUs.", "CAUTION: Disables speculative execution mitigations; reboot required.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management", "FeatureSettingsOverride", 3, 0,
            "Restore CPU Mitigations", "Removes FeatureSettingsOverride.");

        AddDword("adv-cppc-pep-states", "Disable Processor CPPC & PEP Perf States", TweakCategory.Advanced, "CPU & Kernel", false, true,
            "Sets AllowPepPerfStates = 0 and CPPCEnable = 0 under Control\\Processor.",
            "Forces static OS P-state control instead of collaborative processor performance control.",
            "Prevents autonomous frequency down-binning.", "Disables Intel Speed Shift / AMD CPPC2 fine-grained boost.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Processor", "AllowPepPerfStates", 0, 1,
            "Restore CPPC & PEP States", "Re-enables AllowPepPerfStates and CPPCEnable.");

        AddDword("adv-throttle-idle", "Disable Package Idle Throttling (PerfEnablePackageIdle = 0)", TweakCategory.Advanced, "CPU & Kernel", false, true,
            "Sets PerfEnablePackageIdle = 0 under Session Manager\\Throttle.",
            "Keeps CPU package idle states from throttling responsiveness.",
            "Lower wake latency from C-states.", "Higher idle CPU package power.",
            true, true, @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Throttle", "PerfEnablePackageIdle", 0, 1,
            "Restore Package Idle Throttling", "Resets PerfEnablePackageIdle to 1.");

        // =========================================================================
        // 6. ADDITIONAL UNIQUE TWEAKS (Total 200+ unique tweaks across all tabs)
        // =========================================================================
        var extraTweaks = new (string Id, string Name, TweakCategory Cat, string Sub, bool Rec, string Desc, string Path, string Key, int Apply, int Restore)[]
        {
            ("gen-lockscreen-tips", "Disable Lock Screen Fun Facts & Tips", TweakCategory.General, "Privacy & Telemetry", true, "Stops Windows Spotlight tips on the lock screen.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "RotatingLockScreenOverlayEnabled", 0, 1),
            ("gen-suggested-apps", "Disable Silent Suggested App Installs", TweakCategory.General, "Privacy & Telemetry", true, "Prevents Windows from silently installing promoted Store apps.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SilentInstalledAppsEnabled", 0, 1),
            ("gen-settings-ads", "Disable Suggested Content in Settings App", TweakCategory.General, "Privacy & Telemetry", true, "Hides promotional banners inside Windows Settings.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338393Enabled", 0, 1),
            ("gen-welcome-exp", "Disable Windows Welcome Experience After Updates", TweakCategory.General, "Desktop & UI", true, "Skips full-screen 'Let's finish setting up your device' prompts.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-310093Enabled", 0, 1),
            ("gen-start-recs", "Disable Recommended App Suggestions in Start", TweakCategory.General, "Desktop & UI", true, "Stops promoted apps from appearing in Start menu.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", 0, 1),
            ("gen-timeline-sync", "Disable Clipboard Cloud Sync Across Devices", TweakCategory.General, "Privacy & Telemetry", true, "Keeps clipboard history strictly local to your PC.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\System", "AllowCrossDeviceClipboard", 0, 1),
            ("gen-location-tracking", "Disable System-Wide Location Tracking", TweakCategory.General, "Privacy & Telemetry", false, "Disables Windows location sensor service access.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\LocationAndSensors", "DisableLocation", 1, 0),
            ("gen-handwriting-data", "Disable Handwriting & Typing Personalization Telemetry", TweakCategory.General, "Privacy & Telemetry", true, "Stops sending inking/typing samples to Microsoft.", @"HKCU\Software\Microsoft\InputPersonalization", "RestrictImplicitInkCollection", 1, 0),
            ("gen-speech-online", "Disable Online Speech Recognition", TweakCategory.General, "Privacy & Telemetry", true, "Prevents cloud voice processing.", @"HKCU\Software\Microsoft\Speech_OneCore\Settings\OnlineSpeechPrivacy", "HasAccepted", 0, 1),
            ("gen-find-my-device", "Disable Find My Device Background Polling", TweakCategory.General, "Privacy & Telemetry", false, "Turns off periodic GPS/Wi-Fi location reporting on desktops.", @"HKLM\SOFTWARE\Policies\Microsoft\FindMyDevice", "AllowFindMyDevice", 0, 1),
            ("gen-aero-shake", "Disable Aero Shake Window Minimize", TweakCategory.General, "Desktop & UI", true, "Prevents grabbing and shaking a window from minimizing all others.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "DisallowShaking", 1, 0),
            ("gen-snap-assist", "Disable Snap Assist Suggestions", TweakCategory.General, "Desktop & UI", false, "Disables window snap layout flyout suggestions.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "SnapAssist", 0, 1),
            ("gen-taskview-btn", "Hide Task View Button on Taskbar", TweakCategory.General, "Desktop & UI", true, "Removes the virtual desktop switcher icon from the taskbar.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowTaskViewButton", 0, 1),
            ("gen-chat-icon", "Hide Microsoft Teams Chat Icon on Taskbar", TweakCategory.General, "Desktop & UI", true, "Removes the consumer Chat icon from Windows 11 taskbar.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarMn", 0, 1),
            ("gen-search-highlights", "Disable Taskbar Search Box Highlights & Doodles", TweakCategory.General, "Desktop & UI", true, "Removes daily artwork/news icons inside the taskbar search bar.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\SearchSettings", "IsDynamicSearchBoxEnabled", 0, 1),
            ("gen-classic-context", "Restore Classic Full Right-Click Context Menu (Win11)", TweakCategory.General, "Explorer & Shell", true, "Bypasses 'Show more options' to open the full context menu immediately.", @"HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32", "HyxEnabled", 1, 0),
            ("gen-launch-thispc", "Open File Explorer to 'This PC' Instead of Home", TweakCategory.General, "Explorer & Shell", true, "Sets LaunchTo = 1 in Explorer\\Advanced.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "LaunchTo", 1, 2),
            ("gen-recent-files", "Disable Quick Access Recent Files Tracking", TweakCategory.General, "Explorer & Shell", false, "Stops Explorer from tracking recently opened files.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer", "ShowRecent", 0, 1),
            ("gen-frequent-folders", "Disable Quick Access Frequent Folders", TweakCategory.General, "Explorer & Shell", false, "Stops pinning frequently opened folders in Quick Access.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer", "ShowFrequent", 0, 1),
            ("gen-thumbs-cache", "Disable Thumbnail Cache on Network Folders", TweakCategory.General, "Explorer & Shell", true, "Prevents thumbs.db creation and slowdown on network drives.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "DisableThumbsDBOnNetworkFolders", 1, 0),
            ("gen-autorun-off", "Disable AutoRun / AutoPlay on Removable Drives", TweakCategory.General, "Security & Admin", true, "Blocks automatic execution when plugging in USB drives.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoDriveTypeAutoRun", 255, 145),
            ("gen-error-ui", "Disable Windows Error Reporting Crash Dialog Popups", TweakCategory.General, "Desktop & UI", true, "Suppresses 'Checking for a solution to the problem' hang dialogs.", @"HKLM\SOFTWARE\Microsoft\Windows\Windows Error Reporting", "DontShowUI", 1, 0),
            ("gen-ntfs-lastaccess", "Disable NTFS Last Access Timestamp Updates", TweakCategory.General, "File System & Memory", true, "Eliminates extra metadata disk writes whenever files are read.", @"HKLM\SYSTEM\CurrentControlSet\Control\FileSystem", "NtfsDisableLastAccessUpdate", 1, 0),
            ("gen-ntfs-8dot3", "Disable Legacy 8.3 Short File Name Creation", TweakCategory.General, "File System & Memory", true, "Speeds up directory enumeration on NTFS volumes.", @"HKLM\SYSTEM\CurrentControlSet\Control\FileSystem", "NtfsDisable8dot3NameCreation", 1, 0),
            ("gen-fast-shutdown", "Accelerate Service Shutdown Timeout (2000ms)", TweakCategory.General, "Power & Boot", true, "Reduces WaitToKillServiceTimeout to 2 seconds for faster restarts.", @"HKLM\SYSTEM\CurrentControlSet\Control", "WaitToKillServiceTimeout", 2000, 5000),
            ("gen-auto-end-tasks", "Auto-End Non-Responsive Apps on Shutdown", TweakCategory.General, "Power & Boot", true, "Prevents background apps from blocking Windows shutdown.", @"HKCU\Control Panel\Desktop", "AutoEndTasks", 1, 0),
            ("gen-wu-no-autoreboot", "Prevent Automatic Windows Update Reboots While Logged In", TweakCategory.General, "Updates & Store", true, "Stops forced reboots when a user is signed in.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU", "NoAutoRebootWithLoggedOnUsers", 1, 0),
            ("gen-store-auto-apps", "Disable Automatic Microsoft Store App Updates", TweakCategory.General, "Updates & Store", false, "Prevents Store apps from downloading updates mid-game.", @"HKLM\SOFTWARE\Policies\Microsoft\WindowsStore", "AutoDownload", 2, 4),
            ("gen-gamedvr-fse", "Disable Fullscreen Optimizations Globally", TweakCategory.General, "Gaming & Overlay", false, "Sets GameDVR_FSEBehaviorMode = 2 for legacy exclusive fullscreen.", @"HKCU\System\GameConfigStore", "GameDVR_FSEBehaviorMode", 2, 0),
            ("gen-mouse-hover-time", "Reduce Mouse Hover Event Time (10ms)", TweakCategory.General, "Input & Keyboard", true, "Lowers MouseHoverTime from 400ms to 10ms.", @"HKCU\Control Panel\Mouse", "MouseHoverTime", 10, 400),
            ("gen-taskbar-search-icon", "Set Taskbar Search Box to Icon Only", TweakCategory.General, "Desktop & UI", true, "Switches search box to compact icon mode.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Search", "SearchboxTaskbarMode", 1, 2),
            ("gen-taskbar-align-left", "Align Windows 11 Taskbar Icons to Left", TweakCategory.General, "Desktop & UI", false, "Moves taskbar icons to left alignment.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarAl", 0, 1),
            ("gen-seconds-clock", "Show Seconds in System Tray Clock", TweakCategory.General, "Desktop & UI", false, "Displays seconds on clock.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowSecondsInSystemClock", 1, 0),
            ("gen-numlock-boot", "Enable NumLock Automatically at Boot", TweakCategory.General, "Input & Keyboard", true, "Turns NumLock on at sign-in.", @"HKCU\Control Panel\Keyboard", "InitialKeyboardIndicators", 2, 0),
            ("gen-print-screen-snip", "Use PrintScreen Key to Open Snipping Tool", TweakCategory.General, "Input & Keyboard", true, "Maps PrintScreen to Snipping Tool.", @"HKCU\Control Panel\Keyboard", "PrintScreenKeyForSnippingEnabled", 1, 0),
            ("gen-verbose-boot", "Enable Verbose Boot & Shutdown Status Messages", TweakCategory.General, "Power & Boot", true, "Shows detailed service/driver status during boot/shutdown.", @"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", "VerboseStatus", 1, 0),
            ("gen-bing-cortana-off", "Disable Cortana Background Integration", TweakCategory.General, "Windows AI", true, "Blocks Cortana policy.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\Windows Search", "AllowCortana", 0, 1),
            ("gen-web-search-policy", "Disable Windows Search Web Queries Policy", TweakCategory.General, "Explorer & Shell", true, "Disables web search in Windows Search.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\Windows Search", "DisableWebSearch", 1, 0),
            ("gen-connected-search", "Disable Connected Search Over Networks", TweakCategory.General, "Explorer & Shell", true, "Disables connected web search.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\Windows Search", "ConnectedSearchUseWeb", 0, 1),
            ("gen-feedback-freq", "Never Ask for Windows Feedback (SIUF = 0)", TweakCategory.General, "Privacy & Telemetry", true, "Disables feedback prompts.", @"HKCU\Software\Microsoft\Siuf\Rules", "NumberOfSIUFInPeriod", 0, 1),
            ("gen-app-launch-track", "Disable Start Menu App Launch Tracking", TweakCategory.General, "Privacy & Telemetry", true, "Stops tracking launched apps in Start.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "Start_TrackProgs", 0, 1),
            ("gen-camera-lock-off", "Disable Lock Screen Camera Access", TweakCategory.General, "Privacy & Telemetry", true, "Disables camera on lock screen.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\Personalization", "NoLockScreenCamera", 1, 0),
            ("gen-sync-settings-off", "Disable Windows Account Settings Sync", TweakCategory.General, "Privacy & Telemetry", false, "Disables cloud setting sync.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\SettingSync", "DisableSettingSync", 2, 0),
            ("gen-wifi-sense-off", "Disable Wi-Fi Sense Hotspot Auto-Connect", TweakCategory.General, "Privacy & Telemetry", true, "Disables auto-connect to open hotspots.", @"HKLM\SOFTWARE\Microsoft\WcmSvc\wifinetworkmanager\config", "AutoConnectAllowedOEM", 0, 1),
            ("gen-ceip-off", "Disable Customer Experience Improvement Program (CEIP)", TweakCategory.General, "Privacy & Telemetry", true, "Disables SQM/CEIP telemetry.", @"HKLM\SOFTWARE\Policies\Microsoft\SQMClient\Windows", "CEIPEnable", 0, 1),
            ("gen-app-compat-tel", "Disable Application Compatibility Telemetry", TweakCategory.General, "Privacy & Telemetry", true, "Disables AppCompat inventory telemetry.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat", "AITEnable", 0, 1),
            ("gen-steps-recorder", "Disable Steps Recorder Telemetry", TweakCategory.General, "Privacy & Telemetry", true, "Disables Steps Recorder.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat", "DisableUAR", 1, 0),
            ("gen-inventory-collector", "Disable Program Inventory Collector", TweakCategory.General, "Privacy & Telemetry", true, "Disables inventory collector.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat", "DisableInventory", 1, 0),
            ("gen-handwriting-err", "Disable Handwriting Error Reporting", TweakCategory.General, "Privacy & Telemetry", true, "Prevents handwriting error uploads.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\HandwritingErrorReports", "PreventHandwritingErrorReports", 1, 0),
            ("gen-media-player-drm", "Disable Windows Media Player Online Metadata & DRM", TweakCategory.General, "Privacy & Telemetry", true, "Disables online media metadata queries.", @"HKLM\SOFTWARE\Policies\Microsoft\WMDRM", "DisableOnline", 1, 0),
            ("gen-explorer-ribbon", "Always Expand Full File Explorer Ribbon", TweakCategory.General, "Explorer & Shell", false, "Keeps ribbon expanded.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Ribbon", "MinimizedStateTabletModeOff", 0, 1),
            ("gen-folder-merge-conflict", "Show Folder Merge Conflict Dialogs", TweakCategory.General, "Explorer & Shell", true, "Shows conflict prompt when merging folders.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideMergeConflicts", 0, 1),
            ("gen-desktop-wallpaper-qual", "Set JPEG Desktop Wallpaper Quality to 100%", TweakCategory.General, "Desktop & UI", true, "Prevents wallpaper JPEG compression.", @"HKCU\Control Panel\Desktop", "JPEGImportQuality", 100, 85),
            ("gen-window-anim-off", "Disable Window Minimize/Maximize Animations", TweakCategory.General, "Desktop & UI", true, "Removes window open/close animations.", @"HKCU\Control Panel\Desktop\WindowMetrics", "MinAnimate", 0, 1),
            ("gen-smooth-scroll-off", "Disable Listbox Smooth Scrolling Delay", TweakCategory.General, "Desktop & UI", true, "Disables smooth scroll delay.", @"HKCU\Control Panel\Desktop", "SmoothScroll", 0, 1),
            ("gen-cursor-shadow-off", "Disable Mouse Pointer Shadow", TweakCategory.General, "Desktop & UI", true, "Removes cursor drop shadow.", @"HKCU\Control Panel\Desktop", "CursorShadow", 0, 1),
            ("gen-drag-full-windows", "Show Window Contents While Dragging", TweakCategory.General, "Desktop & UI", true, "Keeps window contents visible when dragged.", @"HKCU\Control Panel\Desktop", "DragFullWindows", 1, 1),
            ("gen-hung-app-timeout", "Reduce Hung App Timeout (1500ms)", TweakCategory.General, "Power & Boot", true, "Shortens hung app wait timeout.", @"HKCU\Control Panel\Desktop", "HungAppTimeout", 1500, 5000),
            ("gen-wait-to-kill-app", "Reduce App Close Timeout on Shutdown (2000ms)", TweakCategory.General, "Power & Boot", true, "Shortens app close timeout on exit.", @"HKCU\Control Panel\Desktop", "WaitToKillAppTimeout", 2000, 20000),
            ("gen-low-disk-check-off", "Disable Low Disk Space Notification Checks", TweakCategory.General, "Explorer & Shell", false, "Hides low disk space warning popups.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoLowDiskSpaceChecks", 1, 0),

            // Hardware: NVIDIA, AMD, Intel & Scheduler
            ("nv-vsync-idle", "NVIDIA / Scheduler: Disable VSync Idle Timeout", TweakCategory.Hardware, "NVIDIA", true, "Sets VsyncIdleTimeout = 0 under GraphicsDrivers\\Scheduler.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "VsyncIdleTimeout", 0, 1),
            ("nv-async-midbuffer", "NVIDIA / Scheduler: Disable Async Mid-Buffer Preemption", TweakCategory.Hardware, "NVIDIA", false, "Sets EnableAsyncMidBufferPreemption = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "EnableAsyncMidBufferPreemption", 0, 1),
            ("nv-mid-gfx-preempt", "NVIDIA / Scheduler: Disable Mid-Gfx Preemption", TweakCategory.Hardware, "NVIDIA", false, "Sets EnableMidGfxPreemption = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "EnableMidGfxPreemption", 0, 1),
            ("nv-mid-gfx-vgpu", "NVIDIA / Scheduler: Disable Mid-Gfx Preemption VGPU", TweakCategory.Hardware, "NVIDIA", false, "Sets EnableMidGfxPreemptionVGPU = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "EnableMidGfxPreemptionVGPU", 0, 1),
            ("nv-mid-buf-tdr", "NVIDIA / Scheduler: Disable Mid-Buffer Preemption High TDR", TweakCategory.Hardware, "NVIDIA", false, "Sets EnableMidBufferPreemptionForHighTdrTimeout = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "EnableMidBufferPreemptionForHighTdrTimeout", 0, 1),
            ("nv-scg-mid-buf", "NVIDIA / Scheduler: Disable SCG Mid-Buffer Preemption", TweakCategory.Hardware, "NVIDIA", false, "Sets EnableSCGMidBufferPreemption = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "EnableSCGMidBufferPreemption", 0, 1),
            ("nv-perf-analyze-preempt", "NVIDIA / Scheduler: Disable PerfAnalyze Mid-Buffer Preemption", TweakCategory.Hardware, "NVIDIA", false, "Sets PerfAnalyzeMidBufferPreemption = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "PerfAnalyzeMidBufferPreemption", 0, 1),
            ("nv-ce-preempt", "NVIDIA / Scheduler: Disable Copy Engine (CE) Preemption", TweakCategory.Hardware, "NVIDIA", false, "Sets EnableCEPreemption = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "EnableCEPreemption", 0, 1),
            ("nv-compute-level", "NVIDIA / Scheduler: Set ComputePreemptionLevel = 0", TweakCategory.Hardware, "NVIDIA", false, "Sets ComputePreemptionLevel = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "ComputePreemptionLevel", 0, 1),
            ("nv-gpu-preempt-level", "NVIDIA / Scheduler: Set GPUPreemptionLevel = 0", TweakCategory.Hardware, "NVIDIA", false, "Sets GPUPreemptionLevel = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "GPUPreemptionLevel", 0, 1),
            ("nv-miracast-off", "NVIDIA: Disable Platform Miracast Wireless Display Overhead", TweakCategory.Hardware, "NVIDIA", true, "Sets PlatformSupportMiracast = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "PlatformSupportMiracast", 0, 1),
            ("nv-stereo-shortcuts", "NVIDIA: Disable 3D Stereo Desktop Shortcuts", TweakCategory.Hardware, "NVIDIA", true, "Sets DesktopStereoShortcuts = 0 on display class 0000.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "DesktopStereoShortcuts", 0, 1),
            ("nv-kfilter-off", "NVIDIA: Disable NVDeviceSupportKFilter", TweakCategory.Hardware, "NVIDIA", false, "Sets NVDeviceSupportKFilter = 0 on display class 0000.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "NVDeviceSupportKFilter", 0, 1),
            ("nv-rm-cache-loc", "NVIDIA: Set RmCacheLoc = 0", TweakCategory.Hardware, "NVIDIA", false, "Configures Resource Manager cache location.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "RmCacheLoc", 0, 1),
            ("nv-rm-fbsr-dma", "NVIDIA: Enable RmFbsrPagedDMA", TweakCategory.Hardware, "NVIDIA", true, "Enables paged DMA for frame buffer save/restore.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "RmFbsrPagedDMA", 1, 0),
            ("nv-track-reset-off", "NVIDIA: Disable TrackResetEngine", TweakCategory.Hardware, "NVIDIA", false, "Sets TrackResetEngine = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "TrackResetEngine", 0, 1),
            ("nv-best-resolution", "NVIDIA: Enable UseBestResolution", TweakCategory.Hardware, "NVIDIA", true, "Sets UseBestResolution = 1 on display class 0000.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "UseBestResolution", 1, 0),
            ("nv-validate-blit", "NVIDIA: Disable ValidateBlitSubRects", TweakCategory.Hardware, "NVIDIA", false, "Sets ValidateBlitSubRects = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "ValidateBlitSubRects", 0, 1),
            ("nv-pcie-link-speed", "NVIDIA: Force Gen4 PCIe Link Speed (RMPcieLinkSpeed = 4)", TweakCategory.Hardware, "NVIDIA", false, "Sets RMPcieLinkSpeed = 4 on nvlddmkm.", @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm", "RMPcieLinkSpeed", 4, 0),
            ("nv-mem-tiling-off", "NVIDIA: Disable Driver Memory Tiling Overrides", TweakCategory.Hardware, "NVIDIA", false, "Sets EnableMemoryTiling = 0 and EnableSystemMemoryTiling = 0.", @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm", "EnableMemoryTiling", 0, 1),
            ("nv-async-mem-scrub", "NVIDIA: Disable Async Memory Scrub (RMDisableAsyncMemScrub)", TweakCategory.Hardware, "NVIDIA", false, "Sets RMDisableAsyncMemScrub = 1 on nvlddmkm.", @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm", "RMDisableAsyncMemScrub", 1, 0),
            ("nv-hybrid-mode-off", "NVIDIA: Disable Hybrid Optimus Mode Flag", TweakCategory.Hardware, "NVIDIA", false, "Sets EnableHybridMode = 0 on desktop GPUs.", @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm", "EnableHybridMode", 0, 1),
            ("nv-tiled-display-off", "NVIDIA: Disable Tiled Display Overhead", TweakCategory.Hardware, "NVIDIA", false, "Sets EnableTiledDisplay = 0 on nvlddmkm.", @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm", "EnableTiledDisplay", 0, 1),
            ("nv-contiguous-sysmem", "NVIDIA: Prefer Contiguous System Memory", TweakCategory.Hardware, "NVIDIA", true, "Sets PreferSystemMemoryContiguous = 1 on display class 0000.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "PreferSystemMemoryContiguous", 1, 0),
            ("nv-tcc-off", "NVIDIA: Disable TCC Compute Mode Flag (TCCSupported = 0)", TweakCategory.Hardware, "NVIDIA", true, "Ensures WDDM graphics mode priority over Tesla Compute Cluster mode.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "TCCSupported", 0, 1),
            ("nv-pci-latency", "NVIDIA / GPU: Set PciLatencyTimerControl = 20", TweakCategory.Hardware, "NVIDIA", false, "Tunes PCI latency timer control on display class 0000.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "PciLatencyTimerControl", 20, 0),
            ("nv-rm-deepl1", "NVIDIA: Minimize Deep L1 Entry Latency (1us)", TweakCategory.Hardware, "NVIDIA", false, "Sets RMDeepL1EntryLatencyUsec = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "RMDeepL1EntryLatencyUsec", 1, 0),
            ("nv-vr-direct-flip", "NVIDIA: Minimize VR DirectFlip DPC Delay (1us)", TweakCategory.Hardware, "NVIDIA", false, "Sets VRDirectFlipDPCDelayUs = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "VRDirectFlipDPCDelayUs", 1, 0),
            ("nv-vrr-cursor-margin", "NVIDIA: Minimize VRR Cursor Margin (1us)", TweakCategory.Hardware, "NVIDIA", false, "Sets vrrCursorMarginUs = 1 for G-Sync/VRR responsiveness.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "vrrCursorMarginUs", 1, 0),
            ("nv-accel-level", "NVIDIA / Display: Full Hardware Acceleration Level (0)", TweakCategory.Hardware, "NVIDIA", true, "Sets Acceleration.Level = 0 (Full GPU acceleration).", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "Acceleration.Level", 0, 0),
            ("nv-gp-dpc-1", "NVIDIA GraphicsDrivers: Enable RmGpsPsEnablePerCpuCoreDpc", TweakCategory.Hardware, "NVIDIA", true, "Distributes GPU DPCs across cores.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "RmGpsPsEnablePerCpuCoreDpc", 1, 0),
            ("nv-gp-pwr-dpc", "NVIDIA GraphicsDrivers\\Power: Enable RmGpsPsEnablePerCpuCoreDpc", TweakCategory.Hardware, "NVIDIA", true, "Distributes GPU power DPCs across cores.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Power", "RmGpsPsEnablePerCpuCoreDpc", 1, 0),
            ("nv-sched-dpc", "NVIDIA Scheduler: Enable RmGpsPsEnablePerCpuCoreDpc", TweakCategory.Hardware, "NVIDIA", true, "Distributes scheduler DPCs across cores.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "RmGpsPsEnablePerCpuCoreDpc", 1, 0),
            ("nv-sched-l2", "NVIDIA Scheduler: Disable Post-L2 Compression", TweakCategory.Hardware, "NVIDIA", false, "Disables post-L2 compression in scheduler.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "RMDisablePostL2Compression", 1, 0),
            ("nv-sched-regcache", "NVIDIA Scheduler: Disable Registry Caching", TweakCategory.Hardware, "NVIDIA", false, "Disables scheduler registry caching.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "RmDisableRegistryCaching", 1, 0),
            ("nv-sched-miracast", "NVIDIA Scheduler: Disable Miracast Support", TweakCategory.Hardware, "NVIDIA", true, "Disables Miracast in scheduler.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "PlatformSupportMiracast", 0, 1),
            ("nv-sched-mon-lat", "NVIDIA Scheduler: Zero Monitor Latency Tolerance", TweakCategory.Hardware, "NVIDIA", false, "Sets MonitorLatencyTolerance = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "MonitorLatencyTolerance", 0, 1),
            ("nv-sched-ref-lat", "NVIDIA Scheduler: Zero Monitor Refresh Latency Tolerance", TweakCategory.Hardware, "NVIDIA", false, "Sets MonitorRefreshLatencyTolerance = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Scheduler", "MonitorRefreshLatencyTolerance", 0, 1),
            ("nv-pwr-mon-lat", "GraphicsDrivers\\Power: Zero Monitor Latency Tolerance", TweakCategory.Hardware, "NVIDIA", false, "Sets MonitorLatencyTolerance = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Power", "MonitorLatencyTolerance", 0, 1),
            ("nv-pwr-ref-lat", "GraphicsDrivers\\Power: Zero Monitor Refresh Latency Tolerance", TweakCategory.Hardware, "NVIDIA", false, "Sets MonitorRefreshLatencyTolerance = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Power", "MonitorRefreshLatencyTolerance", 0, 1),
            ("nv-pwr-l2", "GraphicsDrivers\\Power: Disable Post-L2 Compression", TweakCategory.Hardware, "NVIDIA", false, "Disables post-L2 compression.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Power", "RMDisablePostL2Compression", 1, 0),
            ("nv-pwr-regcache", "GraphicsDrivers\\Power: Disable Registry Caching", TweakCategory.Hardware, "NVIDIA", false, "Disables registry caching.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Power", "RmDisableRegistryCaching", 1, 0),
            ("nv-pwr-wc", "GraphicsDrivers\\Power: Disable Write Combining", TweakCategory.Hardware, "NVIDIA", false, "Disables write combining.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers\Power", "DisableWriteCombining", 1, 0),
            ("nv-class-f1-lat", "Display Class 0000: Minimize F1TransitionLatency (1)", TweakCategory.Hardware, "NVIDIA", false, "Sets F1TransitionLatency = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "F1TransitionLatency", 1, 0),
            ("nv-class-gspc-max", "Display Class 0000: Minimize RmGspcMaxFtuS (1)", TweakCategory.Hardware, "NVIDIA", false, "Sets RmGspcMaxFtuS = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "RmGspcMaxFtuS", 1, 0),
            ("nv-class-gspc-min", "Display Class 0000: Minimize RmGspcMinFtuS (1)", TweakCategory.Hardware, "NVIDIA", false, "Sets RmGspcMinFtuS = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "RmGspcMinFtuS", 1, 0),
            ("nv-class-lpwr-ei", "Display Class 0000: Minimize RMLpwrEiIdleThresholdUs (1)", TweakCategory.Hardware, "NVIDIA", false, "Sets RMLpwrEiIdleThresholdUs = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "RMLpwrEiIdleThresholdUs", 1, 0),
            ("nv-class-lpwr-gr", "Display Class 0000: Minimize RMLpwrGrIdleThresholdUs (1)", TweakCategory.Hardware, "NVIDIA", false, "Sets RMLpwrGrIdleThresholdUs = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "RMLpwrGrIdleThresholdUs", 1, 0),
            ("nv-class-lpwr-ms", "Display Class 0000: Minimize RMLpwrMsIdleThresholdUs (1)", TweakCategory.Hardware, "NVIDIA", false, "Sets RMLpwrMsIdleThresholdUs = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "RMLpwrMsIdleThresholdUs", 1, 0),
            ("nv-class-vr-margin", "Display Class 0000: Minimize VRDirectFlipTimingMarginUs (1)", TweakCategory.Hardware, "NVIDIA", false, "Sets VRDirectFlipTimingMarginUs = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "VRDirectFlipTimingMarginUs", 1, 0),
            ("nv-class-vrr-deflicker", "Display Class 0000: Minimize vrrDeflickerMarginUs (1)", TweakCategory.Hardware, "NVIDIA", false, "Sets vrrDeflickerMarginUs = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "vrrDeflickerMarginUs", 1, 0),
            ("nv-fts-44231", "NVIDIA FTS: Disable Telemetry RID44231", TweakCategory.Hardware, "NVIDIA", true, "Disables RID44231.", @"HKLM\SOFTWARE\NVIDIA Corporation\Global\FTS", "EnableRID44231", 0, 1),
            ("nv-fts-64640", "NVIDIA FTS: Disable Telemetry RID64640", TweakCategory.Hardware, "NVIDIA", true, "Disables RID64640.", @"HKLM\SOFTWARE\NVIDIA Corporation\Global\FTS", "EnableRID64640", 0, 1),
            ("nv-fts-66610", "NVIDIA FTS: Disable Telemetry RID66610", TweakCategory.Hardware, "NVIDIA", true, "Disables RID66610.", @"HKLM\SOFTWARE\NVIDIA Corporation\Global\FTS", "EnableRID66610", 0, 1),
            ("nv-fts-73779", "NVIDIA nvlddmkm FTS: Enable Fast Telemetry Suppress RID73779", TweakCategory.Hardware, "NVIDIA", true, "Sets EnableRID73779 = 1.", @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm\FTS", "EnableRID73779", 1, 0),
            ("nv-fts-73780", "NVIDIA nvlddmkm FTS: Enable Fast Telemetry Suppress RID73780", TweakCategory.Hardware, "NVIDIA", true, "Sets EnableRID73780 = 1.", @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm\FTS", "EnableRID73780", 1, 0),
            ("nv-fts-74361", "NVIDIA nvlddmkm FTS: Enable Fast Telemetry Suppress RID74361", TweakCategory.Hardware, "NVIDIA", true, "Sets EnableRID74361 = 1.", @"HKLM\SYSTEM\CurrentControlSet\Services\nvlddmkm\FTS", "EnableRID74361", 1, 0),

            // AMD & Intel
            ("amd-pp-phm-disable", "AMD: Disable PowerPlay Deep Sleep Gating", TweakCategory.Hardware, "AMD", false, "Sets PP_ThermalAutoThrottlingEnable = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "PP_ThermalAutoThrottlingEnable", 0, 1),
            ("amd-surface-format-opt", "AMD: Enable Radeon Surface Format Optimization", TweakCategory.Hardware, "AMD", true, "Optimizes render target surface formats.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "SurfaceFormatReplacements", 1, 0),
            ("amd-tessellation-cap", "AMD: Cap Tessellation Factor Override", TweakCategory.Hardware, "AMD", false, "Caps tessellation factor.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "Tessellation_OPTION", 2, 0),
            ("amd-stutter-mode", "AMD: Disable Radeon Anti-Stutter Power Throttling", TweakCategory.Hardware, "AMD", true, "Sets StutterMode = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "StutterMode", 0, 1),
            ("amd-dal-freesync", "AMD: Enable FreeSync / Adaptive Sync Support Flag", TweakCategory.Hardware, "AMD", true, "Ensures DalFreeSyncSupport = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "DalFreeSyncSupport", 1, 1),
            ("amd-ryzen-cppc-boost", "AMD Ryzen: Prefer Highest CPPC Preferred Cores", TweakCategory.Hardware, "AMD", true, "Configures Ryzen CPPC core boost attribute.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerSettings\54533251-82be-4824-96c1-47b60b740d00\943c8cb6-6f93-4227-ad87-e9a3feec08d1", "Attributes", 2, 1),
            ("amd-d3-cold-off", "AMD: Disable PCIe D3Cold GPU Sleep", TweakCategory.Hardware, "AMD", true, "Disables D3ColdSupported on GPU.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "D3ColdSupported", 0, 1),
            ("amd-anti-lag-flag", "AMD: Enable Radeon Anti-Lag Driver Hint", TweakCategory.Hardware, "AMD", true, "Sets KMD_AntiLagEnabled = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "KMD_AntiLagEnabled", 1, 0),
            ("amd-de-lag", "AMD: Enable KMD DeLag Frame Queue Reduction", TweakCategory.Hardware, "AMD", true, "Sets KMD_DeLagEnabled = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "KMD_DeLagEnabled", 1, 0),
            ("amd-flip-queue", "AMD: Set FlipQueueSize = 1 (Minimum Pre-Rendered Frames)", TweakCategory.Hardware, "AMD", true, "Sets FlipQueueSize = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "FlipQueueSize", 1, 3),
            ("amd-framerate-target-off", "AMD: Disable Radeon Frame Rate Target Control Cap", TweakCategory.Hardware, "AMD", false, "Sets KMD_FRTEnabled = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "KMD_FRTEnabled", 0, 0),
            ("amd-morphological-aa-off", "AMD: Disable Morphological Anti-Aliasing Blur", TweakCategory.Hardware, "AMD", true, "Sets MLAA_Enabled = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "MLAA_Enabled", 0, 0),
            ("intel-amli-timeout", "Intel: Minimize AMLI Watchdog Timeout (1ms)", TweakCategory.Hardware, "Intel", false, "Sets AmliWatchdogTimeout = 1.", @"HKLM\SYSTEM\CurrentControlSet\Services\intelppm\Parameters", "AmliWatchdogTimeout", 1, 10),
            ("intel-watchdog-timeout", "Intel: Minimize IntelPPM Watchdog Timeout (1ms)", TweakCategory.Hardware, "Intel", false, "Sets WatchdogTimeout = 1.", @"HKLM\SYSTEM\CurrentControlSet\Services\intelppm\Parameters", "WatchdogTimeout", 1, 10),
            ("intel-igpu-boost", "Intel: Enable Intel Graphics Performance Boost", TweakCategory.Hardware, "Intel", true, "Optimizes Intel overlay quality flag.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "Disable_OverlayDSQualityEnhancement", 0, 0),
            ("intel-turbo-bias", "Intel: Maximum Turbo Boost Energy Performance Bias (EPP = 0)", TweakCategory.Hardware, "Intel", true, "Unlocks EPP power setting attribute.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerSettings\54533251-82be-4824-96c1-47b60b740d00\36687f9e-e3a5-4dbf-b1dc-15eb381c6863", "Attributes", 2, 1),
            ("intel-core-parking-unhide", "Intel / Hybrid CPU: Unhide Processor Core Parking Controls", TweakCategory.Hardware, "Intel", true, "Unlocks core parking attributes.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerSettings\54533251-82be-4824-96c1-47b60b740d00\0cc5b647-c1df-4637-891a-dec35c318583", "Attributes", 2, 1),
            ("intel-hetero-policy", "Intel Hybrid (12th–15th Gen): Favor P-Cores for Foreground Apps", TweakCategory.Hardware, "Intel", true, "Unlocks HeteroPolicy scheduling attribute.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerSettings\54533251-82be-4824-96c1-47b60b740d00\7f2f5cfa-f10c-4823-b5e1-e93ae85f46b5", "Attributes", 2, 1),
            ("intel-guc-submission", "Intel Arc: Enable GuC Hardware Command Submission", TweakCategory.Hardware, "Intel", true, "Sets EnableGuC = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "EnableGuC", 1, 1),
            ("intel-dpst-off", "Intel: Disable Display Power Saving Technology (DPST)", TweakCategory.Hardware, "Intel", true, "Sets DPSTEnable = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "DPSTEnable", 0, 1),
            ("intel-d3-latency", "Intel Graphics: Minimize D3 Transition Latency", TweakCategory.Hardware, "Intel", true, "Sets D3PCLatency = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "D3PCLatency", 1, 0),
            ("intel-fbc-off", "Intel Graphics: Disable Frame Buffer Compression (FBC)", TweakCategory.Hardware, "Intel", false, "Sets FBCEnable = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "FBCEnable", 0, 1),
            ("intel-adaptive-sync", "Intel Arc: Enable Adaptive Sync / VRR Support", TweakCategory.Hardware, "Intel", true, "Sets AdaptiveSyncEnable = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000", "AdaptiveSyncEnable", 1, 0),
            ("intel-speed-shift", "Intel CPU: Enable Hardware P-States (HWP / Speed Shift)", TweakCategory.Hardware, "Intel", true, "Unlocks HWP attribute.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerSettings\54533251-82be-4824-96c1-47b60b740d00\75b0ae3f-bce0-45a7-8c89-c9611c25e100", "Attributes", 2, 1),

            // Debloater services & apps
            ("deb-svc-bcastdvr", "Service: Disable GameDVR & Broadcast User Service (BcastDVRUserService)", TweakCategory.Debloater, "Xbox & Gaming", true, "Disables background Game Bar broadcast capture service.", @"HKLM\SYSTEM\CurrentControlSet\Services\BcastDVRUserService", "Start", 4, 3),
            ("deb-svc-phone", "Service: Set Phone Service (PhoneSvc) to Manual", TweakCategory.Debloater, "Windows Services", true, "Sets Phone Link background telephony service to Manual.", @"HKLM\SYSTEM\CurrentControlSet\Services\PhoneSvc", "Start", 3, 2),
            ("deb-svc-retaildemo", "Service: Disable Retail Demo Service (RetailDemo)", TweakCategory.Debloater, "Windows Services", true, "Disables store kiosk demo service.", @"HKLM\SYSTEM\CurrentControlSet\Services\RetailDemo", "Start", 4, 3),
            ("deb-svc-remotereg", "Service: Disable Remote Registry (RemoteRegistry)", TweakCategory.Debloater, "Windows Services", true, "Hardens security by disabling remote registry edits.", @"HKLM\SYSTEM\CurrentControlSet\Services\RemoteRegistry", "Start", 4, 3),
            ("deb-svc-wisvc", "Service: Set Windows Insider Service (wisvc) to Manual", TweakCategory.Debloater, "Windows Services", true, "Sets Insider flighting service to Manual.", @"HKLM\SYSTEM\CurrentControlSet\Services\wisvc", "Start", 3, 3),
            ("deb-svc-wpn", "Service: Set Push Notifications User Service to Manual", TweakCategory.Debloater, "Windows Services", false, "Reduces background toast notification polling.", @"HKLM\SYSTEM\CurrentControlSet\Services\WpnUserService", "Start", 3, 2),
            ("deb-svc-biometric", "Service: Set Windows Biometric Service (WbioSrvc) to Manual", TweakCategory.Debloater, "Windows Services", false, "Set Manual if you don't use fingerprint or Windows Hello camera.", @"HKLM\SYSTEM\CurrentControlSet\Services\WbioSrvc", "Start", 3, 2),
            ("deb-svc-tablet", "Service: Disable Touch Keyboard & Handwriting (TabletInputService)", TweakCategory.Debloater, "Windows Services", false, "Safe to disable on non-touchscreen desktops.", @"HKLM\SYSTEM\CurrentControlSet\Services\TabletInputService", "Start", 4, 3),
            ("deb-svc-sensor", "Service: Disable Sensor Monitoring Service (SensrSvc)", TweakCategory.Debloater, "Windows Services", false, "Safe on desktops without ambient light/orientation sensors.", @"HKLM\SYSTEM\CurrentControlSet\Services\SensrSvc", "Start", 4, 3),
            ("deb-svc-wallet", "Service: Disable Windows Wallet Service (WalletService)", TweakCategory.Debloater, "Windows Services", true, "Disables deprecated Windows Wallet background service.", @"HKLM\SYSTEM\CurrentControlSet\Services\WalletService", "Start", 4, 3),
            ("deb-svc-workfolders", "Service: Set Work Folders (workfolderssvc) to Manual", TweakCategory.Debloater, "Windows Services", true, "Sets enterprise Work Folders sync service to Manual.", @"HKLM\SYSTEM\CurrentControlSet\Services\workfolderssvc", "Start", 3, 3),
            ("deb-svc-dmwappush", "Service: Disable WAP Push Message Routing (dmwappushservice)", TweakCategory.Debloater, "Windows Services", true, "Disables telemetry WAP push message routing service.", @"HKLM\SYSTEM\CurrentControlSet\Services\dmwappushservice", "Start", 4, 3),
            ("deb-svc-dps", "Service: Set Diagnostic Policy Service (DPS) to Manual", TweakCategory.Debloater, "Windows Services", false, "Reduces background diagnostic troubleshooting overhead.", @"HKLM\SYSTEM\CurrentControlSet\Services\DPS", "Start", 3, 2),
            ("deb-svc-pcasvc", "Service: Set Program Compatibility Assistant (PcaSvc) to Manual", TweakCategory.Debloater, "Windows Services", false, "Stops continuous legacy compatibility monitoring.", @"HKLM\SYSTEM\CurrentControlSet\Services\PcaSvc", "Start", 3, 2),
            ("deb-svc-trkwks", "Service: Set Distributed Link Tracking Client (TrkWks) to Manual", TweakCategory.Debloater, "Windows Services", true, "Stops NTFS shortcut link tracking across network drives.", @"HKLM\SYSTEM\CurrentControlSet\Services\TrkWks", "Start", 3, 2),
            ("deb-svc-iphlpsvc", "Service: Set IP Helper (iphlpsvc) to Manual", TweakCategory.Debloater, "Windows Services", false, "Sets IPv6 transition helper service to Manual.", @"HKLM\SYSTEM\CurrentControlSet\Services\iphlpsvc", "Start", 3, 2),
            ("deb-svc-themes", "Service: Keep Themes Service Manual (Optional Classic Look)", TweakCategory.Debloater, "Windows Services", false, "Sets Themes service startup mode to Manual.", @"HKLM\SYSTEM\CurrentControlSet\Services\Themes", "Start", 3, 2),
            ("deb-edge-sidebar", "Microsoft Edge: Disable Edge Sidebar & Copilot Hub", TweakCategory.Debloater, "Microsoft Apps", true, "Removes Edge right-hand sidebar apps.", @"HKLM\SOFTWARE\Policies\Microsoft\Edge", "HubsSidebarEnabled", 0, 1),
            ("deb-edge-bg-mode", "Microsoft Edge: Disable Background Mode When Closed", TweakCategory.Debloater, "Microsoft Apps", true, "Stops Edge processes from lingering after closing the browser.", @"HKLM\SOFTWARE\Policies\Microsoft\Edge", "BackgroundModeEnabled", 0, 1),
            ("deb-edge-shopping", "Microsoft Edge: Disable Built-In Shopping & Coupons", TweakCategory.Debloater, "Microsoft Apps", true, "Removes Edge shopping price-comparison popups.", @"HKLM\SOFTWARE\Policies\Microsoft\Edge", "EdgeShoppingAssistantEnabled", 0, 1),
            ("deb-edge-collections", "Microsoft Edge: Disable Collections & Rewards Prompts", TweakCategory.Debloater, "Microsoft Apps", true, "Disables Microsoft Rewards and Collections popups in Edge.", @"HKLM\SOFTWARE\Policies\Microsoft\Edge", "ShowMicrosoftRewards", 0, 1),
            ("deb-edge-first-run", "Microsoft Edge: Disable First-Run Welcome Wizard", TweakCategory.Debloater, "Microsoft Apps", true, "Skips Edge onboarding wizard on new profiles.", @"HKLM\SOFTWARE\Policies\Microsoft\Edge", "HideFirstRunExperience", 1, 0),
            ("deb-edge-diag", "Microsoft Edge: Disable Diagnostic Data Collection", TweakCategory.Debloater, "Microsoft Apps", true, "Sets DiagnosticData = 0 in Edge policies.", @"HKLM\SOFTWARE\Policies\Microsoft\Edge", "DiagnosticData", 0, 1),
            ("deb-edge-gamer-mode", "Microsoft Edge: Disable Edge Gamer Mode Bloat", TweakCategory.Debloater, "Microsoft Apps", true, "Disables Edge gaming homepage/sidebar integration.", @"HKLM\SOFTWARE\Policies\Microsoft\Edge", "GamerModeEnabled", 0, 1),
            ("deb-chrome-bg", "Google Chrome: Disable Background Apps After Close", TweakCategory.Debloater, "Browser Debloat", true, "Stops Chrome extensions from running in the tray after exit.", @"HKLM\SOFTWARE\Policies\Google\Chrome", "BackgroundModeEnabled", 0, 1),
            ("deb-chrome-metrics", "Google Chrome: Disable Usage & Crash Metrics Reporting", TweakCategory.Debloater, "Browser Debloat", true, "Sets MetricsReportingEnabled = 0 in Chrome policy.", @"HKLM\SOFTWARE\Policies\Google\Chrome", "MetricsReportingEnabled", 0, 1),
            ("deb-consumer-features", "Disable Windows Consumer Features (Auto-Installed Bloat)", TweakCategory.Debloater, "Microsoft Apps", true, "Sets DisableWindowsConsumerFeatures = 1 via CloudContent policy.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\CloudContent", "DisableWindowsConsumerFeatures", 1, 0),
            ("deb-spotlight-disable", "Disable Windows Spotlight Cloud Content", TweakCategory.Debloater, "Microsoft Apps", true, "Sets DisableWindowsSpotlightFeatures = 1.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\CloudContent", "DisableWindowsSpotlightFeatures", 1, 0),
            ("deb-meet-now", "Disable Taskbar 'Meet Now' Icon", TweakCategory.Debloater, "Microsoft Apps", true, "Hides Meet Now video call icon from system tray.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", "HideSCAMeetNow", 1, 0),
            ("deb-people-bar", "Disable Taskbar People Bar", TweakCategory.Debloater, "Microsoft Apps", true, "Hides People contacts bar on taskbar.", @"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced\People", "PeopleBand", 0, 1),

            // Network
            ("net-dns-cache-neg", "Disable Negative DNS Cache Entries", TweakCategory.Network, "DNS & Resolver", true, "Prevents Windows from caching failed DNS lookups for 15 minutes.", @"HKLM\SYSTEM\CurrentControlSet\Services\Dnscache\Parameters", "MaxNegativeCacheTtl", 0, 900),
            ("net-dns-cache-ttl", "Optimize Positive DNS Cache TTL (3600s)", TweakCategory.Network, "DNS & Resolver", true, "Caches resolved game server domains cleanly for 1 hour.", @"HKLM\SYSTEM\CurrentControlSet\Services\Dnscache\Parameters", "MaxCacheTtl", 3600, 86400),
            ("net-llmnr-disable", "Disable LLMNR Multicast Name Resolution", TweakCategory.Network, "Protocol & Routing", true, "Stops noisy multicast name broadcasts and improves LAN security.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows NT\DNSClient", "EnableMulticast", 0, 1),
            ("net-netbios-disable", "Disable NetBIOS Over TCP/IP Legacy Broadcasts", TweakCategory.Network, "Protocol & Routing", true, "Eliminates legacy NetBIOS port 137/138 broadcast traffic.", @"HKLM\SYSTEM\CurrentControlSet\Services\NetBT\Parameters", "NodeType", 2, 1),
            ("net-qos-reserved-bw", "Remove 20% QoS Reservable Bandwidth Cap", TweakCategory.Network, "Latency & Throughput", true, "Sets NonBestEffortLimit = 0 so Windows doesn't reserve 20% bandwidth.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\Psched", "NonBestEffortLimit", 0, 20),
            ("net-qos-timer-res", "Set QoS Packet Scheduler Timer Resolution to 1ms", TweakCategory.Network, "Latency & Throughput", true, "Sets TimerResolution = 1 under Psched.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\Psched", "TimerResolution", 1, 10),
            ("net-tcp-timestamps", "Disable TCP RFC 1323 Timestamps Overhead", TweakCategory.Network, "Latency & Throughput", false, "Removes 12-byte TCP timestamp header overhead per packet.", @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters", "Tcp1323Opts", 0, 1),
            ("net-tcp-max-syn", "Optimize TCP MaxSynRetransmissions (2)", TweakCategory.Network, "Latency & Throughput", true, "Speeds up connection recovery on dropped SYN packets.", @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters", "TcpMaxSynRetransmissions", 2, 4),
            ("net-tcp-fast-open", "Enable TCP Fast Open (TFO)", TweakCategory.Network, "Latency & Throughput", true, "Allows data transmission during initial TCP handshake.", @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters", "EnableTCPFastOpen", 1, 0),
            ("net-smb-compression", "Enable SMB Direct Compression for LAN Transfers", TweakCategory.Network, "Protocol & Routing", true, "Accelerates file copies across local Windows PCs.", @"HKLM\SYSTEM\CurrentControlSet\Services\LanmanServer\Parameters", "EnableCompressedTraffic", 1, 0),
            ("net-lanman-maxcmds", "Increase LanmanWorkstation MaxCmds (64)", TweakCategory.Network, "Protocol & Routing", true, "Improves concurrent SMB network share throughput.", @"HKLM\SYSTEM\CurrentControlSet\Services\LanmanWorkstation\Parameters", "MaxCmds", 64, 15),
            ("net-wifi-scan-bg", "Reduce Background Wi-Fi Roaming Scan Frequency", TweakCategory.Network, "Adapter Power", true, "Minimizes periodic Wi-Fi channel scan lag spikes while gaming.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e972-e325-11ce-bfc1-08002be10318}\0001", "ScanWhenAssociated", 0, 1),
            ("net-nic-eee-off", "Disable Energy-Efficient Ethernet (EEE / Green Ethernet)", TweakCategory.Network, "Adapter Power", true, "Prevents physical PHY link micro-sleep between packets.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e972-e325-11ce-bfc1-08002be10318}\0001", "EEELinkAdvertisement", 0, 1),
            ("net-nic-int-mod", "Disable NIC Interrupt Moderation (Lowest Ping)", TweakCategory.Network, "Adapter Power", false, "Delivers incoming packets to CPU immediately without batching.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0001", "InterruptModeration", 0, 1),
            ("net-nic-flow-ctrl", "Disable NIC Flow Control Pause Frames", TweakCategory.Network, "Adapter Power", false, "Prevents Ethernet pause frames from stalling packet bursts.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e972-e325-11ce-bfc1-08002be10318}\0001", "FlowControl", 0, 3),
            ("net-nic-wol-off", "Disable Wake-on-LAN Magic Packet Wakeups", TweakCategory.Network, "Adapter Power", false, "Stops NIC from waking PC from sleep on LAN packets.", @"HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e972-e325-11ce-bfc1-08002be10318}\0001", "EnablePME", 0, 1),
            ("net-ncsi-probe", "Disable Active NCSI Internet Connectivity Probing", TweakCategory.Network, "Privacy & Telemetry", false, "Stops Windows from pinging msftconnecttest.com on network change.", @"HKLM\SYSTEM\CurrentControlSet\Services\NlaSvc\Parameters\Internet", "EnableActiveProbing", 0, 1),
            ("net-ipv6-privacy", "Disable Temporary IPv6 Privacy Address Churn", TweakCategory.Network, "Protocol & Routing", false, "Keeps stable IPv6 interface identifiers.", @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters", "UseTemporaryAddresses", 0, 1),
            ("net-isatap-off", "Disable ISATAP IPv6 Transition Tunnel", TweakCategory.Network, "Protocol & Routing", true, "Removes legacy ISATAP tunneling interface overhead.", @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters", "DisableIsatap", 1, 0),
            ("net-6to4-off", "Disable 6to4 IPv6 Transition Tunnel", TweakCategory.Network, "Protocol & Routing", true, "Removes legacy 6to4 tunneling adapter overhead.", @"HKLM\SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters", "Disable6to4", 1, 0),

            // Advanced
            ("adv-games-gpu-prio", "MMCSS Games: Set GPU Priority = 8 & Priority = 6", TweakCategory.Advanced, "Gaming Scheduler", true, "Prioritizes Games task profile in Multimedia Class Scheduler.", @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "GPU Priority", 8, 2),
            ("adv-games-sched-cat", "MMCSS Games: Set Scheduling Priority = 6 (High)", TweakCategory.Advanced, "Gaming Scheduler", true, "Raises Games task CPU scheduling weight.", @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "Priority", 6, 2),
            ("adv-games-affinity", "MMCSS Games: Allow All CPU Cores (Affinity = 0)", TweakCategory.Advanced, "Gaming Scheduler", true, "Ensures no artificial core mask restricts game threads.", @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "Affinity", 0, 0),
            ("adv-audio-low-latency", "MMCSS Pro Audio: Minimize Audio Buffer Latency", TweakCategory.Advanced, "Gaming Scheduler", true, "Optimizes Pro Audio task priority to prevent audio crackling.", @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Pro Audio", "GPU Priority", 8, 1),
            ("adv-large-system-cache", "Disable LargeSystemCache (Prioritize App RAM Over File Cache)", TweakCategory.Advanced, "File System & Memory", true, "Keeps RAM reserved for active games/apps instead of disk cache.", @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management", "LargeSystemCache", 0, 0),
            ("adv-iopage-lock", "Increase IoPageLockLimit for Faster Direct Disk I/O", TweakCategory.Advanced, "File System & Memory", true, "Raises I/O lock buffer limit for large game asset streaming.", @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management", "IoPageLockLimit", 16710656, 0),
            ("adv-clear-pagefile-off", "Disable ClearPageFileAtShutdown (Faster Reboots)", TweakCategory.Advanced, "File System & Memory", true, "Skips zero-filling pagefile.sys on every shutdown.", @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management", "ClearPageFileAtShutdown", 0, 0),
            ("adv-sys-cache-limit", "Set SecondLevelDataCache (L2/L3 Hint)", TweakCategory.Advanced, "CPU & Kernel", false, "Hints CPU cache size to legacy memory manager routines.", @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management", "SecondLevelDataCache", 1024, 0),
            ("adv-irq8-priority", "Boost CMOS Real-Time Clock IRQ8 Priority", TweakCategory.Advanced, "CPU & Kernel", false, "Sets IRQ8Priority = 1 under PriorityControl.", @"HKLM\SYSTEM\CurrentControlSet\Control\PriorityControl", "IRQ8Priority", 1, 0),
            ("adv-global-timer-res", "Enable GlobalTimerResolutionRequests (Win11 22H2+)", TweakCategory.Advanced, "CPU & Kernel", true, "Allows foreground apps to request 0.5ms–1ms system timer resolution.", @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\kernel", "GlobalTimerResolutionRequests", 1, 0),
            ("adv-serialize-timer", "Disable SerializeTimerExpiration", TweakCategory.Advanced, "CPU & Kernel", false, "Allows parallel timer expiration across CPU cores.", @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\kernel", "SerializeTimerExpiration", 0, 1),
            ("adv-autoboost-enable", "Keep Thread Priority AutoBoost Enabled (DisableAutoBoost = 0)", TweakCategory.Advanced, "CPU & Kernel", true, "Prevents priority inversion deadlocks on locked mutexes.", @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\kernel", "DisableAutoBoost", 0, 0),
            ("adv-thread-dpc-off", "Disable Threaded DPCs (ThreadDpcEnable = 0)", TweakCategory.Advanced, "CPU & Kernel", false, "Executes DPC routines immediately at DISPATCH_LEVEL.", @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\kernel", "ThreadDpcEnable", 0, 1),
            ("adv-sensor-watchdog-off", "Disable Power Sensor Watchdog", TweakCategory.Advanced, "CPU & Kernel", false, "Sets DisableSensorWatchdog = 1 under Control\\Power.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "DisableSensorWatchdog", 1, 0),
            ("adv-vsync-latency-upd", "Enable Fast VSync Latency Update (DisableVsyncLatencyUpdate = 0)", TweakCategory.Advanced, "CPU & Kernel", true, "Keeps VSync latency feedback active.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "DisableVsyncLatencyUpdate", 0, 0),
            ("adv-qos-idle-procs", "Disable QoS Managing Idle Processors", TweakCategory.Advanced, "CPU & Kernel", false, "Sets QosManagesIdleProcessors = 0 under Control\\Power.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "QosManagesIdleProcessors", 0, 1),
            ("adv-sleep-diag-off", "Disable Sleep Reliability Detailed Diagnostics", TweakCategory.Advanced, "CPU & Kernel", true, "Sets SleepReliabilityDetailedDiagnostics = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "SleepReliabilityDetailedDiagnostics", 0, 1),
            ("adv-event-proc-off", "Disable Power Event Processor Overhead", TweakCategory.Advanced, "CPU & Kernel", false, "Sets EventProcessorEnabled = 0 under Control\\Power.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "EventProcessorEnabled", 0, 1),
            ("adv-calc-util-off", "Disable PerfCalculateActualUtilization", TweakCategory.Advanced, "CPU & Kernel", false, "Sets PerfCalculateActualUtilization = 0 under Control\\Power.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "PerfCalculateActualUtilization", 0, 1),
            ("adv-tdr-ddi-delay", "Minimize GraphicsDrivers TdrDdiDelay", TweakCategory.Advanced, "GPU & Display", false, "Sets TdrDdiDelay = 0 under Control\\GraphicsDrivers.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "TdrDdiDelay", 0, 5),
            ("adv-tdr-limit-count", "Minimize GraphicsDrivers TdrLimitCount", TweakCategory.Advanced, "GPU & Display", false, "Sets TdrLimitCount = 0 under Control\\GraphicsDrivers.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "TdrLimitCount", 0, 5),
            ("adv-tdr-limit-time", "Minimize GraphicsDrivers TdrLimitTime", TweakCategory.Advanced, "GPU & Display", false, "Sets TdrLimitTime = 0 under Control\\GraphicsDrivers.", @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "TdrLimitTime", 0, 60),
            ("adv-usb-selective-suspend", "Disable USB Selective Suspend (Zero Mouse/Keyboard Sleep)", TweakCategory.Advanced, "Input & USB", true, "Prevents USB gaming mice and DACs from entering low-power suspend.", @"HKLM\SYSTEM\CurrentControlSet\Services\USB", "DisableSelectiveSuspend", 1, 0),
            ("adv-hid-idle-off", "Disable HID Gaming Peripheral Power Saving", TweakCategory.Advanced, "Input & USB", true, "Keeps USB HID polling rate locked at 1000Hz–8000Hz.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerSettings\2a737441-1930-4402-8d77-b2bebba308a3\48e6b7a6-50f5-4782-a5d4-53bb8f07e226", "Attributes", 2, 1),
            ("adv-pcie-aspm-unhide", "Unhide PCI Express Link State Power Management (ASPM)", TweakCategory.Advanced, "PCIe & Storage", true, "Unlocks PCIe ASPM settings in Power Options so you can set Off.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerSettings\501a4d13-42af-4429-9fd1-a8218c268e20\ee12f906-d277-404b-b6da-e5fa1a576df5", "Attributes", 2, 1),
            ("adv-nvme-idle-unhide", "Unhide Primary NVMe Idle Timeout in Power Options", TweakCategory.Advanced, "PCIe & Storage", true, "Exposes NVMe idle power timeout controls.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerSettings\0012ee47-9041-4b5d-9b77-535fba8b1442\d639518a-e56d-4345-8af2-b9f32fb26109", "Attributes", 2, 1),
            ("adv-vbs-disable", "Disable Virtualization-Based Security (VBS) Master Switch", TweakCategory.Advanced, "Security & Admin", false, "Sets EnableVirtualizationBasedSecurity = 0 under DeviceGuard.", @"HKLM\SYSTEM\CurrentControlSet\Control\DeviceGuard", "EnableVirtualizationBasedSecurity", 0, 1),
            ("adv-dma-guard-off", "Disable Kernel DMA Protection Override", TweakCategory.Advanced, "Security & Admin", false, "Sets DeviceEnumerationPolicy = 1 under DmaGuard.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\Kernel DMA Protection", "DeviceEnumerationPolicy", 1, 0),
            ("adv-smartscreen-off", "Disable SmartScreen App Reputation Filter", TweakCategory.Advanced, "Security & Admin", false, "Sets EnableSmartScreen = 0 under Explorer policies.", @"HKLM\SOFTWARE\Policies\Microsoft\Windows\System", "EnableSmartScreen", 0, 1),
            ("adv-ts-fdeny-off", "Allow Remote Desktop Connections (fDenyTSConnections = 0)", TweakCategory.Advanced, "Remote & Admin", false, "Enables RDP incoming connections on the machine.", @"HKLM\SYSTEM\CurrentControlSet\Control\Terminal Server", "fDenyTSConnections", 0, 1),
            ("pwr-lat-default", "Power: Set LatencyToleranceDefault = 1", TweakCategory.Advanced, "Power Latency", false, "Sets LatencyToleranceDefault = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "LatencyToleranceDefault", 1, 0),
            ("pwr-lat-fsvp", "Power: Set LatencyToleranceFSVP = 1", TweakCategory.Advanced, "Power Latency", false, "Sets LatencyToleranceFSVP = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "LatencyToleranceFSVP", 1, 0),
            ("pwr-lat-perf", "Power: Set LatencyTolerancePerfOverride = 1", TweakCategory.Advanced, "Power Latency", false, "Sets LatencyTolerancePerfOverride = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "LatencyTolerancePerfOverride", 1, 0),
            ("pwr-lat-screenoff", "Power: Set LatencyToleranceScreenOffIR = 1", TweakCategory.Advanced, "Power Latency", false, "Sets LatencyToleranceScreenOffIR = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "LatencyToleranceScreenOffIR", 1, 0),
            ("pwr-lat-vsync", "Power: Set LatencyToleranceVSyncEnabled = 1", TweakCategory.Advanced, "Power Latency", false, "Sets LatencyToleranceVSyncEnabled = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "LatencyToleranceVSyncEnabled", 1, 0),
            ("pwr-lat-idle0", "Power: Set DefaultLatencyToleranceIdle0 = 1", TweakCategory.Advanced, "Power Latency", false, "Sets DefaultLatencyToleranceIdle0 = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "DefaultLatencyToleranceIdle0", 1, 0),
            ("pwr-lat-idle1", "Power: Set DefaultLatencyToleranceIdle1 = 1", TweakCategory.Advanced, "Power Latency", false, "Sets DefaultLatencyToleranceIdle1 = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "DefaultLatencyToleranceIdle1", 1, 0),
            ("pwr-lat-memory", "Power: Set DefaultLatencyToleranceMemory = 1", TweakCategory.Advanced, "Power Latency", false, "Sets DefaultLatencyToleranceMemory = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "DefaultLatencyToleranceMemory", 1, 0),
            ("pwr-lat-nocontext", "Power: Set DefaultLatencyToleranceNoContext = 1", TweakCategory.Advanced, "Power Latency", false, "Sets DefaultLatencyToleranceNoContext = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "DefaultLatencyToleranceNoContext", 1, 0),
            ("pwr-lat-timer", "Power: Set DefaultLatencyToleranceTimerPeriod = 1", TweakCategory.Advanced, "Power Latency", false, "Sets DefaultLatencyToleranceTimerPeriod = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "DefaultLatencyToleranceTimerPeriod", 1, 0),
            ("pwr-mem-refresh-lat", "Power: Set DefaultMemoryRefreshLatencyToleranceActivelyUsed = 1", TweakCategory.Advanced, "Power Latency", false, "Sets DefaultMemoryRefreshLatencyToleranceActivelyUsed = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "DefaultMemoryRefreshLatencyToleranceActivelyUsed", 1, 0),
            ("pwr-unpark-count", "Power: Set InitialUnparkCount = 100 (All Cores Unparked)", TweakCategory.Advanced, "Power Latency", true, "Sets InitialUnparkCount = 100.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "InitialUnparkCount", 100, 0),
            ("pwr-min-throttle", "Power: Set MinimumThrottlePercent = 0", TweakCategory.Advanced, "Power Latency", true, "Sets MinimumThrottlePercent = 0.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "MinimumThrottlePercent", 0, 5),
            ("pwr-max-perf", "Power: Set MaximumPerformancePercent = 100", TweakCategory.Advanced, "Power Latency", true, "Sets MaximumPerformancePercent = 100.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "MaximumPerformancePercent", 100, 100),
            ("pwr-low-lat-scale", "Power: Set LowLatencyScalingPercentage = 100", TweakCategory.Advanced, "Power Latency", true, "Sets LowLatencyScalingPercentage = 100.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "LowLatencyScalingPercentage", 100, 0),
            ("pwr-highest-perf", "Power: Enable HighestPerformance Flag", TweakCategory.Advanced, "Power Latency", true, "Sets HighestPerformance = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "HighestPerformance", 1, 0),
            ("pwr-exit-lat-check", "Power: Enable ExitLatencyCheckEnabled = 1", TweakCategory.Advanced, "Power Latency", false, "Sets ExitLatencyCheckEnabled = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "ExitLatencyCheckEnabled", 1, 0),
            ("pwr-transition-lat", "Power: Set TransitionLatency = 1", TweakCategory.Advanced, "Power Latency", false, "Sets TransitionLatency = 1.", @"HKLM\SYSTEM\CurrentControlSet\Control\Power", "TransitionLatency", 1, 0),
        };

        foreach (var e in extraTweaks)
        {
            if (e.Key == "Start")
            {
                AddSvc(e.Id, e.Name, e.Cat, e.Sub, e.Rec, true, e.Desc,
                    $"Sets {e.Path}\\Start = {e.Apply}.",
                    "Reduces background overhead.", "Can be reverted anytime in Backup & Fixes.",
                    e.Path.Split('\\').Last(), e.Apply, e.Restore,
                    $"Restore {e.Name.Replace("Service: Disable ", "").Replace("Service: Set ", "")}",
                    $"Restores {e.Path} to default startup.");
            }
            else
            {
                AddDword(e.Id, e.Name, e.Cat, e.Sub, e.Rec, true, e.Desc,
                    $"Sets {e.Path}\\{e.Key} = {e.Apply}.",
                    "Optimizes responsiveness and reduces background overhead.",
                    e.Rec ? "Safe, reversible adjustment." : "Optional advanced adjustment; revert if undesired.",
                    e.Path.StartsWith("HKLM", StringComparison.OrdinalIgnoreCase), false,
                    e.Path, e.Key, e.Apply, e.Restore,
                    $"Restore {e.Name}", $"Resets {e.Key} back to Windows default ({e.Restore}).");
            }
        }

        return list;
    }
}
