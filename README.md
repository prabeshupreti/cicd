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
.github/actions/         Local composite Actions
examples/HelloWorld/     .NET 10 console application
examples/Calculator/     .NET 10 console application and xUnit tests
examples/StaticSite/      HTML and 404 pages for cloud hosting lessons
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

Workflows 01–24, 26, and 27 run on every push so students can see the result immediately; 22, 23, 27, and 35 also run for pull requests, and 24 and 26 can also be started manually. Workflows 25, 28, 30, 32–34, 36–37, 40–44, and 48–53 are manual (`workflow_dispatch`) by design because they demonstrate SMS, deployment, services, identity, reporting, or background-execution behavior; 43 also runs on a schedule. Workflows 29, 31, 35, 38–39, and 45–47 run on push only when their own files change (path filters), and can also be started manually. The **Runs on** column in the concept list shows each workflow's triggers.

## Variables, secrets, and configuration files

Workflow 24 reads an optional repository variable named `APPLICATION_NAME` and checks whether an optional secret named `DEMO_TOKEN` exists. The workflow never prints a secret value. It remains runnable when neither is configured.

To configure them, open **Settings > Secrets and variables > Actions** in the GitHub repository:

- Add `APPLICATION_NAME` under **Variables**.
- Add `DEMO_TOKEN` under **Secrets**. Use a real secret only for a real application; the example needs no secret.

Variables are suitable for non-sensitive values such as an application name. Secrets are encrypted values that should not be printed in logs. Configuration files are versioned, reviewable application settings; the files in `configuration/` show separate Development, Testing, and Production values. Do not commit passwords, tokens, or private keys.

## Concept list

Every concept has a runnable workflow in `.github/workflows/` and a matching interactive lesson in `presentations/concepts/`. Work through them in order; each lesson's **Next concept** button opens the following one.

### Fundamentals: workflows, jobs, and steps (01–08)

| # | Concept | Runs on | Workflow | Lesson |
| --- | --- | --- | --- | --- |
| 01 | Hello World, runner, repository, and branch information | push | [01-hello-world.yml](.github/workflows/01-hello-world.yml) | [Open lesson](presentations/concepts/01-hello-world.html) |
| 02 | One job with checkout and shell commands | push | [02-single-job.yml](.github/workflows/02-single-job.yml) | [Open lesson](presentations/concepts/02-single-job.html) |
| 03 | Steps execute in order within a job | push | [03-multiple-steps.yml](.github/workflows/03-multiple-steps.yml) | [Open lesson](presentations/concepts/03-multiple-steps.html) |
| 04 | Independent jobs | push | [04-multiple-jobs.yml](.github/workflows/04-multiple-jobs.yml) | [Open lesson](presentations/concepts/04-multiple-jobs.html) |
| 05 | Three parallel jobs | push | [05-parallel-jobs.yml](.github/workflows/05-parallel-jobs.yml) | [Open lesson](presentations/concepts/05-parallel-jobs.html) |
| 06 | Sequential jobs with `needs` | push | [06-sequential-jobs.yml](.github/workflows/06-sequential-jobs.yml) | [Open lesson](presentations/concepts/06-sequential-jobs.html) |
| 07 | Multiple dependency levels | push | [07-job-dependencies.yml](.github/workflows/07-job-dependencies.yml) | [Open lesson](presentations/concepts/07-job-dependencies.html) |
| 08 | Build, test, analysis, package, and deploy hierarchy | push | [08-hierarchical-jobs.yml](.github/workflows/08-hierarchical-jobs.yml) | [Open lesson](presentations/concepts/08-hierarchical-jobs.html) |

### Variables, environment, and outputs (09–11)

| # | Concept | Runs on | Workflow | Lesson |
| --- | --- | --- | --- | --- |
| 09 | Custom and predefined variables | push | [09-variables.yml](.github/workflows/09-variables.yml) | [Open lesson](presentations/concepts/09-variables.html) |
| 10 | Workflow-, job-, and step-level environment variables | push | [10-environment-variables.yml](.github/workflows/10-environment-variables.yml) | [Open lesson](presentations/concepts/10-environment-variables.html) |
| 11 | Outputs passed from one job to another | push | [11-job-outputs.yml](.github/workflows/11-job-outputs.yml) | [Open lesson](presentations/concepts/11-job-outputs.html) |

