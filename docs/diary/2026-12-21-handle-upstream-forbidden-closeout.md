# Diary: Close out upstream 403 handling

This entry records the verification and test closeout for the upstream 403 mapping. The production code came from [2026-12-14-handle-upstream-forbidden-implementation.md](./2026-12-14-handle-upstream-forbidden-implementation.md).

## Step 1: Verify the 403 contract and add missing test coverage

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets implement the plan
**Interpretation:** Verify the remaining acceptance criteria for the PRD, add the tests that were still missing, and run the build and unit tests.
**Inferred intent:** Confirm that the 403 path is covered end to end before the PRD is treated as closed.

### What I did

- Confirmed the generated client has a 403 branch in all four contact operations: `ContactsAsync`, `ContactAllAsync`, `ContactAsync`, and `WithbirthdaysAsync` in [WebApiClient.generated.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs). No regeneration was needed.
- Added `GetContactAsync_WhenWebApiClientThrowsWebApiClientExceptionWithForbidden_ThrowsServiceGatewayForbiddenException` in [GetContactAsyncTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/ContactGateway/GetContactAsyncTests.cs). It checks the exception type and that the inner exception is the original instance.
- Added `HttpStatusCode.Forbidden` to the status-code and value `TestCase`s in [OnExceptionTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Filters/ErrorHandling/ErrorHandlerFilter/OnExceptionTests.cs). The filter returns the factory's status and body for 403.
- The factory's 403 test already existed in `CreateProblemDetailsTests.cs`, so I didn't add another.

### What worked

- Focused runs: `ServiceGateways.Tests` `GetContactAsyncTests` 7/7 pass. `Bff.WebApi.Tests` `ErrorHandlerFilter` and `ProblemDetailsFactory` 59/59 pass.
- `dotnet build OSDevGrp.OSIntranet.Applications.sln`: 0 errors.
- Full `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"`: every project passes, with no failures.

### What warrants review

- The PRD's Contact OpenAPI follow-up is still open. It belongs to the contacts task, not this one. Check the gateway-originated 403 in the BFF OpenAPI document once the BFF contact endpoints exist.
- The error filter tests mock `IProblemDetailsFactory`, so they only check that the status code and body pass through. The safe body content is covered by the factory test.

## Step 2: Review the tagged TODO.md against the 403 behavior

**Author:** main

### Prompt Context

**Verbatim prompt:** /diary (tagged file: TODO.md)
**Interpretation:** Record this session's work in the diary, using the tagged TODO.md as a reference point.
**Inferred intent:** Keep the diary accurate about what the backlog says and where it differs from the shipped behavior.

### What I did

- Searched [TODO.md](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/TODO.md) for `403`, `Forbidden`, and `forbidden`. There were no matches.
- Read the BFF contacts section around lines 45–70. It says the 404 mapping is opt-in, with "only contact detail opts in". The shared conversion no longer works that way, so the text is stale.
- Left TODO.md unchanged. The stale 404 wording was already noted as accepted in the implementation diary, and this step is documentation only.

### Why

The diary should record what the backlog says and where it no longer matches the code. A reviewer comparing TODO.md with the code would otherwise find a conflict with no explanation.

### What worked

- The grep returned no matches, so the 403 work does not need a TODO.md change.

### What didn't work

- Nothing failed in this step.

### What I learned

- The 403 and 404 mappings in `WebApiClientExceptionExtensions` apply to all callers. The opt-in wording in TODO.md describes an older design.

### What was tricky

- The TODO.md section is about contacts in general. The stale line is about 404 and the shared converter, so it's easy to read as a contacts-only note.

### What warrants review

- TODO.md lines 56–57 still say 404 is opt-in. Decide whether to update that text in a separate change.

### Future work

- Update the stale TODO.md wording about the 404 opt-in, in a separate change, once the team confirms the shared behavior is the intended one.

## Step 3: Verify AC3 and close out the iteration

**Author:** main

### Prompt Context

**Verbatim prompt:** Can we do something to finish up
**Interpretation:** Close the remaining gap in the PRD's acceptance criteria and finish the iteration.
**Inferred intent:** Confirm the BFF's 403 response contract, which was the only criterion without a clear test reference.

### What I did

- Read [ProblemDetailsFactory.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi/Filters/ErrorHandling/ProblemDetailsFactory.cs). The forbidden entry sets status 403, title "Forbidden", the fixed detail, and `Instance` from `httpRequest.GetEncodedUrl()`.
- Read `CreateProblemDetailsTestBase.cs`. `VerifyProblemDetails` asserts status, title, detail, `Instance` (equal to the request URL), and that `Extensions` is empty.
- Confirmed that [ErrorHandlerFilter.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi/Filters/ErrorHandling/ErrorHandlerFilter.cs) adds `application/problem+json`. `OnExceptionTests.cs` asserts this.

### Why

AC3 requires the 403 body to be safe and point at the BFF URL. The factory test and filter test together cover that, so no new test was needed.

### What worked

- The forbidden factory test uses a random upstream message, and the expected detail is fixed. Equality on `Detail` therefore proves the upstream message does not leak.

### What didn't work

- Nothing failed in this step.

### What I learned

- The factory test covers the body and the filter test covers the content type. Neither needs an end-to-end host test, which the test-host CS9137 issue rules out.

### What was tricky

- The filter tests mock `IProblemDetailsFactory`, so the body contents come only from the factory test. The two tests together cover AC3.

### What warrants review

- AC3 has no single test that checks the full HTTP response. Reviewers should accept the split coverage or request an end-to-end test once the interceptor issue is fixed.

### Future work

- Add a host-level 403 test once the Bff.WebApi test project can run host-based tests.
