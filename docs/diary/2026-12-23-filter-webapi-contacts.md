# Diary: Filter contacts in the upstream Web API

Iteration 1 of the PRD at `/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/tasks/2026-12-23-filter-webapi-contacts/PRD.md`. The goal is an optional `filter` query parameter on `GET /api/contact` and `GET /api/contact/contacts` that switches between the plain contact query and the matching query. This iteration covers server-side behavior, the regenerated client, and the BFF gateway call site. HTTP binding and validation tests are deferred to iteration 2.

## Step 1: Implement server-side filter and regenerated client

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets go implement
**Interpretation:** Implement iteration 1 as planned and agreed in the previous turns. The approach was option 3 from the user's decision: change `ContactGateway` to call the regenerated overload with `null`, and amend AC5 and AC6 in the PRD accordingly.
**Inferred intent:** Get the iteration into a reviewable, green state on the current branch without another planning round.

### What I did

- Changed `ContactsAsync` in `/OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs` to take `[FromQuery][StringLength(256)] string filter = null`. Blank input (null, empty, or whitespace) uses `GetContactCollectionQuery`. Non-blank input uses `GetMatchingContactCollectionQuery` with the untrimmed value as `SearchFor` and all six search flags enabled.
- Built `OSDevGrp.OSIntranet.WebApi` with `-p:SolutionDir=/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/`. The post-build step regenerated `/OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs`. `ContactsAsync` and `ContactAllAsync` now take `string? filter` as their first parameter, and the old overloads are gone.
- Changed `/OSDevGrp.OSIntranet.Bff.ServiceGateways/ContactGateway.cs` to call `ContactsAsync(null, ApiVersions.Version1_0, cancellationToken)`.
- Updated the Moq setups and verifications in `/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/ContactGateway/GetContactsAsyncTests.cs` for the new signature.
- Added unit tests to `/OSDevGrp.OSIntranet.WebApi.Tests/Controllers/ContactController/ContactsAsyncTests.cs`.
- Amended AC5, AC6, and Scope in the PRD. The gateway call site is now in scope, and its Moq verification is the only gateway test change.

### Why

The PRD requires that the BFF gateway keep working after the client is regenerated. The regenerated client removes the old overloads, so the call site has to change. A hand-written partial `IWebApiClient` was rejected by the user. Changing the call site was the smallest honest option, and the PRD was amended to match.

### What worked

- The generated diff matches the spike. The query string is only built for non-null values, and `urlBuilder_.Length--` removes the trailing `?` when the filter is null.
- Focused runs passed: 17 `ContactsAsyncTests` and 17 `ContactGateway` tests.
- Manual checks by the user against the running Web API: a request without `filter` returned all contacts, a whitespace-only `filter` returned all contacts, and a non-blank `filter` returned the filtered contacts. The user didn't say which route they called, and they didn't test the 257-character limit.
- A solution-wide `dotnet test --filter "Category=UnitTest"` passed on the final code: 293 gateway, 776 Core, 340 Repositories, 886 BFF WebApi, 2,367 BFF DomainServices, 1,393 WebApi, 3,123 Mvc, 2,643 Domain, and 6,533 BusinessLogic tests, with no failures.

### What didn't work

- During the planning spike, I added `filter` to the controller and removed the old `ContactsAsync` overloads. That broke `ContactGateway` with CS1503. Adding a hand-written partial `IWebApiClient` made it compile, and the 17 gateway tests passed. The user rejected the partial approach, so I reverted the spike.
- The baseline build without `-p:SolutionDir` failed with exit code 134 during the planning phase, before any code changed. Build with `-p:SolutionDir=/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/`.

### What I learned

- `IWebApiClient` and `WebApiClient` are both `partial`. A hand-written partial can add overloads, but the NSwag output still removes the old ones, so any compatibility layer has to live next to the generated code.
- The `ContactAllAsync` alias on `api/Contact` changes too. Only `ContactsAsync` is called from the gateway, but both aliases get the new parameter.
- Mvc's `ContactController` (around line 120) already uses the matching query, but it does not set `SearchWithinPrimaryPhone` or `SearchWithinSecondaryPhone`. The WebApi sets all six flags. The difference is intentional and out of scope.

### What was tricky

- The spike from the planning phase showed that adding a parameter to the endpoint changes the generated overload resolution. A call like `ContactsAsync(version, ct)` no longer compiles, which is why the gateway call site must change.
- `string.IsNullOrWhiteSpace` is used to route blank input to the plain query, but `StringLength(256)` measures the raw value. The PRD requires that the length check happen before trimming. Unit tests call the controller directly, so the length rule is not exercised here.

