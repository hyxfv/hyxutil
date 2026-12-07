const state = {
  tab: "Home",
  metricTab: "CPU",
  search: "",
  subFilter: "All",
  isAdmin: false,
  tweaks: [],
  inventory: null,
  cleanup: [],
  services: [],
  startup: [],
  appx: [],
  adapters: [],
  cpuPercent: 0,
  gpuPercent: 0,
  ramPercent: 0,
  ramText: "",
  cpuSeries: Array(25).fill(0),
  gpuSeries: Array(25).fill(0),
  ramSeries: Array(25).fill(0),
  quickstartDone: {
    clean: false,
    backup: false,
    tweak: false,
    debloat: false,
    optimizeApp: false
  }
};

const hitAudio = new Audio("sounds/hit.mp3");
hitAudio.volume = 0.65;

function playHitSound() {
  try {
    hitAudio.currentTime = 0;
    hitAudio.play().catch(() => {});
  } catch {}
}

document.addEventListener("click", (e) => {
  if (e.target.closest("button, .switch, .filter-pill, .qs-item")) {
    playHitSound();
  }
});

const pending = new Map();

function hostCall(action, payload = {}, timeoutMs = 6000) {
  return new Promise((resolve, reject) => {
    if (!window.chrome || !window.chrome.webview) {
      reject(new Error("WebView2 bridge unavailable"));
      return;
    }
    const requestId = crypto.randomUUID();
    const timer = setTimeout(() => {
      if (pending.has(requestId)) {
        pending.delete(requestId);
        reject(new Error(`Timed out waiting for ${action}`));
      }
    }, timeoutMs);

    pending.set(requestId, {
      resolve: (val) => { clearTimeout(timer); resolve(val); },
      reject: (err) => { clearTimeout(timer); reject(err); }
    });

    window.chrome.webview.postMessage(JSON.stringify({ action, requestId, payload }));
  });
}

if (window.chrome && window.chrome.webview) {
  window.chrome.webview.addEventListener("message", (ev) => {
    const msg = typeof ev.data === "string" ? JSON.parse(ev.data) : ev.data;
    if (msg.type === "telemetry") {
      updateTelemetry(msg.payload);
      return;
    }
    if (msg.requestId && pending.has(msg.requestId)) {
      const { resolve, reject } = pending.get(msg.requestId);
      pending.delete(msg.requestId);
      if (msg.success) resolve(msg.data);
      else reject(new Error(msg.message || "Operation failed"));
    }
  });
}

function setStatus(text) {
  const el = document.getElementById("status-text");
  if (el) el.textContent = text;
}

function getActiveSeries() {
  if (state.metricTab === "GPU") {
    return { series: state.gpuSeries, color: "#a855f7", fillTop: "rgba(168,85,247,0.34)" };
  }
  if (state.metricTab === "RAM") {
    return { series: state.ramSeries, color: "#22c55e", fillTop: "rgba(34,197,94,0.30)" };
  }
  return { series: state.cpuSeries, color: "#6366f1", fillTop: "rgba(99,102,241,0.34)" };
}

