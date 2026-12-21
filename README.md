# GitHub Actions CI/CD Learning Repository

This repository is a practical introduction to GitHub Actions, continuous integration (CI), and continuous delivery/deployment (CD) concepts. Each numbered workflow demonstrates one idea in a small, independent example. The repository does not require Azure, AWS, a paid service, or a real deployment target.

## Prerequisites

- A GitHub account and a repository where you can run Actions.
- Git.
- .NET SDK 10.0 or later.
- Visual Studio 2026 (with the .NET workload) or Visual Studio Code with the C# Dev Kit extension.

GitHub-hosted runners install .NET 10 through `actions/setup-dotnet`, so a local SDK is only needed for local development.

## Clone and open the repository

```bash
git clone https://github.com/prabeshupreti/cicd.git
cd cicd
```

Open the folder in VS Code:

```bash
code .
```

In Visual Studio, choose **Open a project or solution** and select `examples/Calculator/Calculator.sln`, or open the repository folder.

## Run the examples locally

Run the HelloWorld console application:

```bash
dotnet run --project examples/HelloWorld/HelloWorld.csproj
```

Build and run the Calculator console application:

```bash
dotnet run --project examples/Calculator/Calculator/Calculator.csproj
```

Restore, build, and test the Calculator solution:

```bash
dotnet restore examples/Calculator/Calculator.sln
dotnet build examples/Calculator/Calculator.sln --configuration Release
dotnet test examples/Calculator/Calculator.Tests/Calculator.Tests.csproj --configuration Release
```

The Calculator project intentionally keeps the implementation small. `Calculator.cs` is represented by the `Calculator` class in `Program.cs`; it contains `Add`, `Subtract`, and `Product`. The xUnit tests cover positive, negative, and zero values.

## Repository map

```text
.github/workflows/       One small workflow per GitHub Actions concept
examples/HelloWorld/     .NET 10 console application
examples/Calculator/     .NET 10 console application and xUnit tests
artifacts/               Sample files for artifact lessons
configuration/           Development, Testing, and Production examples
LEARNING-GUIDE.md        Progressive lesson plan for instructors and students
presentations/concepts/  One interactive HTML lesson per numbered concept
```

The original `linux-basic.yml`, `windows-basic.yml`, and `step-by-step-job-basic.yml` examples are retained. The numbered workflows are the recommended teaching path because their names show the progression clearly.

## Presentation materials

The repository includes one detailed interactive HTML lesson per numbered concept in [`presentations/concepts/`](presentations/concepts/). PPTX files, overview exports, and design build assets are intentionally excluded. Each lesson is self-contained and includes animated scenes, YAML explanation, clickable concept nodes, modal details, run simulation, practice prompts, keyboard navigation, touch swiping, parallax geometry, fullscreen mode, and responsive layouts.

## Using GitHub Actions

1. Push this repository to GitHub.
2. Open the repository and select the **Actions** tab.
3. Select a workflow from the left side.
4. For workflows triggered by `push` or `pull_request`, create the relevant event by pushing a commit or opening a pull request.
5. For `workflow_dispatch` workflows, select **Run workflow**, choose a branch, enter any requested input, and select **Run workflow**.
6. Select a run to inspect its jobs. Select a job to see each step's log and output.
7. At the bottom of a completed run, download artifacts from the **Artifacts** section.

Most examples run on every push so students can see the result immediately. Workflows 22, 23, and 27 also run for pull requests. Workflow 29 demonstrates a main-branch and path-specific trigger.

## Variables, secrets, and configuration files

Workflow 24 reads an optional repository variable named `APPLICATION_NAME` and checks whether an optional secret named `DEMO_TOKEN` exists. The workflow never prints a secret value. It remains runnable when neither is configured.

To configure them, open **Settings > Secrets and variables > Actions** in the GitHub repository:

- Add `APPLICATION_NAME` under **Variables**.
- Add `DEMO_TOKEN` under **Secrets**. Use a real secret only for a real application; the example needs no secret.

Variables are suitable for non-sensitive values such as an application name. Secrets are encrypted values that should not be printed in logs. Configuration files are versioned, reviewable application settings; the files in `configuration/` show separate Development, Testing, and Production values. Do not commit passwords, tokens, or private keys.

## Workflow index

| Workflow | Main concept |
| --- | --- |
| 01 | Hello World, runner, repository, and branch information |
| 02 | One job with checkout and shell commands |
| 03 | Steps execute in order within a job |
| 04 | Independent jobs |
| 05 | Three parallel jobs |
| 06 | Sequential jobs with `needs` |
| 07 | Multiple dependency levels |
| 08 | Build, test, analysis, package, and deploy hierarchy |
| 09 | Custom and predefined variables |
| 10 | Workflow-, job-, and step-level environment variables |
| 11 | Outputs passed from one job to another |
| 12 | Upload a text artifact |
| 13 | Download an artifact in a dependent job |
| 14 | Share a build output between jobs |
| 15 | Upload and download multiple named artifacts |
| 16 | A simple matrix strategy |
| 17 | .NET 10 build on Ubuntu |
| 18 | .NET 10 build on Windows |
| 19 | Cross-platform .NET build and test |
| 20 | Build and run HelloWorld |
| 21 | Calculator unit tests |
| 22 | .NET build and test for pushes and pull requests |
| 23 | .NET tests on a matrix of operating systems |
| 24 | Repository variables, secrets, and configuration files |
| 25 | Manual execution with `workflow_dispatch` |
| 26 | `if`, `success()`, `failure()`, `always()`, timeout, and continue-on-error |
| 27 | NuGet caching |
| 28 | A reusable workflow with `workflow_call` |
| 29 | A simple downloadable release artifact |

The official actions used here are `actions/checkout`, `actions/setup-dotnet`, `actions/upload-artifact`, and `actions/download-artifact`. Jobs run on separate runners, so files created in one job must be uploaded and downloaded when another job needs them.

## CI and CD in this repository

CI is demonstrated by restoring, building, and testing the Calculator project on every push and pull request. CD is introduced as a safe packaging concept: workflow 08 simulates deployment, and workflow 29 publishes the HelloWorld output as a downloadable artifact. Neither workflow deploys to an external cloud service.
