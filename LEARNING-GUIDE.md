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

## Lesson 17: Advanced `if` Conditions

**Objectives:** Use manual boolean inputs, job outputs, job-level `if`, `needs`, and `always()` to control a workflow graph.

**Workflow:** `.github/workflows/30-if-conditions.yml`

**What it does:** Evaluates a manual input, conditionally runs an optional job, and always prints a summary even when the optional job is skipped.

**Important YAML:** `if` can guard a step or a job. `needs` exposes a previous job's outputs and result. `always()` is useful for summaries and cleanup.

**Walk-through:** Run the workflow once with `run_optional` false and once with true. Compare the skipped and successful job states.

**Exercise:** Add a second condition that only permits the optional job on the `main` branch.

## Lesson 18: Runner Command-Line Tools

**Objectives:** Use shell commands on the operating system that actually runs a job.

**Workflow:** `.github/workflows/31-runner-command-line-tools.yml`

**What it does:** Runs Bash commands on Ubuntu and PowerShell commands on Windows, including `pwd`, `ls`, `dir`, `echo`, `cat`, and file creation commands.

**Important YAML:** `runs-on` selects the operating system. Ubuntu uses Bash by default; Windows uses PowerShell. `shell` can make that choice explicit.

**Walk-through:** Compare `pwd` with `Get-Location`, `ls` with `Get-ChildItem`/`dir`, `cat` with `Get-Content`, and `touch` with `New-Item`.

**Exercise:** Add a nested folder on both runners, create a file inside it, then list and read that file with the native shell commands.

## Lesson 19: Sparrow SMS in Nepal

**Objectives:** Send one controlled SMS through an external API without committing credentials or accidentally sending messages on every push.

**Workflow:** `.github/workflows/32-sparrow-sms.yml`

**What it does:** Runs only through `workflow_dispatch`, validates one 10-digit recipient, requires explicit confirmation, and POSTs `token`, `from`, `to`, and `text` to Sparrow SMS.

**Important YAML:** Store `SPARROW_SMS_TOKEN` as a GitHub secret and `SPARROW_SMS_SENDER` as a repository variable. Never expose the token in source, logs, or a browser-side HTML page.

**Walk-through:** Configure the secret and sender only after obtaining Sparrow credentials and permission to message the recipient. Start with a number you control and a short test message.

**Exercise:** Add a dry-run input that prints the request shape without calling the API, then require an explicit send confirmation.

## Lesson 20: Host HTML on Azure

**Objectives:** Deploy a static HTML site to Azure Static Web Apps using a deployment token stored in GitHub Secrets.

**Workflow:** `.github/workflows/33-host-html-azure.yml`

**What it does:** Manually deploys `examples/StaticSite/` with the official `Azure/static-web-apps-deploy` action after a confirmation input is set to true.

**Important YAML:** `app_location` identifies the static site. `AZURE_STATIC_WEB_APPS_API_TOKEN` belongs in GitHub Secrets. The workflow uses an environment so approvals can be added before deployment.

**Walk-through:** Create an Azure Static Web App, add its deployment token as a secret, then run the workflow manually.

**Exercise:** Change `index.html`, add a custom 404 page, and deploy again.

## Lesson 21: Host HTML on AWS S3

**Objectives:** Upload static HTML to S3 using GitHub OIDC and a least-privilege IAM role instead of long-lived access keys.

**Workflow:** `.github/workflows/34-host-html-aws.yml`

**What it does:** Manually assumes an AWS role with `id-token: write`, then runs `aws s3 sync` for `examples/StaticSite/`.

**Important YAML:** The IAM role trust policy must restrict the GitHub repository and branch. `AWS_DEPLOY_ROLE_ARN` is a secret, `AWS_STATIC_SITE_BUCKET` is a repository variable, and the role should allow only the required bucket actions.

**Walk-through:** Configure the GitHub OIDC provider, IAM trust policy, role permissions, bucket, and optional static website/CloudFront settings before running the workflow.

**Exercise:** Add CloudFront and invalidate only changed paths after the S3 sync.

## Lesson 22: Concurrency Control

**Objectives:** Prevent stale workflow runs from consuming resources or racing with newer runs.

**Workflow:** `.github/workflows/35-concurrency.yml`

**What it does:** Uses a concurrency group based on workflow and ref, canceling an older in-progress run when a newer run starts.

**Important YAML:** `concurrency.group` defines the lock; `cancel-in-progress: true` removes stale work.

**Exercise:** Change the group to include an environment name and explain when cancellation is safe.

## Lesson 23: Protected Environments

**Objectives:** Put human approval and deployment secrets at an environment boundary.

**Workflow:** `.github/workflows/36-protected-environment.yml`