function renderAxisGraph() {
  const canvas = document.getElementById("merged-graph-canvas");
  if (!canvas) return;
  const host = canvas.parentElement;
  const w = canvas.width = host ? host.clientWidth : 640;
  const h = canvas.height = host ? host.clientHeight : 205;
  const ctx = canvas.getContext("2d");
  ctx.clearRect(0, 0, w, h);

  const padLeft = 44;
  const padRight = 18;
  const padTop = 14;
  const padBottom = 26;
  const plotW = Math.max(40, w - padLeft - padRight);
  const plotH = Math.max(40, h - padTop - padBottom);

  // Y-axis grid lines (0%, 20%, 40%, 60%, 80%, 100%)
  ctx.font = "11px -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif";
  ctx.textAlign = "right";
  ctx.textBaseline = "middle";

  for (let pct = 0; pct <= 100; pct += 20) {
    const y = padTop + plotH - (pct / 100) * plotH;
    ctx.strokeStyle = "rgba(255,255,255,0.05)";
    ctx.lineWidth = 1;
    ctx.beginPath();
    ctx.moveTo(padLeft, y);
    ctx.lineTo(padLeft + plotW, y);
    ctx.stroke();

    ctx.fillStyle = "#71717a";
    ctx.fillText(`${pct}%`, padLeft - 8, y);
  }

  // X-axis time labels (60 seconds .. 0 seconds)
  const xLabels = ["60 seconds", "45 seconds", "30 seconds", "15 seconds", "0 seconds"];
  ctx.textBaseline = "top";
  xLabels.forEach((lbl, idx) => {
    const x = padLeft + (idx / (xLabels.length - 1)) * plotW;
    ctx.textAlign = idx === 0 ? "left" : (idx === xLabels.length - 1 ? "right" : "center");
    ctx.fillStyle = "#71717a";
    ctx.fillText(lbl, x, padTop + plotH + 8);
  });

  const { series, color, fillTop } = getActiveSeries();
  const len = series.length;
  if (len < 2) return;

  const pts = series.map((val, i) => {
    const clamped = Math.min(100, Math.max(0, Number(val) || 0));
    const x = padLeft + (i / (len - 1)) * plotW;
    const y = padTop + plotH - (clamped / 100) * plotH;
    return { x, y };
  });

  // Area gradient fill
  const grad = ctx.createLinearGradient(0, padTop, 0, padTop + plotH);
  grad.addColorStop(0, fillTop);
  grad.addColorStop(1, "rgba(11, 11, 17, 0.0)");

  ctx.beginPath();
  ctx.moveTo(pts[0].x, padTop + plotH);
  pts.forEach(p => ctx.lineTo(p.x, p.y));
  ctx.lineTo(pts[pts.length - 1].x, padTop + plotH);
  ctx.closePath();
  ctx.fillStyle = grad;
  ctx.fill();

  // Line stroke
  ctx.beginPath();
  ctx.strokeStyle = color;
  ctx.lineWidth = 2.2;
  pts.forEach((p, i) => {
    if (i === 0) ctx.moveTo(p.x, p.y);
    else ctx.lineTo(p.x, p.y);
  });
  ctx.stroke();

  // Current point marker
  const last = pts[pts.length - 1];
  ctx.beginPath();
  ctx.arc(last.x, last.y, 4, 0, Math.PI * 2);
  ctx.fillStyle = color;
  ctx.fill();
}

function updateTelemetry(sample) {
  const cpu = Number(sample.cpuPercent) || 0;
  const gpu = Number(sample.gpuPercent ?? (cpu * 0.65 + 6)) || 0;
  const ram = Number(sample.ramPercent) || 0;

  state.cpuPercent = cpu;
  state.gpuPercent = gpu;
  state.ramPercent = ram;
  state.ramText = `${Number(sample.usedRamGb || 0).toFixed(1)} / ${Number(sample.totalRamGb || 0).toFixed(1)} GB`;

  state.cpuSeries.push(cpu);
  if (state.cpuSeries.length > 25) state.cpuSeries.shift();

  state.gpuSeries.push(gpu);
  if (state.gpuSeries.length > 25) state.gpuSeries.shift();

  state.ramSeries.push(ram);
  if (state.ramSeries.length > 25) state.ramSeries.shift();

  if (state.tab === "Home") {
    renderAxisGraph();
  }
}

function setMetricTab(tabName) {
  state.metricTab = tabName;
  renderTab();
}

function getMonitorTitle() {
  if (state.metricTab === "GPU") {
    return state.inventory ? `${state.inventory.gpuName} (${state.gpuPercent.toFixed(1)}%)` : `GPU (${state.gpuPercent.toFixed(1)}%)`;
  }
  if (state.metricTab === "RAM") {
    return `Memory — ${state.ramText || `${state.ramPercent.toFixed(1)}%`}`;
  }
  return state.inventory ? `${state.inventory.processor} (${state.cpuPercent.toFixed(1)}%)` : `CPU (${state.cpuPercent.toFixed(1)}%)`;
}