### Artifacts (12–15)

| # | Concept | Runs on | Workflow | Lesson |
| --- | --- | --- | --- | --- |
| 12 | Upload a text artifact | push | [12-artifacts-upload.yml](.github/workflows/12-artifacts-upload.yml) | [Open lesson](presentations/concepts/12-artifacts-upload.html) |
| 13 | Download an artifact in a dependent job | push | [13-artifacts-download.yml](.github/workflows/13-artifacts-download.yml) | [Open lesson](presentations/concepts/13-artifacts-download.html) |
| 14 | Share a build output between jobs | push | [14-artifacts-between-jobs.yml](.github/workflows/14-artifacts-between-jobs.yml) | [Open lesson](presentations/concepts/14-artifacts-between-jobs.html) |
| 15 | Upload and download multiple named artifacts | push | [15-multiple-artifacts.yml](.github/workflows/15-multiple-artifacts.yml) | [Open lesson](presentations/concepts/15-multiple-artifacts.html) |

### Matrix builds and operating systems (16–19)

| # | Concept | Runs on | Workflow | Lesson |
| --- | --- | --- | --- | --- |
| 16 | A simple matrix strategy | push | [16-matrix-build.yml](.github/workflows/16-matrix-build.yml) | [Open lesson](presentations/concepts/16-matrix-build.html) |
| 17 | .NET 10 build on Ubuntu | push | [17-ubuntu-build.yml](.github/workflows/17-ubuntu-build.yml) | [Open lesson](presentations/concepts/17-ubuntu-build.html) |
| 18 | .NET 10 build on Windows | push | [18-windows-build.yml](.github/workflows/18-windows-build.yml) | [Open lesson](presentations/concepts/18-windows-build.html) |
| 19 | Cross-platform .NET build and test | push | [19-cross-platform-build.yml](.github/workflows/19-cross-platform-build.yml) | [Open lesson](presentations/concepts/19-cross-platform-build.html) |

### .NET build and test (20–23)

| # | Concept | Runs on | Workflow | Lesson |
| --- | --- | --- | --- | --- |
| 20 | Build and run HelloWorld | push | [20-dotnet-hello-world.yml](.github/workflows/20-dotnet-hello-world.yml) | [Open lesson](presentations/concepts/20-dotnet-hello-world.html) |
| 21 | Calculator unit tests | push | [21-dotnet-calculator-test.yml](.github/workflows/21-dotnet-calculator-test.yml) | [Open lesson](presentations/concepts/21-dotnet-calculator-test.html) |
| 22 | .NET build and test for pushes and pull requests | push, pull request | [22-dotnet-build-and-test.yml](.github/workflows/22-dotnet-build-and-test.yml) | [Open lesson](presentations/concepts/22-dotnet-build-and-test.html) |
| 23 | .NET tests on a matrix of operating systems | push, pull request | [23-dotnet-matrix-test.yml](.github/workflows/23-dotnet-matrix-test.yml) | [Open lesson](presentations/concepts/23-dotnet-matrix-test.html) |

### Configuration, triggers, caching, and reuse (24–29)

