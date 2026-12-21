# Learning Guide: GitHub Actions CI/CD

Use the lessons in order. Ask students to run a workflow, inspect its logs, change one small detail, and run it again. The workflow files are intentionally short so the YAML can be read from top to bottom.

## Lesson 1: Introduction to GitHub Actions

**Objectives:** Explain automation, CI, CD, workflows, runners, and Actions.

**Workflow:** `.github/workflows/01-hello-world.yml`

**What it does:** Runs on a push and prints a greeting, operating system, repository, and branch.

**Important YAML:** `name`, `on`, `jobs`, `runs-on`, `steps`, and `run`.

**Walk-through:** A push starts the workflow. GitHub creates an Ubuntu runner. The job runs two shell steps in order, and GitHub provides repository information as environment variables.

**Exercise:** Change the greeting and add the commit SHA to the information step.

## Lesson 2: Workflow Structure and YAML

**Objectives:** Read the hierarchy of a workflow and identify jobs and steps.

**Workflow:** `.github/workflows/02-single-job.yml`

**What it does:** Checks out the repository, prints the current directory, lists files, and prints a message.

**Important YAML:** A job is a mapping under `jobs`; steps are a list under `steps`.

**Walk-through:** `checkout` makes repository files available. Each following step uses the same runner workspace.

**Exercise:** Add a step that displays the contents of `README.md`.

## Lesson 3: Triggers and Events

**Objectives:** Compare automatic and manual events and understand event inputs.

**Workflows:** `.github/workflows/01-hello-world.yml`, `.github/workflows/22-dotnet-build-and-test.yml`, `.github/workflows/25-manual-trigger.yml`, `.github/workflows/29-release-artifact.yml`

**What they do:** Demonstrate `push`, `pull_request`, `workflow_dispatch`, branch filters, and path filters.

**Important YAML:** The `on` key controls when a workflow starts. `workflow_dispatch.inputs` collects values from a person.

**Walk-through:** Open the Actions tab and compare which workflows run after a push, a pull request, or a manual start.

**Exercise:** Add a `description` or a second input to the manual workflow.

## Lesson 4: Jobs and Steps

**Objectives:** Distinguish a job from a step and understand the runner boundary.

**Workflows:** `.github/workflows/02-single-job.yml`, `.github/workflows/03-multiple-steps.yml`, `.github/workflows/04-multiple-jobs.yml`

**What they do:** Compare ordered steps in one job with independent jobs.

**Important YAML:** `runs-on` chooses a runner; `uses` invokes an Action; `run` executes shell commands.

**Walk-through:** Files created by steps in one job remain in that job's workspace. Independent jobs may use different runners and should not assume they share files.

**Exercise:** Add a third independent job to workflow 04.

## Lesson 5: Parallel and Sequential Execution

**Objectives:** Recognise when GitHub can run jobs in parallel and when order is required.

**Workflows:** `.github/workflows/05-parallel-jobs.yml`, `.github/workflows/06-sequential-jobs.yml`

**What they do:** Run three independent tasks, then run three tasks in a chain.

**Important YAML:** Jobs without `needs` are independent. `needs: job-id` creates an order.

**Walk-through:** Compare start times in the job view. In workflow 06, `build` waits for `prepare`, and `report` waits for `build`.

**Exercise:** Add a fourth job to the sequential chain.

## Lesson 6: Job Dependencies and Workflow Hierarchies

**Objectives:** Model branches, joins, and a simple CI/CD pipeline.

**Workflows:** `.github/workflows/07-job-dependencies.yml`, `.github/workflows/08-hierarchical-jobs.yml`

**What they do:** Build a dependency graph and then demonstrate Build, Test, Analysis, Package, and Deploy.

**Important YAML:** `needs: [job-b, job-c]` waits for all listed jobs.

**Walk-through:** Job D starts only after B and C. In workflow 08, Test and Analysis can run together after Build; Package waits for both.

**Exercise:** Add a security-scan job after Build and make Package wait for it too.

## Lesson 7: Variables and Outputs

**Objectives:** Use environment variables, predefined variables, and values passed between jobs.

**Workflows:** `.github/workflows/09-variables.yml`, `.github/workflows/10-environment-variables.yml`, `.github/workflows/11-job-outputs.yml`

**What they do:** Show custom variables, GitHub variables, variable scopes, `$GITHUB_OUTPUT`, and `needs` outputs.

**Important YAML:** `env` sets environment variables. A step output is exposed through `steps.id.outputs.name`; a job output is consumed through `needs.job-id.outputs.name`.

**Walk-through:** Workflow 11 writes a key-value pair to `$GITHUB_OUTPUT`, maps it as a job output, and reads it in the dependent job.

**Exercise:** Pass a second value, such as a course name, to the next job.

## Lesson 8: Artifacts

**Objectives:** Explain why artifacts exist and transfer files between runners.

**Workflows:** `.github/workflows/12-artifacts-upload.yml` through `.github/workflows/15-multiple-artifacts.yml`

**What they do:** Create files and folders, upload them, download them, and select one named artifact.

**Important YAML:** `actions/upload-artifact@v4` stores files; `actions/download-artifact@v4` retrieves them. `needs` ensures the producer finishes first.

**Walk-through:** Open a completed run and download an artifact manually. Then inspect workflow 14 to see the automated version.