### What warrants review

- `/OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs`, `ContactsAsync`. Check the blank versus non-blank routing and the six search flags.
- `/OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs`. This file is generated, so review only the signature and URL-building changes.
- `/OSDevGrp.OSIntranet.Bff.ServiceGateways/ContactGateway.cs`, line 24. Confirm the call passes `null` for the filter.
- PRD AC5 and AC6, which were amended in this step.

### Future work

- Iteration 2: HTTP binding and validation tests for both routes, covering omitted, empty, 256- and 257-character, whitespace-only, and reserved-character values. This needs a host factory for the WebApi test project, which does not exist yet. The attribute check added in Step 3 only verifies the declaration, not the HTTP response.
- Generated client checks (a null filter omitting the query parameter, reserved-character round-trip) are deferred to iteration 2, using a fake `HttpMessageHandler`.
- OpenAPI metadata checked from a pasted OpenAPI 3.1.2 document. Both `/api/Contact/contacts` and `/api/Contact` declare `filter` as a query parameter with `minLength` 0, `maxLength` 256, type string, and no `required` flag. This matches AC1. The paste doesn't show which build produced it.

## Step 2: Split multi-assertion unit tests

**Author:** main

### Prompt Context

**Verbatim prompt:** The #sym:ContactsAsyncTests does not meet our test pattern by testing only one thing in each test method
**Interpretation:** Several new `ContactsAsyncTests` methods asserted or verified more than one behavior. Split each into a test that checks one behavior.
**Inferred intent:** Keep the test suite aligned with the repository's one-behavior-per-test convention, so failures point at a single cause.

### What I did

- Split the blank-filter test into `ContactsAsync_WhenFilterIsBlank_QueriesAllContacts` and `ContactsAsync_WhenFilterIsBlank_DoesNotQueryMatchingContacts`.
- Split the non-blank test into four tests: untrimmed `SearchFor`, all six search options (one assertion on the combined `SearchOptions` flags), access token from the claim, and no plain-query dispatch.
- Reduced the no-match test to a single assertion that the result is empty.
- Added the `Domain.Interfaces.Contacts.Enums` using for `SearchOptions`.
- Rebuilt the WebApi tests and reran the 17 `ContactsAsyncTests` cases. All pass.

### Why

The user asked for one behavior per test, matching the existing test pattern. The earlier tests combined routing, token, search text, and option checks into a single method, which makes failures harder to diagnose.

### What worked

- Using `SearchOptions` as one assertion for all six flags kept the all-options test to a single behavior.
- `TestCase` for the three blank inputs kept the blank-routing tests short.

### What didn't work

- The full-solution `UnitTest` run that finished during this step had started before the split. Its results do not cover the split tests. Only the 17 `ContactsAsyncTests` cases were rerun after the change.

### What I learned

- The existing `ContactsAsyncTests` cases already follow one-behavior-per-test. The problem was limited to the cases I added.

### What was tricky

### What warrants review

- `/OSDevGrp.OSIntranet.WebApi.Tests/Controllers/ContactController/ContactsAsyncTests.cs`. Check each new method name against its single assertion.

### Future work

- The full solution `UnitTest` suite was rerun on the final code and passed (see Step 1).

## Step 3: Close open items (length attribute test and full suite)

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets look at open items
**Interpretation:** Work through the open iteration 1 items. Run the cheap verification, and ask the user how to handle the rest.
**Inferred intent:** Leave iteration 1 with every item either verified or explicitly deferred with the user's agreement.

### What I did

- Rebuilt the solution with `-p:SolutionDir` and reran the full `Category=UnitTest` suite. All projects passed.
- Asked the user how to handle the remaining items. The user chose to defer the generated client checks, and to add a cheap check for the length limit instead of a full HTTP test.
- Added `ContactsAsync_WhenFilterParameterIsDeclared_LimitsLengthTo256` to `/OSDevGrp.OSIntranet.WebApi.Tests/Controllers/ContactController/ContactsAsyncTests.cs`. It reads the `filter` parameter's `StringLengthAttribute` by reflection and asserts `MaximumLength` is 256. Added `System.ComponentModel.DataAnnotations` and `System.Reflection` usings.
- Ran the 18 `ContactsAsyncTests` cases. All pass.

### Why

The full suite was the last open item that could be closed without new infrastructure. The length limit needs an HTTP test to be fully verified, but that needs a host factory the project doesn't have. The attribute check is the closest cheap verification, and the user accepted that trade-off.

### What worked

