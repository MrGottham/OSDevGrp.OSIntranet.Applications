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