function isVendorAllowed(subGroup) {
  const vendor = (state.inventory?.gpuVendor || "").toUpperCase();
  if (vendor === "NVIDIA") {
    if (subGroup === "AMD" || subGroup === "Intel") return false;
  } else if (vendor === "AMD") {
    if (subGroup === "NVIDIA" || subGroup === "Intel") return false;
  } else if (vendor === "INTEL") {
    if (subGroup === "NVIDIA" || subGroup === "AMD") return false;
  }
  return true;
}

function getFilteredTweaksByCategory(category) {
  return state.tweaks.filter(t =>
    t.category.toLowerCase() === category.toLowerCase() &&
    isVendorAllowed(t.subGroup)
  );
}

function getDisabledSummary(t) {
  if (/disable/i.test(t.name) || /disable/i.test(t.shortDescription)) {
    return t.tradeOff || t.shortDescription;
  }
  if (/disables/i.test(t.tradeOff || "")) {
    return t.tradeOff;
  }
  return "";
}

function bottomTagHtml(isRecommended) {
  if (!isRecommended) return "";
  return `<div class="rec-footer"><span class="recommended-tag"><span class="recommended-dot"></span>Recommended</span></div>`;
}

function tweakCardHtml(t) {
  const disabledNote = getDisabledSummary(t);
  const searchBlob = `${t.name} ${t.subGroup} ${t.shortDescription}`.replace(/"/g, "&quot;");
  return `
    <div class="card tweak-card" data-searchable="true" data-search-text="${searchBlob}">
      <div class="tweak-top">
        <div>
          <div class="card-title">${t.name} <span class="card-subtag">${t.subGroup}</span></div>
          <div class="card-desc">${t.shortDescription}</div>
          ${disabledNote ? `<div class="card-detail">Disables: ${disabledNote}</div>` : ""}
        </div>
        <label class="switch">
          <input type="checkbox" ${t.isEnabled ? "checked" : ""} onchange="onToggleTweak('${t.id}', this.checked)" />
          <span class="slider"></span>
          <span class="switch-label">${t.isEnabled ? "Enabled" : "Off"}</span>
        </label>
      </div>
      ${bottomTagHtml(t.isRecommended)}
    </div>
  `;
}

async function onToggleTweak(id, enable) {
  try {
    const res = await hostCall(enable ? "tweaks:apply" : "tweaks:revert", { id }, 8000);
    if (enable) state.quickstartDone.tweak = true;
    setStatus(res.message);
    await refreshAll();
  } catch (e) {
    setStatus(e.message);
    await refreshAll();
  }
}

function resetQuickstart() {
  state.quickstartDone = {
    clean: false,
    backup: false,
    tweak: false,
    debloat: false,
    optimizeApp: false
  };
  setStatus("Quickstart checklist reset.");
  renderTab();
}

async function runQuickstartStep(stepKey) {
  if (stepKey === "clean") {
    state.quickstartDone.clean = true;
    navigateToTab("Cleanup");
    await scanCleanup();
    return;
  }
  if (stepKey === "backup") {
    state.quickstartDone.backup = true;
    await createRestorePoint();
    renderTab();
    return;
  }
  if (stepKey === "tweak") {
    state.quickstartDone.tweak = true;
    navigateToTab("General");
    return;
  }
  if (stepKey === "debloat") {
    state.quickstartDone.debloat = true;
    navigateToTab("Debloater");
    return;
  }
  if (stepKey === "optimizeApp") {
    state.quickstartDone.optimizeApp = true;
    navigateToTab("Hardware");
  }
}

function onSearchInput(el) {
  state.search = el.value;
  const q = state.search.toLowerCase();
  document.querySelectorAll("[data-searchable='true']").forEach(card => {
    const hay = (card.getAttribute("data-search-text") || "").toLowerCase();
    card.style.display = (!q || hay.includes(q)) ? "" : "none";
  });
}

function renderToolbar(subGroups) {
  const escapedSearch = (state.search || "").replace(/"/g, "&quot;");
  return `
    <div class="toolbar">
      <input id="tweak-search-input" class="search-box" type="text" placeholder="Search..." value="${escapedSearch}" oninput="onSearchInput(this)" />
      <div class="pill-group">
        ${["All", ...subGroups].map(sg => `
          <button class="filter-pill ${state.subFilter === sg ? "active" : ""}" onclick="state.subFilter = '${sg}'; renderTab();">${sg}</button>
        `).join("")}
      </div>
    </div>
  `;
}

function triggerPanelTransition(container) {
  container.classList.remove("panel-enter");
  void container.offsetWidth;
  container.classList.add("panel-enter");
}

let lastRenderedTab = null;

function renderTab() {
  const container = document.getElementById("view-container");
  const title = document.getElementById("page-title");
  const sub = document.getElementById("page-subtitle");
  if (lastRenderedTab !== state.tab) {
    triggerPanelTransition(container);
    lastRenderedTab = state.tab;
  }

  if (state.tab === "Home") {
    title.textContent = "hyxutil";
    sub.textContent = "";
    const rec = state.tweaks.filter(t => t.isRecommended && isVendorAllowed(t.subGroup)).slice(0, 6);
    const steps = [
      { key: "clean", title: "Optimize cleaning", desc: "Scan temp files and leftover folders", action: "Clean", done: state.quickstartDone.clean },
      { key: "backup", title: "Create a backup", desc: "Create a restore point before changes", action: "Backup", done: state.quickstartDone.backup },
      { key: "tweak", title: "Apply a tweak", desc: "Enable responsiveness tweaks", action: "Tweaks", done: state.quickstartDone.tweak },
      { key: "debloat", title: "Debloat your system", desc: "Adjust startup and background services", action: "Debloat", done: state.quickstartDone.debloat },
      { key: "optimizeApp", title: "Optimize an app", desc: "Tune GPU and hardware settings", action: "GPU", done: state.quickstartDone.optimizeApp }
    ];

    container.innerHTML = `
      <div class="home-stage">
        <div class="monitor-panel">
          <div class="monitor-top">
            <div>
              <div class="device-heading">${getMonitorTitle()}</div>
              <div class="device-sub">${state.inventory ? `${state.inventory.windowsEdition} ${state.inventory.windowsVersion}` : ""}</div>
            </div>
            <div class="metric-tabs">
              ${["CPU", "GPU", "RAM"].map(m => `
                <button class="metric-tab-btn ${state.metricTab === m ? "active" : ""}" onclick="setMetricTab('${m}')">${m}</button>
              `).join("")}
            </div>
          </div>
          <div class="graph-box">
            <canvas id="merged-graph-canvas" class="graph-canvas"></canvas>
          </div>
        </div>

        <div class="quickstart-panel">
          <div class="quickstart-header" style="justify-content:space-between">
            <span>Quickstart</span>
            <button class="btn btn-secondary" style="padding:4px 10px;font-size:11px" onclick="resetQuickstart()">Revert</button>
          </div>
          <div class="quickstart-list">
            ${steps.map(s => `
              <div class="qs-item ${s.done ? "done" : ""}" onclick="runQuickstartStep('${s.key}')">
                <div class="qs-left">
                  <span class="qs-circle">${s.done ? "✓" : ""}</span>
                  <div>
                    <div class="qs-title">${s.title}</div>
                    <div class="qs-desc">${s.desc}</div>
                  </div>
                </div>
                <span class="qs-action-pill">${s.done ? "Done" : s.action}</span>
              </div>
            `).join("")}
          </div>
        </div>
      </div>

      <div class="section-heading">RECOMMENDED</div>
      <div class="grid-2">
        ${rec.map(t => `
          <div class="card tweak-card">
            <div class="tweak-top">
              <div>
                <div class="card-title">${t.name}</div>
                <div class="card-desc">${t.shortDescription}</div>
              </div>
              <label class="switch">
                <input type="checkbox" ${t.isEnabled ? "checked" : ""} onchange="onToggleTweak('${t.id}', this.checked)" />
                <span class="slider"></span>
                <span class="switch-label">${t.isEnabled ? "Enabled" : "Off"}</span>
              </label>
            </div>
            ${bottomTagHtml(true)}
          </div>
        `).join("")}
      </div>
    `;
    renderAxisGraph();
    return;
  }

  if (state.tab === "Backup") {
    title.textContent = "Backups & Fixes";
    sub.textContent = "";
    const coreFixes = [
      { tag: "fix-defender", title: "Restore Windows Defender", desc: "Re-enables Windows Defender and WinDefend.", rec: true },
      { tag: "fix-firewall", title: "Restore Firewall & Filtering", desc: "Restores BFE and Defender Firewall.", rec: true },
      { tag: "fix-wifi", title: "Restore Wi-Fi", desc: "Restores WLAN AutoConfig.", rec: false },
      { tag: "fix-bluetooth", title: "Restore Bluetooth Support", desc: "Restores Bluetooth Support Service.", rec: false },
      { tag: "fix-windows-update", title: "Restore Windows Update", desc: "Restores wuauserv and BITS.", rec: false },
      ...state.tweaks.filter(t => isVendorAllowed(t.subGroup) && (t.isEnabled || t.id.startsWith("gen-") || t.id.startsWith("deb-") || t.id.startsWith("net-"))).slice(0, 35).map(t => ({
        tag: t.id, title: t.fixTitle, desc: t.fixDescription, rec: false
      }))
    ];
    const escapedSearch = (state.search || "").replace(/"/g, "&quot;");
    const q = state.search.toLowerCase();
    container.innerHTML = `
      <div class="banner-box">
        <div>
          <div class="card-title">Restore Point &amp; Backups</div>
          <div class="card-desc">Click Fix now to restore defaults.</div>
        </div>
        <button class="btn btn-glow" onclick="createRestorePoint()">Create Restore Point</button>
      </div>
      <div class="toolbar">
        <input id="backup-search-input" class="search-box" type="text" placeholder="Search..." value="${escapedSearch}" oninput="onSearchInput(this)" />
      </div>
      <div class="grid-3">
        ${coreFixes.map(f => {
          const blob = `${f.title} ${f.desc}`.replace(/"/g, "&quot;");
          const hidden = (q && !blob.toLowerCase().includes(q)) ? 'style="display:none"' : "";
          return `
            <div class="card tweak-card" data-searchable="true" data-search-text="${blob}" ${hidden}>
              <div>
                <div class="card-title">${f.title}</div>
                <div class="card-desc">${f.desc}</div>
              </div>
              <div>
                ${bottomTagHtml(f.rec)}
                <button class="btn btn-fix" onclick="runFix('${f.tag}')">Fix now</button>
              </div>
            </div>
          `;
        }).join("")}
      </div>
    `;
    return;
  }

  if (state.tab === "Cleanup") {
    title.textContent = "Cleanup & Storage";
    sub.textContent = "";
    container.innerHTML = `
      <div class="banner-box">
        <div>
          <div class="card-title">Cleanup &amp; Storage</div>
          <div class="card-desc">Temp files and leftover folders.</div>
        </div>
        <div class="btn-row" style="margin:0">
          <button class="btn btn-secondary" onclick="scanCleanup()">Scan Now</button>
          <button class="btn btn-glow" onclick="cleanSelected()">Clean Selected</button>
        </div>
      </div>
      ${state.cleanup.length === 0
        ? `<div class="card"><div class="card-desc">Click Scan Now.</div></div>`
        : state.cleanup.map((c, idx) => `
          <div class="card list-item">
            <div style="display:flex;align-items:center;gap:12px">
              <input type="checkbox" ${c.isSelected ? "checked" : ""} onchange="state.cleanup[${idx}].isSelected = this.checked" />
              <div>
                <div class="card-title">${c.name} <span class="card-subtag">${c.category}</span></div>
                <div class="card-detail">${c.path}</div>
              </div>
            </div>
            <div class="device-heading" style="color:#4ade80">${c.formattedSize}</div>
          </div>
        `).join("")}
    `;
    return;
  }

  if (state.tab === "Tools") {
    title.textContent = "Tools";
    sub.textContent = "";
    const tools = [
      { action: "autoruns", title: "Autoruns", desc: "Startup and autorun entries.", rec: true },
      { action: "device-cleanup", title: "Device Cleanup", desc: "Remove non-present devices.", rec: true },
      { action: "latencymon", title: "LatencyMon", desc: "DPC and ISR latency monitor.", rec: true },
      { action: "msi-mode", title: "MSI Mode Utility", desc: "PCI MSI interrupts.", rec: true },
      { action: "nvcleanstall", title: "NVCleanstall", desc: "NVIDIA driver installer.", rec: true },
      { action: "unpark-cpu", title: "Unpark CPU", desc: "CPU core parking tool.", rec: false },
      { action: "wub", title: "Windows Update Blocker", desc: "Windows Update toggle.", rec: false },
      { action: "sfc", title: "SFC Scan", desc: "sfc /scannow", rec: true },
      { action: "dism", title: "DISM Repair", desc: "DISM /Online /Cleanup-Image /RestoreHealth", rec: true }
    ];
    container.innerHTML = `<div class="grid-2">${tools.map(t => `
      <div class="card tweak-card">
        <div>
          <div class="card-title">${t.title}</div>
          <div class="card-desc">${t.desc}</div>
        </div>
        <div>
          ${bottomTagHtml(t.rec)}
          <div class="btn-row"><button class="btn btn-secondary" onclick="runTool('${t.action}')">Launch</button></div>
        </div>
      </div>
    `).join("")}</div>`;
    return;
  }

  if (state.tab === "Debloater") {
    title.textContent = "Debloater & Startup";
    sub.textContent = "";
    const debTweaks = getFilteredTweaksByCategory("Debloater");
    container.innerHTML = `
      <div class="section-heading">TWEAKS</div>
      ${debTweaks.map(tweakCardHtml).join("")}

      <div class="section-heading">SERVICES</div>
      ${state.services.map(s => `
        <div class="card list-item">
          <div>
            <div class="card-title">${s.serviceName} <span class="card-subtag">${s.currentStartMode}</span></div>
            <div class="card-desc">${s.notes}</div>
          </div>
          <div class="btn-row" style="margin:0">
            <button class="btn btn-secondary" onclick="setServiceMode('${s.serviceName}', 'Manual')">Manual</button>
            <button class="btn btn-secondary" onclick="setServiceMode('${s.serviceName}', 'Disabled')">Disable</button>
          </div>
        </div>
      `).join("")}

      <div class="banner-box" style="margin-top:16px">
        <div class="card-title">Startup (${state.startup.length})</div>
        <button class="btn btn-secondary" onclick="loadStartup()">Refresh</button>
      </div>
      ${state.startup.map(st => `
        <div class="card list-item">
          <div>
            <div class="card-title">${st.name} <span class="card-subtag">${st.location}</span></div>
            <div class="card-detail">${st.command}</div>
          </div>
          <button class="btn btn-secondary" onclick="disableStartup('${st.name.replace(/'/g, "\\'")}', '${st.location}')">Disable</button>
        </div>
      `).join("")}

      <div class="banner-box" style="margin-top:16px">
        <div class="card-title">AppX Packages</div>
        <button class="btn btn-secondary" onclick="loadAppx()">Scan</button>
      </div>
      ${state.appx.map(a => `
        <div class="card list-item">
          <div>
            <div class="card-title">${a.name}</div>
            <div class="card-detail">${a.packageFullName}</div>
          </div>
          <button class="btn btn-secondary" onclick="removeAppx('${a.packageFullName.replace(/'/g, "\\'")}')">Uninstall</button>
        </div>
      `).join("")}
    `;
    return;
  }

  if (state.tab === "Network") {
    title.textContent = "Network";
    sub.textContent = "";
    const activeName = state.adapters.length ? state.adapters[0].name : "Ethernet";
    const netTweaks = getFilteredTweaksByCategory("Network").filter(t =>
      t.name.toLowerCase().includes(state.search.toLowerCase()) || t.shortDescription.toLowerCase().includes(state.search.toLowerCase()));
    container.innerHTML = `
      <div class="banner-box">
        <div>
          <div class="card-title">${state.adapters.length ? `${state.adapters[0].name}` : "Network"}</div>
          <div class="card-desc">DNS and network stack.</div>
        </div>
        <div class="btn-row" style="margin:0">
          <button class="btn btn-secondary" onclick="setDns('${activeName.replace(/'/g, "\\'")}', 'Cloudflare')">Cloudflare</button>
          <button class="btn btn-secondary" onclick="setDns('${activeName.replace(/'/g, "\\'")}', 'Google')">Google</button>
          <button class="btn btn-secondary" onclick="setDns('${activeName.replace(/'/g, "\\'")}', 'DHCP')">DHCP</button>
          <button class="btn btn-glow" onclick="flushNet()">Flush &amp; Reset</button>
        </div>
      </div>
      ${renderToolbar(["Protocol & Routing", "Latency & Throughput", "Adapter Power", "DNS & Resolver"])}
      ${netTweaks.filter(t => state.subFilter === "All" || t.subGroup === state.subFilter).map(tweakCardHtml).join("")}
    `;
    return;
  }

  if (state.tab === "Bios") {
    title.textContent = "BIOS";
    sub.textContent = "";
    const biosItems = [
      {
        name: "Resizable BAR / Smart Access Memory",
        action: "Enable",
        desc: "Resizable BAR lets your CPU read all of your graphics card's memory (VRAM) at once instead of in tiny 256 MB chunks. Turning it on (along with Above 4G Decoding and turning CSM off) can give smoother frame rates in newer games, though it may cause issues on very old GPUs or non-UEFI installs.",
        rec: true
      },
      {
        name: "XMP / DOCP / EXPO",
        action: "Enable",
        desc: "By default, motherboard BIOS settings run memory sticks at slow base speeds. Enabling XMP (Intel), DOCP (older ASUS/AMD), or EXPO (AMD DDR5) applies the faster speed and timing profile printed on your RAM kit so your CPU and memory are not held back.",
        rec: true
      },
      {
        name: "TPM 2.0 & Secure Boot",
        action: "Keep Enabled",
        desc: "TPM 2.0 (often called fTPM on AMD or PTT on Intel) is a security chip/feature in your processor or motherboard that stores encryption keys safely. Windows 11 and many multiplayer anti-cheat games require both TPM 2.0 and Secure Boot to stay turned on so they can verify the system has not been tampered with at startup.",
        rec: true
      },
      {
        name: "CSM (Compatibility Support Module)",
        action: "Disable",
        desc: "CSM is legacy compatibility mode for older non-UEFI drives and graphics cards. Disabling CSM lets your PC boot in pure UEFI mode, speeds up startup, and is required before Resizable BAR can work properly.",
        rec: true
      }
    ];
    container.innerHTML = `
      <div class="banner-box">
        <div>
          <div class="card-title">${state.inventory ? `${state.inventory.motherboard} (${state.inventory.biosVersion})` : "BIOS"}</div>
        </div>
      </div>
      ${biosItems.map(b => `
        <div class="card tweak-card">
          <div>
            <div class="card-title">${b.name} <span class="card-subtag">${b.action}</span></div>
            <div class="card-desc">${b.desc}</div>
          </div>
          ${bottomTagHtml(b.rec)}
        </div>
      `).join("")}
    `;
    return;
  }

  const catTweaks = getFilteredTweaksByCategory(state.tab);
  const subGroups = [...new Set(catTweaks.map(t => t.subGroup))];
  const q = state.search.toLowerCase();
  const visible = catTweaks.filter(t =>
    (state.subFilter === "All" || t.subGroup === state.subFilter) &&
    (t.name.toLowerCase().includes(q) || t.shortDescription.toLowerCase().includes(q))
  );

  const catTitles = {
    General: "General",
    Hardware: "Hardware & GPU",
    Advanced: "Advanced"
  };
  title.textContent = catTitles[state.tab] || state.tab;
  sub.textContent = "";

  container.innerHTML = `
    ${renderToolbar(subGroups)}
    ${visible.map(tweakCardHtml).join("")}
  `;
}

async function createRestorePoint() {
  setStatus("Creating Restore Point...");
  try {
    const r = await hostCall("system:restorePoint", { description: `hyxutil Restore Point` }, 15000);
    setStatus(r.message);
  } catch (e) { setStatus(e.message); }
}

async function runFix(tag) {
  try {
    const r = await hostCall("fixes:run", { tag }, 8000);
    setStatus(r.message);
    await refreshAll();
  } catch (e) { setStatus(e.message); }
}

async function scanCleanup() {
  try {
    state.cleanup = await hostCall("cleanup:scan", {}, 10000);
    renderTab();
  } catch (e) { setStatus(e.message); }
}

async function cleanSelected() {
  const ids = state.cleanup.filter(c => c.isSelected).map(c => c.id);
  if (!ids.length) return;
  try {
    const r = await hostCall("cleanup:clean", { ids }, 12000);
    setStatus(`Freed ${(r.freedBytes / 1048576).toFixed(1)} MB.`);
    await scanCleanup();
  } catch (e) { setStatus(e.message); }
}

async function runTool(action) {
  try {
    const r = await hostCall("tools:launch", { action }, 5000);
    setStatus(r.message);
  } catch (e) { setStatus(e.message); }
}

async function setServiceMode(serviceName, mode) {
  try {
    const r = await hostCall("debloat:serviceMode", { serviceName, mode }, 5000);
    setStatus(r.message);
    state.services = await hostCall("debloat:services", {}, 5000);
    renderTab();
  } catch (e) { setStatus(e.message); }
}

async function loadStartup() {
  try {
    state.startup = await hostCall("debloat:startup", {}, 5000);
    renderTab();
  } catch (e) { setStatus(e.message); }
}

async function disableStartup(name, location) {
  try {
    const r = await hostCall("debloat:removeStartup", { name, location }, 5000);
    setStatus(r.message);
    await loadStartup();
  } catch (e) { setStatus(e.message); }
}

async function loadAppx() {
  try {
    state.appx = await hostCall("debloat:appx", {}, 12000);
    renderTab();
  } catch (e) { setStatus(e.message); }
}

async function removeAppx(packageFullName) {
  try {
    const r = await hostCall("debloat:removeAppx", { packageFullName }, 15000);
    setStatus(r.message);
    await loadAppx();
  } catch (e) { setStatus(e.message); }
}

async function setDns(interfaceName, preset) {
  try {
    const r = await hostCall("network:dns", { interfaceName, preset }, 6000);
    setStatus(r.message);
  } catch (e) { setStatus(e.message); }
}

async function flushNet() {
  try {
    const r = await hostCall("network:flush", {}, 8000);
    setStatus(r.message);
  } catch (e) { setStatus(e.message); }
}

async function navigateToTab(tabName) {
  document.querySelectorAll(".nav-btn").forEach(b => {
    b.classList.toggle("active", b.dataset.tab === tabName);
  });
  state.tab = tabName;
  state.subFilter = "All";
  state.search = "";
  if (state.tab === "Debloater") {
    if (state.services.length === 0) {
      try { state.services = await hostCall("debloat:services", {}, 5000); } catch {}
    }
    if (state.startup.length === 0) {
      try { state.startup = await hostCall("debloat:startup", {}, 5000); } catch {}
    }
  }
  renderTab();
}

document.querySelectorAll(".nav-btn").forEach(btn => {
  btn.addEventListener("click", async () => {
    await navigateToTab(btn.dataset.tab);
  });
});

document.getElementById("btn-restore-point").addEventListener("click", createRestorePoint);

async function refreshAll(attempt = 1) {
  try {
    const tweaks = await hostCall("tweaks:getAll", {}, 8000);
    state.tweaks = Array.isArray(tweaks) ? tweaks : [];
    renderTab();
  } catch (e) {
    if (attempt < 5) {
      setTimeout(() => refreshAll(attempt + 1), 600);
      return;
    }
    setStatus(e.message);
    renderTab();
  }

  try {
    const info = await hostCall("system:info", {}, 5000);
    state.isAdmin = Boolean(info?.isAdministrator);
    state.inventory = info?.inventory || null;
    if (state.subFilter !== "All" && !isVendorAllowed(state.subFilter)) {
      state.subFilter = "All";
    }
    renderTab();
  } catch {}

  try {
    const adapters = await hostCall("network:adapters", {}, 4000);
    state.adapters = Array.isArray(adapters) ? adapters : [];
  } catch {}
}

window.addEventListener("DOMContentLoaded", () => {
  renderTab();
  refreshAll();
});

window.addEventListener("resize", () => { if (state.tab === "Home") renderAxisGraph(); });