**What it does:** Targets a `production` environment only after a manual confirmation input. Repository settings can add required reviewers and wait timers.

**Important YAML:** `environment.name` connects a job to environment protection rules. Configure approvals in GitHub settings, not in a shell script.

**Exercise:** Add a `staging` environment and require approval only for production.

## Lesson 24: Reusable Workflow Callers

**Objectives:** Call a reusable workflow and pass typed inputs from an orchestration workflow.

**Workflow:** `.github/workflows/37-reusable-workflow-caller.yml`

**What it does:** Calls workflow 28 and passes `Debug` or `Release` as its configuration input.

**Important YAML:** A job-level `uses` calls a reusable workflow; `with` supplies its `workflow_call` inputs.

**Exercise:** Add a second caller that passes Debug and compare its build output.

## Lesson 25: Composite Actions

**Objectives:** Package repeated steps into a local Action.

**Workflow:** `.github/workflows/38-composite-action.yml`

**What it does:** Calls `.github/actions/greet/action.yml`, which defines a composite Action with an input.

**Important YAML:** `runs.using: composite` and `shell` define the local Action's execution model.

**Exercise:** Add an optional greeting input and produce a second output file.

## Lesson 26: Docker Buildx and Cache

**Objectives:** Build a container image, use Buildx cache, and separate building from publishing.

**Workflow:** `.github/workflows/39-docker-build.yml`

**What it does:** Builds the static site Dockerfile, exports cache to GitHub Actions cache, loads the image locally, and inspects it. It does not push to a registry.

**Important YAML:** `load: true` makes the image available to Docker on the runner; `cache-from` and `cache-to` speed up later builds.

**Exercise:** Add a second platform only after the single-platform build is understood.

## Lesson 27: Container Jobs and Services

**Objectives:** Run a job inside a container and connect it to a service container.

**Workflow:** `.github/workflows/40-service-containers.yml`

**What it does:** Runs Node inside a job container and checks a Redis service through the hostname `redis`.

**Important YAML:** `container` defines the job environment; `services` starts dependency containers on the job network; health options help the service become ready.

**Exercise:** Add a second service and document its hostname and port.

## Lesson 28: Least-Privilege Permissions

**Objectives:** Reduce the automatic `GITHUB_TOKEN` permissions to the minimum required.

**Workflow:** `.github/workflows/41-permissions.yml`

**What it does:** Uses `contents: read` for checkout and keeps the token value out of logs.

**Important YAML:** `permissions` can be set at workflow or job scope. Start with read-only access and add only the permission a specific API call needs.

**Exercise:** Add a separate job with one narrowly justified extra permission.

## Lesson 29: OpenID Connect Identity

**Objectives:** Understand how a workflow receives a short-lived identity for a cloud provider.

**Workflow:** `.github/workflows/42-oidc-identity.yml`

**What it does:** Confirms that the OIDC request interface is available without requesting, printing, or exchanging a token.

**Important YAML:** `id-token: write` permits an OIDC token request; the cloud provider still needs a trust policy constrained to repository, branch, and environment claims.

**Exercise:** Connect the diagnostic to a sandbox read-only cloud role.

## Lesson 30: Scheduled Automation

**Objectives:** Use cron schedules and understand UTC timing.

**Workflow:** `.github/workflows/43-scheduled-workflow.yml`

**What it does:** Runs at 02:17 UTC on weekdays and also supports a manual test run.

**Important YAML:** `schedule.cron` uses five-field POSIX cron in UTC. Keep `workflow_dispatch` so changes can be tested immediately.

**Exercise:** Change the schedule to weekly and document its UTC time.

## Lesson 31: Job Summaries and Annotations

**Objectives:** Make run results easier to review than raw log output.

**Workflow:** `.github/workflows/44-summaries-and-annotations.yml`

**What it does:** Writes a Markdown table to `$GITHUB_STEP_SUMMARY` and emits notice and warning annotations.

**Important YAML:** `$GITHUB_STEP_SUMMARY` creates a run-page summary; workflow commands such as `::notice::` annotate logs and the Actions UI.

**Exercise:** Add a table row for the workflow ref and the final job result.

## Lesson 32: Using Official Actions

**Objectives:** Read an Action's purpose, configure its inputs, and consume its outputs.

**Workflow:** `.github/workflows/45-using-official-actions.yml`

**What it does:** Composes `actions/checkout`, `actions/setup-dotnet`, `actions/upload-artifact`, and `actions/download-artifact` in one job.

**Important YAML:** `uses` selects the packaged Action; `with` supplies inputs; step IDs expose outputs through `steps.<id>.outputs` when an Action provides them.

**Walk-through:** Open each Action's README, identify required inputs, and compare the uploaded artifact with the downloaded folder.

