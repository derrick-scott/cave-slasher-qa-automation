# Runs the Edit Mode and Play Mode test suites in batch mode and prints a summary.
# Close the Unity editor first: it locks the project.
# Usage (from the repository root):
#   powershell -ExecutionPolicy Bypass -File tools\run-tests.ps1
# Optional: -UnityPath "C:\path\to\Unity.exe"

param(
    [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\2020.3.0f1\Editor\Unity.exe",
    [string]$ProjectPath = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
)

if (-not (Test-Path $UnityPath)) {
    Write-Error "Unity not found at $UnityPath. Pass -UnityPath with the correct location."
    exit 1
}

$resultsDir = Join-Path $ProjectPath "TestResults"
New-Item -ItemType Directory -Force -Path $resultsDir | Out-Null

$anyFailure = $false

foreach ($platform in @("EditMode", "PlayMode")) {
    $resultsFile = Join-Path $resultsDir "results-$platform.xml"
    $logFile = Join-Path $resultsDir "editor-$platform.log"
    Write-Host "Running $platform tests..."

    $arguments = @(
        "-batchmode",
        "-projectPath", "`"$ProjectPath`"",
        "-runTests",
        "-testPlatform", $platform,
        "-testResults", "`"$resultsFile`"",
        "-logFile", "`"$logFile`""
    )

    $process = Start-Process -FilePath $UnityPath -ArgumentList $arguments -Wait -PassThru

    if (-not (Test-Path $resultsFile)) {
        Write-Host "$platform : no results file produced (exit code $($process.ExitCode)). See $logFile"
        $anyFailure = $true
        continue
    }

    [xml]$xml = Get-Content $resultsFile
    $run = $xml.'test-run'
    Write-Host ("{0}: total={1} passed={2} failed={3} skipped={4} inconclusive={5}" -f $platform, $run.total, $run.passed, $run.failed, $run.skipped, $run.inconclusive)

    if ([int]$run.failed -gt 0) {
        $anyFailure = $true
    }
}

if ($anyFailure) {
    exit 1
}
exit 0