| # | Concept | Runs on | Workflow | Lesson |
| --- | --- | --- | --- | --- |
| 24 | Repository variables, secrets, and configuration files | push, manual | [24-configuration-management.yml](.github/workflows/24-configuration-management.yml) | [Open lesson](presentations/concepts/24-configuration-management.html) |
| 25 | Manual execution with `workflow_dispatch` | manual | [25-manual-trigger.yml](.github/workflows/25-manual-trigger.yml) | [Open lesson](presentations/concepts/25-manual-trigger.html) |
| 26 | `if`, `success()`, `failure()`, `always()`, timeout, and continue-on-error | push, manual | [26-conditional-execution.yml](.github/workflows/26-conditional-execution.yml) | [Open lesson](presentations/concepts/26-conditional-execution.html) |
| 27 | NuGet caching | push, pull request | [27-caching.yml](.github/workflows/27-caching.yml) | [Open lesson](presentations/concepts/27-caching.html) |
| 28 | A reusable workflow with `workflow_call` | manual, called by 37 | [28-reusable-workflow.yml](.github/workflows/28-reusable-workflow.yml) | [Open lesson](presentations/concepts/28-reusable-workflow.html) |
| 29 | A simple downloadable release artifact | push (path filter), manual | [29-release-artifact.yml](.github/workflows/29-release-artifact.yml) | [Open lesson](presentations/concepts/29-release-artifact.html) |

### Practical automation and deployment (30–34)

| # | Concept | Runs on | Workflow | Lesson |
| --- | --- | --- | --- | --- |
| 30 | Advanced `if` conditions and job outputs | manual | [30-if-conditions.yml](.github/workflows/30-if-conditions.yml) | [Open lesson](presentations/concepts/30-if-conditions.html) |
| 31 | Use command-line tools on Ubuntu and Windows runners | push (path filter), manual | [31-runner-command-line-tools.yml](.github/workflows/31-runner-command-line-tools.yml) | [Open lesson](presentations/concepts/31-runner-command-line-tools.html) |
| 32 | Send one controlled Sparrow SMS in Nepal | manual | [32-sparrow-sms.yml](.github/workflows/32-sparrow-sms.yml) | [Open lesson](presentations/concepts/32-sparrow-sms.html) |
| 33 | Deploy static HTML to Azure Static Web Apps | manual | [33-host-html-azure.yml](.github/workflows/33-host-html-azure.yml) | [Open lesson](presentations/concepts/33-host-html-azure.html) |
| 34 | Sync static HTML to an AWS S3 bucket with OIDC | manual | [34-host-html-aws.yml](.github/workflows/34-host-html-aws.yml) | [Open lesson](presentations/concepts/34-host-html-aws.html) |

### Intermediate and advanced workflows (35–44)

| # | Concept | Runs on | Workflow | Lesson |
| --- | --- | --- | --- | --- |
| 35 | Concurrency groups and cancellation | push (path filter), pull request, manual | [35-concurrency.yml](.github/workflows/35-concurrency.yml) | [Open lesson](presentations/concepts/35-concurrency.html) |
| 36 | Protected environments and approvals | manual | [36-protected-environment.yml](.github/workflows/36-protected-environment.yml) | [Open lesson](presentations/concepts/36-protected-environment.html) |
| 37 | Calling a reusable workflow | manual | [37-reusable-workflow-caller.yml](.github/workflows/37-reusable-workflow-caller.yml) | [Open lesson](presentations/concepts/37-reusable-workflow-caller.html) |
| 38 | Local composite Actions | push (path filter), manual | [38-composite-action.yml](.github/workflows/38-composite-action.yml) | [Open lesson](presentations/concepts/38-composite-action.html) |
| 39 | Docker Buildx and build cache | push (path filter), manual | [39-docker-build.yml](.github/workflows/39-docker-build.yml) | [Open lesson](presentations/concepts/39-docker-build.html) |
| 40 | Container jobs and service containers | manual | [40-service-containers.yml](.github/workflows/40-service-containers.yml) | [Open lesson](presentations/concepts/40-service-containers.html) |
| 41 | Least-privilege workflow permissions | manual | [41-permissions.yml](.github/workflows/41-permissions.yml) | [Open lesson](presentations/concepts/41-permissions.html) |
| 42 | GitHub OIDC identity context | manual | [42-oidc-identity.yml](.github/workflows/42-oidc-identity.yml) | [Open lesson](presentations/concepts/42-oidc-identity.html) |
| 43 | Scheduled workflows and cron | schedule, manual | [43-scheduled-workflow.yml](.github/workflows/43-scheduled-workflow.yml) | [Open lesson](presentations/concepts/43-scheduled-workflow.html) |
| 44 | Job summaries and annotations | manual | [44-summaries-and-annotations.yml](.github/workflows/44-summaries-and-annotations.yml) | [Open lesson](presentations/concepts/44-summaries-and-annotations.html) |

