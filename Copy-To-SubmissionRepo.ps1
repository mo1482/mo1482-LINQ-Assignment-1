param(
    [Parameter(Mandatory = $true)]
    [string]$AssignmentRepoPath
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$source = Join-Path $root 'LmsLinq-Working'

if (-not (Test-Path $source)) {
    throw 'LmsLinq-Working was not found. Run Setup-LmsLinq.ps1 first so the official project is cloned and the completed Program.cs is installed.'
}
if (-not (Test-Path $AssignmentRepoPath -PathType Container)) {
    throw "Assignment repository folder does not exist: $AssignmentRepoPath"
}

$itemsToCopy = @('LmsLinq', 'LmsLinq.sln', 'LmsLinq.slnx', 'global.json', 'README.md')
foreach ($item in $itemsToCopy) {
    $sourceItem = Join-Path $source $item
    if (-not (Test-Path $sourceItem)) {
        throw "Required official project item is missing: $sourceItem"
    }
    Copy-Item -LiteralPath $sourceItem -Destination $AssignmentRepoPath -Recurse -Force
}

Write-Host 'Official project files and completed LINQ queries copied into your assignment repository.' -ForegroundColor Green
Write-Host 'The destination .git folder was not touched.' -ForegroundColor Green
Write-Host 'Review the copied files, then run dotnet run --project LmsLinq and commit/push your submission.' -ForegroundColor Cyan
