# Diary: Spike a host-level test for Bff.WebApi

This entry records a time-boxed spike on whether `OSDevGrp.OSIntranet.Bff.WebApi.Tests` can host the BFF in a test again. The goal was a host-level 403 test for the upstream-forbidden handling in the [handle-upstream-forbidden PRD](/tasks/2026-12-14-handle-upstream-forbidden/PRD.md). The earlier closeout said this was blocked by `CS9137`. No production code changed, and the spike was reverted.

## Step 1: Spike whether the BFF host runs in the test project

**Author:** main

### Prompt Context

**Verbatim prompt:** host-403-test
**Interpretation:** The user picked "Investigate a host-level 403 test for Bff.WebApi" from the next-step options I had offered. That option was based on the closeout diary's note that the test project could not run host-based tests.
**Inferred intent:** Find out whether the blocker still holds. If it does, decide what the next iteration should be. If it doesn't, add the 403 test.

**Verbatim prompt:** yes
**Interpretation:** Approval to run the first iteration I had proposed, which was a time-boxed spike to fix `CS9137` and confirm a minimal host test builds.
**Inferred intent:** Test the blocker directly before committing to a full host test.

### What I did

- Read the blocker in the diaries. [2026-12-21-handle-upstream-forbidden-closeout.md](/docs/diary/2026-12-21-handle-upstream-forbidden-closeout.md) says the host test is blocked by "the test-host CS9137 issue". [2026-12-21-expose-bff-contact-list-detail.md](/docs/diary/2026-12-21-expose-bff-contact-list-detail.md) quotes the error as `CS9137: The 'interceptors' feature is not enabled in this namespace`. That error came from the OpenAPI source-generated file once a host was registered.
- Searched the repo's project files. No `.csproj` or `.props` file sets `InterceptorsNamespaces` or `InterceptorsPreviewNamespaces`. The production [OSDevGrp.OSIntranet.Bff.WebApi.csproj](/OSDevGrp.OSIntranet.Bff.WebApi/OSDevGrp.OSIntranet.Bff.WebApi.csproj) references `Microsoft.AspNetCore.OpenApi` 11.0.1 and sets no interceptor property either.
- Added `Microsoft.AspNetCore.Mvc.Testing` 11.0.1 to [OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj) with `dotnet add package`. The version matches [OSDevGrp.OSIntranet.Mvc.Tests.csproj](/OSDevGrp.OSIntranet.Mvc.Tests/OSDevGrp.OSIntranet.Mvc.Tests.csproj).
- Added a temporary `HostSpikeTests` class that creates `WebApplicationFactory<Program>` and asserts that a client is returned.
- Built the test project with `dotnet build ... --no-restore`. It succeeded with 0 errors and 3 warnings.
- Ran `dotnet test ... --no-build --filter "FullyQualifiedName~HostSpikeTests"`. It passed: 1 test, 367 ms.
- Deleted `HostSpikeTests.cs` and reverted the csproj with `git checkout`. `git status` was clean afterwards.

### Why

The next iteration depends on whether a host test is viable. Adding a host test is a larger change than a csproj fix, so I checked feasibility with a minimal host test before writing a 403 test.

### What worked

- The `Bff.WebApi` host starts under `WebApplicationFactory<Program>`. `Program` is reachable from the test project because `Bff.WebApi` already has `InternalsVisibleTo` for `*.Tests`.
- The test project builds with the host reference. The `CS9137` error did not come back in this setup.
- The revert is complete, and no production file changed.

### What didn't work

- My first cleanup command returned "The execution of this tool, or a previous tool was interrupted." I could not tell whether the deletion and revert had run. I checked with `git status --short` before continuing. The spike file and the csproj change were still present, so I ran the cleanup again. `git status --short` then showed nothing, so the tree is clean.
- The spike test was tagged `[Category("UnitTest")]`. That was wrong. It starts the full host, so it's an integration test. It passed here only because the local machine has configuration. The repo's unit-test filter, `Category=UnitTest`, is meant to run without external services. The spike never ran in CI, so the tag was never checked there.

### What I learned

- The `CS9137` blocker did not reproduce with the current packages and csproj. The diaries describe an earlier state, probably with a different test host setup. Future notes should record the exact setup that failed.
- A host test has no real fixture to hold yet. The contact policy uses the cookie scheme `Schemes.Internal` ([Program.cs](/OSDevGrp.OSIntranet.Bff.WebApi/Program.cs#L209)), so any 403 test needs a fake authentication scheme. The 403 path also needs `IContactGateway` mocked to throw `ServiceGatewayForbiddenException`, which is defined in [ServiceGatewayForbiddenException.cs](/OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces/Exceptions/ServiceGatewayForbiddenException.cs).

### What was tricky

- The interrupted cleanup made it unclear whether the changes were still there. Checking `git status` before retrying was the only reliable way to tell.
- The `Category` tag on the spike was easy to get wrong because the host test passed locally. Passing locally says nothing about whether a test belongs in the unit filter.

### What warrants review

- Confirm that `Microsoft.AspNetCore.Mvc.Testing` is not in the tree. The spike reverted the csproj, so the package reference should be gone.
- If a host test is added, check its category. It must not match `Category=UnitTest`, and the unit-test command in the repo instructions must still exclude it.

### Future work

- Write the 403 host test as an integration-category test. It needs a fake `Schemes.Internal` authentication handler, the contact policy's claims, and a mocked `IContactGateway` that throws `ServiceGatewayForbiddenException`. Check the repo's existing integration-category name before choosing one.
- Decide whether the 403 test is worth its cost, given that the controller, filter, and factory tests already cover the body and content type. The closeout diary records that trade-off.