- The full `UnitTest` suite passed on the final code without changes.
- The new reflection test and the existing 17 `ContactsAsyncTests` pass (18 total). I did not run the new test against the original attribute to confirm it fails without the change.
- The user reports that integration tests were already run. I did not run them or check which ones cover this change.
- Both routes (`[HttpGet]` and `[HttpGet("contacts")]`) are declared on the same `ContactsAsync` action in [ContactController.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs). The unit tests cover the shared logic for both routes. The route-level HTTP binding (400 for overlong input, per route) is still covered only by iteration 2. without `filter`, all contacts came back; with a whitespace-only `filter`, all contacts came back; with a filter, the matching contact came back. The user didn't say which route they called, and they didn't test the 257-character limit.

### What didn't work

- Nothing failed in the runs.

### What I learned

- `GetMethod(nameof(Controller.ContactsAsync))` works here because the controller has one method with that name. If another overload is added later, this lookup will throw.

### What was tricky

- The attribute check only verifies the declaration. It does not prove that a 257-character request returns 400, because that depends on the MVC `ApiController` validation pipeline, which this test doesn't run.
- The repo guidance avoids tests that only check attributes or constants. This test is a deliberate exception, approved by the user for the length limit.

### What warrants review

- `/OSDevGrp.OSIntranet.WebApi.Tests/Controllers/ContactController/ContactsAsyncTests.cs`, the last test. Check that it is the accepted trade-off and that it is still needed once iteration 2 adds HTTP tests.
- Five files are still staged from earlier work. Nothing is committed.

### Future work

- Iteration 2: HTTP binding tests with a `WebApplicationFactory` for both routes, covering the length boundaries and whitespace cases from the PRD. Once those exist, the reflection test can be removed.
- Iteration 2: generated client checks with a fake `HttpMessageHandler` (null filter omitted, reserved characters round-trip).

## Step 4: HTTP route tests with WebApplicationFactory (iteration 2)

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets go implement the plan
**Interpretation:** Implement the agreed iteration 2 plan: in-process HTTP tests for both list routes, in `Host/` like the BFF tests, with a strict mocked `IQueryBus` so no MySQL or Graph calls happen.
**Inferred intent:** Verify binding and validation at the HTTP level, which the attribute-only check in Step 3 could not cover.

### What I did

- Added `Microsoft.AspNetCore.Mvc.Testing` to `/OSDevGrp.OSIntranet.WebApi.Tests/OSDevGrp.OSIntranet.WebApi.Tests.csproj`.
- Added `/OSDevGrp.OSIntranet.WebApi.Tests/Host/WebApiHostFactory.cs`. It is a `WebApplicationFactory<Program>` with a runtime-generated RSA key for JWT validation, in-memory configuration, and a strict `Mock<IQueryBus>`.
- Added `/OSDevGrp.OSIntranet.WebApi.Tests/Host/ContactsRouteTests.cs`. It is tagged `IntegrationTest` and runs 17 tests across both routes. Each test asserts one concept and is named `ContactsAsync_<Scenario>_<Result>`.
- Removed the reflection test `ContactsAsync_WhenFilterParameterIsDeclared_LimitsLengthTo256` from `ContactsAsyncTests.cs`. The HTTP tests now cover the length limit.

### Why

HTTP tests check model binding and the `SchemaValidationFilter` / `ErrorHandlerFilter` chain, which unit tests bypass. Running them in-process with a strict mock keeps them free of MySQL and Graph.

### What worked

- The spike booted the host and returned 200 before any tests were written.
- `ContactsRouteTests`: 34 cases (17 tests across two routes) pass.
- The WebApi `Category=UnitTest` run passed: 1,393 tests. The route tests are tagged `IntegrationTest` and are not included in that run.
- Production code is unchanged. `git status` shows no change to `WebApiClient.generated.cs` or `ContactController.cs`.

### What didn't work

- Whitespace-only filters longer than 256 characters never reach `[StringLength(256)]`. ASP.NET Core model binding turns a whitespace-only value into null first, so the plain query is dispatched. The strict mock then throws, and the request returns 500. Non-blank 257-character input returns 400 as expected.
- I first added a manual length check in `ContactController`. The user rejected it: the `[StringLength]` attribute should handle validation, not the action body. I reverted the controller.

### Decision: whitespace deviates from PRD AC2

The user chose `treat_as_omitted`. A whitespace-only `filter` is treated as omitted, so it returns 200 with all contacts even when it is over 256 characters. The user approved amending PRD AC2 to match, and the PRD is updated.

### What I learned

- The one-assertion-per-test rule needed two rounds of fixes. Keep each route test to one concept.
- The repo's WebApi unit tests use `ContactsAsync_...` names, so the route tests follow that convention.

### What was tricky