**Exercise:** Add a `student-notes.txt` file to the multiple-artifacts workflow and upload it separately.

## Lesson 9: Operating System Runners

**Objectives:** Compare Ubuntu and Windows runners and notice shell differences.

**Workflows:** `.github/workflows/16-matrix-build.yml`, `.github/workflows/17-ubuntu-build.yml`, `.github/workflows/18-windows-build.yml`, `.github/workflows/19-cross-platform-build.yml`

**What they do:** Run shell commands and .NET builds on `ubuntu-latest` and `windows-latest`.

**Important YAML:** `runs-on` selects an operating system; a matrix can generate one job per operating system.

**Walk-through:** The .NET commands are portable. Ubuntu uses Bash by default and Windows uses PowerShell by default.

**Exercise:** Add `macos-latest` to workflow 16 if your repository's Actions plan allows it.

## Lesson 10: .NET 10 Build Automation

**Objectives:** Restore, build, and run a .NET application in a hosted runner.

**Workflow:** `.github/workflows/20-dotnet-hello-world.yml`

**What it does:** Installs .NET 10, restores, builds, and runs HelloWorld.

**Important YAML:** `actions/setup-dotnet@v4` installs the SDK; `--no-restore` and `--no-build` show how completed stages can be reused.

**Walk-through:** Compare the workflow commands with the local commands in the root README.

**Exercise:** Add a second output line to `examples/HelloWorld/Program.cs` and run the workflow.

## Lesson 11: Unit Testing with GitHub Actions

**Objectives:** Explain a test project and make a failed test visible in CI.

**Workflows:** `.github/workflows/21-dotnet-calculator-test.yml`, `.github/workflows/22-dotnet-build-and-test.yml`

**What they do:** Build the Calculator solution and run its xUnit tests.

**Important YAML:** `dotnet test` returns a failing exit code when a test fails, so the workflow reports failure.

**Walk-through:** Read `CalculatorTests.cs`, map each test to an operation, and inspect the normal test logger output.

**Exercise:** Add a test for subtraction with negative numbers.

## Lesson 12: Matrix Builds

**Objectives:** Understand how one workflow definition creates several jobs.

**Workflows:** `.github/workflows/16-matrix-build.yml`, `.github/workflows/23-dotnet-matrix-test.yml`

**What they do:** Generate Ubuntu and Windows jobs from one matrix and run the Calculator tests on each.

**Important YAML:** `strategy.matrix` defines combinations; `${{ matrix.os }}` selects the current value.

**Walk-through:** Open the run summary and observe two separately named jobs.

**Exercise:** Add a matrix value for `configuration` with `Debug` and `Release`.

## Lesson 13: Configuration Management

**Objectives:** Distinguish committed configuration, repository variables, and secrets.

**Workflow:** `.github/workflows/24-configuration-management.yml`

**What it does:** Displays Development, Testing, and Production JSON files and safely reports whether an optional secret exists.

**Important YAML:** `vars` reads repository variables; `secrets` reads encrypted repository secrets; matrix values select a configuration.

**Walk-through:** Add `APPLICATION_NAME` in Settings and rerun the workflow. Never echo a secret's value.

**Exercise:** Add a `Testing` configuration file value and explain why it differs from Production.

## Lesson 14: Conditional Execution

**Objectives:** Control steps and jobs based on earlier results.

**Workflow:** `.github/workflows/26-conditional-execution.yml`

**What it does:** Demonstrates `success()`, `failure()`, `always()`, a timeout, and `continue-on-error`.

**Important YAML:** `if` controls execution. `continue-on-error` keeps an expected failure from stopping the job.

**Walk-through:** The intentionally failing step is allowed to continue; the failure and always steps explain why they run.

**Exercise:** Add a step that runs only when `github.ref_name` is `main`.

## Lesson 15: Caching and Reusable Workflows

**Objectives:** Reduce repeated dependency downloads and centralise common workflow logic.

**Workflows:** `.github/workflows/27-caching.yml`, `.github/workflows/28-reusable-workflow.yml`

**What they do:** Cache NuGet packages and define a workflow callable through `workflow_call`.

**Important YAML:** `cache: true` enables setup-dotnet caching; `workflow_call` makes a workflow reusable; inputs make it configurable.

**Walk-through:** Run workflow 28 manually, then inspect its `workflow_call` section. A future caller can use `uses: ./.github/workflows/28-reusable-workflow.yml` from a job.

**Exercise:** Add a reusable input for the project path and use it in the build command.

## Lesson 16: Basic CI/CD Pipeline

**Objectives:** Connect build, test, packaging, and a safe delivery output.

**Workflows:** `.github/workflows/08-hierarchical-jobs.yml`, `.github/workflows/22-dotnet-build-and-test.yml`, `.github/workflows/29-release-artifact.yml`

**What they do:** Show the pipeline shape, run CI for pushes and pull requests, and package HelloWorld as a downloadable artifact on main-branch example changes.

**Important YAML:** Dependencies express promotion order; artifacts carry outputs; branch and path filters limit when packaging runs.

**Walk-through:** Treat workflow 22 as CI. Treat workflow 29 as a safe CD-style delivery step because it produces a versioned, downloadable package without needing cloud credentials.

**Exercise:** Add a Calculator publish artifact and define when it should be produced.
