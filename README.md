# Simulation Academy — LINQ Assignment Solution

This folder contains the completed `LmsLinq/Program.cs` for the 20-query assignment.
It is written against the official `SimulationEG/LINQ` project and its seeded LMS model.

## Important project requirement

The assignment PDF says the data and models come from the class repository:
<https://github.com/SimulationEG/LINQ>

Do not replace those models or build your own sample data. The program starts with:

```csharp
var db = LmsDb.CreateSeeded(seed: 42);
```

## Quick setup on Windows

1. Extract this solution ZIP.
2. Open PowerShell in the extracted folder.
3. Run:

```powershell
.\Setup-LmsLinq.ps1
```

The script clones the official class repository into `LmsLinq-Working`, replaces its `LmsLinq/Program.cs` with the completed solution, and runs the application. It requires Git and the .NET 10 SDK.

## Manual setup / submission

1. Clone `https://github.com/SimulationEG/LINQ.git`.
2. Copy the official project files into the repository created for you by Simulation Academy, as required by the assignment.
3. Replace `LmsLinq/Program.cs` with the `Program.cs` included here.
4. Run:

```bash
dotnet run --project LmsLinq
```

5. Confirm all 20 sections print.
6. To copy the cloned official project into your already-cloned personal assignment repository (without touching its `.git` folder), run:

```powershell
.\Copy-To-SubmissionRepo.ps1 -AssignmentRepoPath 'C:\path\to\your\assignment-repo'
```

7. Review the copied files, then commit and push the full project.

## Coverage

- Q01 and Q02 are each implemented in both method syntax and query syntax.
- Q03–Q20 use method syntax.
- Queries use the original entity relationships and the deterministic seed (`42`).
- Lambda parameter names are descriptive; nullable fields are guarded where the queries depend on them.
- Q13 splits email recipients into batches of at most 100.
- `Copy-To-SubmissionRepo.ps1` copies the official project files listed in the assignment into your personal repository and leaves its `.git` folder untouched.

## Verification note

This delivery environment does not have the .NET SDK installed, so `dotnet build` / `dotnet run` could not be executed here. The setup script runs the project locally after cloning the official source repository.