**Exercise:** Replace the uploaded folder with test results and explain each Action's input and output contract.

## Lesson 33: Writing a Composite Action

**Objectives:** Create a repository-local Action with inputs, steps, and outputs.

**Workflow:** `.github/workflows/46-write-composite-action.yml`

**What it does:** Calls `.github/actions/learning-summary/action.yml`, which writes a Markdown summary and returns its file path.

**Important YAML:** `action.yml` uses `runs.using: composite`; outputs map to a step output with `value: ${{ steps.<id>.outputs.<name> }}`.

**Walk-through:** Read the Action metadata, follow the `uses: ./...` path, and inspect the output consumed by the next step.

**Exercise:** Add an author input and include it in the generated summary.

## Lesson 34: Writing a JavaScript Action

**Objectives:** Build a code-based Action with Node.js, metadata, an input, and a workflow output.

**Workflow:** `.github/workflows/47-write-javascript-action.yml`

**What it does:** Calls `.github/actions/hello-javascript/action.yml`, which runs `index.js` with the Node 24 runtime and writes a greeting to `GITHUB_OUTPUT`.

**Important YAML:** JavaScript Action metadata declares `runs.using`, `runs.main`, inputs, and outputs. The JavaScript file must be included with the Action when it is used.

**Walk-through:** Trace the input environment variable `INPUT_WHO_TO_GREET`, the JavaScript output command, and the caller's `steps.hello.outputs.greeting` expression.

**Exercise:** Add a debug input and emit debug information without printing secrets.

## Lesson 35: Background Steps and `wait`

**Objectives:** Start work asynchronously, keep the foreground moving, and synchronize on a named step.

**Workflow:** `.github/workflows/48-background-step-wait.yml`

**What it does:** A short worker runs with `background: true`; the next step runs immediately; `wait: worker` blocks until the worker has completed.

**Important YAML:** The background step needs a stable `id`. After `wait`, files and outputs from that step are safe to consume.

**Exercise:** Replace the sleep-based worker with a small build or report command.

## Lesson 36: `wait-all` for Multiple Workers

**Objectives:** Coordinate several background steps without naming each one in a join step.

**Workflow:** `.github/workflows/49-background-wait-all.yml`

**What it does:** Two independent workers create files at different speeds, then `wait-all` holds the report until both are complete.

**Important YAML:** `wait-all:` has no value. It joins all active background steps and fails if one of them fails.

**Exercise:** Add a third worker and include its output in the report.

## Lesson 37: Parallel Step Groups

**Objectives:** Run a self-contained set of independent steps concurrently.

**Workflow:** `.github/workflows/50-parallel-steps.yml`

**What it does:** Three tasks start together with `background: true`, and a single `wait: [inspect-files, check-system, prepare-notes]` joins the group before the final report step.

**Important YAML:** A parallel group is background steps followed by one `wait` that lists every id in the group. GitHub documents a `parallel:` shorthand for this, but the workflow parser currently rejects it with "Unexpected value 'parallel'", so this lesson uses the supported keys. Use `wait-all` instead when you want every active background step, not a named group.

**Exercise:** Add a documentation task to the group and explain why the final step sees all three files.

## Lesson 38: Canceling a Background Step

**Objectives:** Give a long-running process a deliberate lifecycle end.

**Workflow:** `.github/workflows/51-background-cancel.yml`

**What it does:** A monitor runs beside the main task, then `cancel: monitor` sends it a termination signal before the job continues.

**Important YAML:** The `cancel` value is the background step's `id`. Use it for watchers, log tails, and local servers that should stop after the task under test finishes.

**Exercise:** Add a shell `trap` cleanup message and verify it appears when the monitor is canceled.

## Lesson 39: Independent Jobs versus Background Steps

**Objectives:** Distinguish workflow-level parallel jobs from asynchronous steps inside one job.

**Workflow:** `.github/workflows/52-independent-background-jobs.yml`

**What it does:** Linux and Windows jobs can start independently on separate runners, while a report job waits for both through `needs`.

**Important YAML:** Background steps share one job workspace. Jobs do not share a filesystem; use artifacts or outputs when data must cross the runner boundary.

**Exercise:** Upload a result from each job and download both in the report job.

## Lesson 40: Background Process versus Service Container

**Objectives:** Choose between explicit process lifecycle control and a runner-managed dependency.

**Workflow:** `.github/workflows/53-background-vs-service.yml`

**What it does:** One job starts a local HTTP server with `background: true`, uses it, and cancels it. A second job receives Redis through `services` with a health check.

**Important YAML:** A background process is a step you start and stop. A service container is a named dependency whose lifecycle and network setup are managed by the runner.

**Exercise:** Add a second service and document its hostname, port, and health command.
