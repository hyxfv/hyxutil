param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$appProj = Join-Path $repoRoot "src\hyxutil.App\hyxutil.App.csproj"
$publishDir = Join-Path $repoRoot "installer\publish"
$outDir = Join-Path $repoRoot "installer\dist"

New-Item -ItemType Directory -Force -Path $publishDir, $outDir | Out-Null
dotnet publish $appProj -c $Configuration -r $Runtime --self-contained false -o $publishDir