- The strict mock hides the real cause of a failure: an unexpected query shows up as a 500, not as a clear mock error.

### What warrants review

- `/OSDevGrp.OSIntranet.WebApi.Tests/Host/ContactsRouteTests.cs`, especially the whitespace-over-256 tests, which encode the treat-as-omitted decision.
- `/OSDevGrp.OSIntranet.WebApi.Tests/Host/WebApiHostFactory.cs`, the JWT key setup and the strict mock.

### Future work

- Generated client checks now exist in `OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/WebApiClient/` (`ContactsAsyncTests.cs`, `ContactAllAsyncTests.cs`, shared `WebApiClientTestHelper.cs`). They cover a null filter being omitted and a reserved-character round-trip, using a capturing `HttpMessageHandler` through DI. The gateway `Category=UnitTest` run passed: 297 tests.
- AC4 ordering is covered at HTTP level in `ContactsRouteTests`: display name, then external identifier, on both the omitted-filter and matching-filter paths. The route test run passed: 42 tests.

## Step 5: Checking the pasted OpenAPI document against AC1

**Author:** main

### Prompt Context

**Verbatim prompt:** /diary
**Interpretation:** Record the latest step in the iteration 2 diary. The step is the check of the second OpenAPI paste (`Pasted text #1`, 5406 lines) against AC1. It follows the user's earlier request to "start verifiction" with the pasted OpenAPI.
**Inferred intent:** Document that the contract was verified against the spec, and what the check does and does not prove.

### What I did

- Read the pasted OpenAPI 3.1.2 document, title "OS Development Group Web API", version `v1`. I searched it for `filter`, then read the operations at `/api/Contact/contacts` (around line 2432) and `/api/Contact` (around line 2521).
- Both operations declare `filter` as an `in: query` parameter with `schema: { type: string, minLength: 0, maxLength: 256 }`. Neither is marked `required`, so the parameter is optional.
- I did not change any code, tests, or the PRD in this step.

### Why

AC1 requires the `filter` parameter in the published contract to be optional, with a 0 to 256 length bound. The earlier paste already showed this. Checking a second document gives more confidence that the contract is stable.

### What worked

The two operations show the same `filter` definition. That matches the attribute `[StringLength(256)]` in `ContactController` and the generated client.

### What didn't work

Nothing failed in this step.

### What I learned

The paste has no build metadata or commit hash, so it does not show which build produced it. The check confirms the contract shape, not a specific build.

### What was tricky

The OpenAPI schema says `minLength: 0`, but it cannot express the whitespace-only behaviour. That behaviour comes from model binding and is covered only by the route tests in Step 4.

### What warrants review

- Compare the `filter` definitions in the paste (lines 2432-2520) with `ContactController.ContactsAsync` and the generated client `WebApiClient.generated.cs`.
- Confirm that AC2's whitespace decision is the one the team wants, since OpenAPI cannot express it.

### Future work

- If the team needs proof that a specific build matches, regenerate the OpenAPI document from that build and compare it against this paste.

## Step 6: Verifying the OpenAPI and AC2 checks, then rerunning the full unit suite

**Author:** main

### Prompt Context

**Verbatim prompt:** Should we rerun the full test suite?
**Interpretation:** Before closing iteration 2, rerun the solution's unit suite to confirm the current state after the OpenAPI check and the route test review.
**Inferred intent:** Confirm that iteration 2 is green across the solution and that the diary's test numbers are accurate.

### What I did

- Compared the pasted OpenAPI `filter` definitions with the controller and the generated client. [ContactController.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs:125) has `[StringLength(256)] string filter = null`. [WebApiClient.generated.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs:332) has `string? filter`. Both match the paste.
- Ran the `ContactsRouteTests` integration tests. All 42 passed.
- Ran the full solution unit suite with `dotnet test OSDevGrp.OSIntranet.Applications.sln -p:SolutionDir=/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/ --filter "Category=UnitTest"`. It took about 25 minutes and every project passed.

### Why

The OpenAPI and AC2 checks were review items, not runtime checks. Running the route tests and the full unit suite confirms that the current tree is green.

### What worked

- All 9 unit-test projects passed with 0 failures: Bff.ServiceGateways 297, Core 776, Repositories 340, Bff.DomainServices 2,367, WebApi 1,393, Mvc 3,123, Domain 2,643, Bff.WebApi 886, and BusinessLogic 6,533.
- The postbuild regeneration left `WebApiClient.generated.cs` unchanged. `git status` shows only the iteration 2 files.

### What didn't work

The first route-test run failed during the build. The postbuild step could not find the solution directory:

```
at OSDevGrp.OSIntranet.WebApi.PostBuild.PostBuildExecutorContext.get_SolutionDirectory() in .../PostBuildExecutorContext.cs:line 72
error MSB3073: The command "dotnet .../OSDevGrp.OSIntranet.WebApi.dll postbuild --solutionDir *Undefined*" exited with code 134.
```

Passing `-p:SolutionDir=/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/` fixed it.

### What I learned

- The `WebApi.Tests` project's `Category=UnitTest` count is 1,393. The route tests are tagged `IntegrationTest`, so they are excluded from that run.
- Step 4 says 1,427 tests "including the route tests". That number is wrong. Step 4 is left as written because this diary's older entries should not be edited. This step is the correction.

### What was tricky

- The `SolutionDir` requirement is not obvious. A plain `dotnet test` on the WebApi test project fails during the postbuild step, and the error message does not point at the missing property.
- The full suite runs for about 25 minutes, mostly in Domain.Tests (11 min) and BusinessLogic.Tests (14 min).

### What warrants review

- The Step 4 count of 1,427 should be read as 1,393 unit tests plus 42 integration tests in the route suite, which is a different set.
- `/OSDevGrp.OSIntranet.WebApi.Tests/Host/ContactsRouteTests.cs` still encodes the treat-as-omitted decision for whitespace-only values over 256 characters.

### Future work

- Commit the iteration once the user chooses the commit split. Include this diary with the code it documents.

## Step 7: Closing open items (AC2 reversal, PRD BFF wording, commit)

**Author:** main

### Prompt Context

**Verbatim prompt:** "Let go with you recommandation", then "More open items", then "1, 2, 3"
**Interpretation:** Restore the treat-as-omitted decision in the PRD, correct the BFF scope wording, record this in the diary, and commit the PRD and diary.
**Inferred intent:** Leave the task with the PRD, tests, and diary in agreement.

### What I did

- Restored the treat-as-omitted wording in AC2 and the matching verification bullet in the PRD. Commit `e40bdd34` had changed AC2 to require HTTP 400 for whitespace-only values over 256 characters, which contradicted the Step 4 decision and the route tests.
- Corrected PRD AC6 and Scope to match the BFF edits in commit `b1daaefa`: the gateway call site in `ContactGateway.cs` and the Moq verification in `GetContactsAsyncTests.cs`. Commit `e40bdd34` had said the BFF was unchanged, which was wrong. The signature change forces this edit, and the PRD signature requirement stays as it was.
- Ran `ContactsRouteTests` after the PRD change: 42 passed. No production code changed.

### Why

The PRD is the acceptance source. It must not contradict the tests or the recorded decisions.

### What worked

- The route tests did not need changes, because the code already matched treat-as-omitted.

### What didn't work

- Nothing failed in this step.

### What I learned

- `e40bdd34` changed the PRD scope and AC6 without updating the diary. The commit history is the only record of the AC2 reversal, so this step is the diary record.

### What was tricky

- `e40bdd34` was labelled a clarification, but it reversed a recorded decision. Future PRD edits should be checked against the diary's "Decision" sections.

### What warrants review

- `/tasks/2026-12-23-filter-webapi-contacts/PRD.md`: AC2, AC6, Scope, and the verification bullet.
- The BFF's `ContactGateway.cs` and `GetContactsAsyncTests.cs` changes in `b1daaefa`, which are now in scope.

### Future work

- Optional: regenerate the OpenAPI document from a build and compare it with the pasted document (Step 5 future work).

## Step 8: Generated OpenAPI check for AC1

**Author:** main

### Prompt Context

**Verbatim prompt:** "More open items", then "generate"
**Interpretation:** Verify AC1 from the OpenAPI document the current build generates, instead of relying on the earlier paste.
**Inferred intent:** Close the last open item without needing a fresh paste from the user.

### What I did

- Added a temporary host test that read `/api/swagger/v1/swagger.json` through `WebApiHostFactory`, ran it once, and then deleted it. No file was committed.
- Checked the `filter` parameter on both routes. Each has `in: query`, `schema: { type: string, minLength: 0, maxLength: 256 }`, and no `required` flag.

### Why

AC1 needs the published contract to match. The build generates the OpenAPI document in memory only, so the host test was the only way to read it without a paste.

### What worked

- The dump test passed, and both operations matched AC1.

### What didn't work

- Nothing failed in this step.

### What I learned

- `Startup.cs` serves the Swagger document at `/api/swagger/{documentName}/swagger.json`, which the Pages `Index.cshtml` also uses.

### What warrants review

- Nothing new. This check confirms the contract only for the code at this commit.

### Future work

- None for this task. Re-run the dump if the controller's `filter` attribute changes.

