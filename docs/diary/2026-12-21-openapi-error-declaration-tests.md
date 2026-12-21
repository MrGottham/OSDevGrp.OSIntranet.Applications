# Diary: Regression test for BFF OpenAPI 403/404 declarations

Add an automated test that checks the `[ProducesResponseType]` declarations for 403 and 404 on the BFF controller actions match an explicit expected matrix. This is the open item left by the `expose-bff-contacts` closeout. The change is test-only, with no production code changes.

## Step 1: Add the OpenAPI error declaration matrix test

**Author:** main

### Prompt Context

**Verbatim prompt:** Let go with A
**Interpretation:** Proceed with option A from the plan: an explicit per-action expected matrix in the test, rather than inferring expectations from gateway call graphs.
**Inferred intent:** Lock in the current 403/404 declarations so that future controller changes cannot silently drift from what the OpenAPI document advertises.

### What I did

Created `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/OpenApiErrorResponseDeclarationTests.cs`. It is a `[TestFixture]` class with a static `ActionExpectation[]` matrix. Each entry names a controller type, an action via `nameof(...)`, and the expected 403/404 status codes. The matrix covers the Accounting, Contact, Security and Home controllers.

The main test, `DeclaredErrorStatusCodes_WhenCalled_MatchesExpectedStatusCodes`, reads the `ProducesResponseTypeAttribute` declarations from each action, keeps only 403 and 404, and asserts equivalence with the matrix. The second test, `PublicActions_WhenCalled_AreAllListedInExpectations`, fails if a public action on those controllers has no matrix entry. Both carry `[Category("UnitTest")]`.

### Why

The BFF OpenAPI document is generated from these attributes. The host used to run in tests was removed in an earlier iteration, so generating the document during a test is not practical. Reflection on the attributes gives the same guarantee without spinning up infrastructure.

### What worked

The focused run passed, 28 of 28. The full `Category=UnitTest` run of the Bff.WebApi.Tests project passed, 880 of 880.

A mutation check confirmed the test catches drift. I temporarily added a 404 to `SecurityController.UserInfoAsync` in the matrix, and the parameterized test failed for that action. I then reverted the change.

### What didn't work

Nothing failed in the build or in the first test run.

### What I learned

The 403/404 declarations use `(int)HttpStatusCode.Forbidden` and `(int)HttpStatusCode.NotFound`, not literal numbers. Searching for numeric codes with grep misses them, so the test reads the attribute values through reflection.

The matrix records what the attributes declare, not what the code can actually return. Those are different things, and the test only guarantees the first.

### What was tricky

Some declarations may not match runtime reachability. `HomeController.IndexAsync` calls gateways but declares no 403. `AccountingsAsync` declares 403 but no 404. The Security verification actions declare neither. I encoded these as they are rather than changing production code in this iteration, so the matrix currently locks in these gaps.

### What warrants review

Review the matrix in `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/OpenApiErrorResponseDeclarationTests.cs` against the controllers under `/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/`. Check that the namespaces used in the `typeof(...)` entries match the actual controller namespaces. The `Contact` and `Security` namespaces were inferred from the file-scoped pattern, not checked directly, but the test compiled and ran, so they are correct.

Validate with `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --filter "FullyQualifiedName~OpenApiErrorResponseDeclarationTests&Category=UnitTest"`.

### Future work

Decide whether the unreachable or missing declarations listed above should be fixed in the controllers. If they are fixed, update the matrix in the same change. A follow-up could also check reachability against the gateway exceptions that `ProblemDetailsFactory` maps to 403 and 404.

## Step 2: Review the matrix against reachability and make the discovery test fail for new actions

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets make the matrix review and make sure we have an failing test when implementing new methods
**Interpretation:** Trace each matrix entry to the gateway calls it can actually make. Correct any mismatch. Change the test so that a new public action without a matrix entry fails, instead of only the four hard-coded controllers being checked.
**Inferred intent:** Make the matrix trustworthy as a regression guard, so that it reflects what the API can return and so that new endpoints cannot bypass it.

The user then answered the question about `HomeController.IndexAsync` with `add_403`, meaning add the declaration.

### What I did

Traced each action from its controller to its feature and on to the gateways. Most entries were correct. `HomeController.IndexAsync` was not. Its `IndexFeature` calls `UserInfoProvider.GetUserInfoAsync` on every request. For an authenticated user with accounting access, that reaches `IAccountingGateway.GetAccountingsAsync`, so a 403 is reachable, but the action declared none.

I added `[ProducesResponseType(typeof(ProblemDetails), (int) HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]` to `/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Home/HomeController.cs`, and changed the `IndexAsync` matrix entry from `[]` to `[Forbidden]`. This is the only production change in this step.

In `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/OpenApiErrorResponseDeclarationTests.cs`, I left the discovery approach from the previous change as it was: `typeof(HomeController).Assembly.GetTypes()`, filtered to non-abstract `ControllerBase` types. Before that change, the test only checked four hard-coded controllers, so a new controller would have passed silently.

To confirm the new-action failure, I created a temporary `/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/TempProbeController.cs` with one unlisted `Get` action, ran the test, and deleted the file.

### Why

A regression matrix that disagrees with the code gives false confidence. Changing the expectation to `[Forbidden]` while leaving the attribute off would make the test fail, so the attribute and the matrix had to change together. The discovery check is what makes "failing test when implementing new methods" hold in practice.

### What worked

The focused run passed 28 of 28 after the attribute change. The full `Category=UnitTest` run of Bff.WebApi.Tests passed 880 of 880. The probe made the discovery test fail with `Extra (1): < (TempProbeController, "Get") >`, which is the expected failure. After I deleted the probe, the focused run passed 28 of 28 again.

### What didn't work

The first `ask_user` call used the wrong schema and failed with this error: `Invalid input: "requestedSchema": Expected object, received string`. The second call, with `requestedSchema` as a JSON object, worked. The schema error was mine, not the user's.

### What I learned

`IndexAsync` is `[AllowAnonymous]`, but `UserInfoProvider` returns null for anonymous callers before any gateway call. So the 403 is reachable only for authenticated users with accounting access. The 403 declaration is correct, but it doesn't apply to anonymous requests.

Matching the declared 403 to a real gateway path turned out to be a useful check. The reflection test can't see reachability, so the review was done by reading the code.

### What was tricky

Step 1's matrix recorded the `IndexAsync` gap as a known mismatch. It was not caught by the test, because the matrix had been written to match the attributes rather than the code paths. The tracing review was the only way to find it.

The 404 entries for list endpoints (`AccountingsAsync`, `ContactsAsync`, `AccountingPreCreationAsync`, `UserInfoAsync`) are still assumed to be unreachable. That assumption comes from the endpoint shape and has not been checked against the upstream WebApi.

### What warrants review

Check the new attribute on `IndexAsync` in `/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Home/HomeController.cs` and the `[Forbidden]` matrix entry for it. Confirm that the probe file `TempProbeController.cs` is gone. Also confirm the staging state: `git status` shows the test file, `HomeController.cs`, and this diary as staged (`A`/`M`), but I did not run `git add`, so those were staged outside this session.

Validate with `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --filter "Category=UnitTest"`.

### Future work

Verify the 404 assumption for list and single-item endpoints against the upstream WebApi. The stale 404 opt-in wording in `/TODO.md` is still unresolved and is out of scope for this iteration.
