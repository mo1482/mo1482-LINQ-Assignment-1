$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$workingDirectory = Join-Path $root 'LmsLinq-Working'
$solutionProgram = Join-Path $root 'LmsLinq\Program.cs'
$targetProgram = Join-Path $workingDirectory 'LmsLinq\Program.cs'

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    throw 'Git was not found. Install Git for Windows, then rerun this script.'
}
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '.NET SDK was not found. Install the .NET 10 SDK, then rerun this script.'
}
if (-not (Test-Path $solutionProgram)) {
    throw "Solution Program.cs was not found: $solutionProgram"
}

if (-not (Test-Path $workingDirectory)) {
    git clone --depth 1 https://github.com/SimulationEG/LINQ.git $workingDirectory
    if ($LASTEXITCODE -ne 0) { throw 'Could not clone the official SimulationEG/LINQ repository.' }
}

if (-not (Test-Path (Split-Path -Parent $targetProgram))) {
    throw "The cloned project folder was not found: $(Split-Path -Parent $targetProgram)"
}

Copy-Item -LiteralPath $solutionProgram -Destination $targetProgram -Force
Write-Host 'Completed Program.cs copied into the official LMS project.' -ForegroundColor Green
Write-Host 'Running the project...' -ForegroundColor Cyan

dotnet run --project (Join-Path $workingDirectory 'LmsLinq')
if ($LASTEXITCODE -ne 0) {
    throw 'The project did not run successfully. Review the compiler/runtime messages above.'
}