### Using and writing Actions (45–47)

| # | Concept | Runs on | Workflow | Lesson |
| --- | --- | --- | --- | --- |
| 45 | Using official Actions with inputs and outputs | push (path filter), manual | [45-using-official-actions.yml](.github/workflows/45-using-official-actions.yml) | [Open lesson](presentations/concepts/45-using-official-actions.html) |
| 46 | Writing a reusable composite Action | push (path filter), manual | [46-write-composite-action.yml](.github/workflows/46-write-composite-action.yml) | [Open lesson](presentations/concepts/46-write-composite-action.html) |
| 47 | Writing a JavaScript Action | push (path filter), manual | [47-write-javascript-action.yml](.github/workflows/47-write-javascript-action.yml) | [Open lesson](presentations/concepts/47-write-javascript-action.html) |

### Background and parallel execution (48–53)

| # | Concept | Runs on | Workflow | Lesson |
| --- | --- | --- | --- | --- |
| 48 | Background steps and explicit `wait` synchronization | manual | [48-background-step-wait.yml](.github/workflows/48-background-step-wait.yml) | [Open lesson](presentations/concepts/48-background-step-wait.html) |
| 49 | Joining workers with `wait-all` | manual | [49-background-wait-all.yml](.github/workflows/49-background-wait-all.yml) | [Open lesson](presentations/concepts/49-background-wait-all.html) |
| 50 | Parallel step groups with `background` and a list `wait` | manual | [50-parallel-steps.yml](.github/workflows/50-parallel-steps.yml) | [Open lesson](presentations/concepts/50-parallel-steps.html) |
| 51 | Canceling a background step | manual | [51-background-cancel.yml](.github/workflows/51-background-cancel.yml) | [Open lesson](presentations/concepts/51-background-cancel.html) |
| 52 | Independent jobs versus background steps | manual | [52-independent-background-jobs.yml](.github/workflows/52-independent-background-jobs.yml) | [Open lesson](presentations/concepts/52-independent-background-jobs.html) |
| 53 | Background processes versus service containers | manual | [53-background-vs-service.yml](.github/workflows/53-background-vs-service.yml) | [Open lesson](presentations/concepts/53-background-vs-service.html) |

### Original starter workflows

| Workflow | Concept | Runs on |
| --- | --- | --- |
| [linux-basic.yml](.github/workflows/linux-basic.yml) | First basic workflow (runs on a Windows runner despite its name) | push |
| [windows-basic.yml](.github/workflows/windows-basic.yml) | Basic workflow on a Windows runner | push |
| [step-by-step-job-basic.yml](.github/workflows/step-by-step-job-basic.yml) | A Linux job followed by a Windows job | push |

The official actions used here include `actions/checkout`, `actions/setup-dotnet`, `actions/upload-artifact`, `actions/download-artifact`, Docker Buildx actions, and Azure/AWS deployment actions. Jobs run on separate runners, so files created in one job must be uploaded and downloaded when another job needs them.

## CI and CD in this repository

CI is demonstrated by restoring, building, and testing the Calculator project on every push and pull request. CD is introduced first as a safe packaging concept in workflow 29, then as opt-in Azure and AWS hosting lessons in workflows 33 and 34. Workflows 35–47 add intermediate and advanced patterns for concurrency, environments, reuse, composite and JavaScript Actions, containers, permissions, OIDC, scheduling, run reporting, and official Action composition. Workflows 48–53 explain the current background-execution primitives: `background`, `wait`, `wait-all`, and `cancel` (GitHub also documents a `parallel:` shorthand, but the workflow parser does not accept it yet), plus the difference between job-level parallelism and service containers. Workflow 32 is also opt-in because it can send a real SMS; it requires a Sparrow token secret, an approved sender variable, an authorized recipient, and an explicit confirmation input. Never place cloud credentials or SMS tokens in YAML or HTML.
