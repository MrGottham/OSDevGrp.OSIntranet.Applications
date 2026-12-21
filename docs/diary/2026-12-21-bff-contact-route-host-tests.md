# Diary: Route-level HTTP tests for BFF contact endpoints

Add a host-level test for the BFF contact routes, closing the route-level gap left by the `expose-bff-contacts` and `handle-upstream-forbidden` PRDs (AC3/AC4). The change is test-only, with no production code changes.

## Step 1: Add a WebApplicationFactory host and initial contact route tests

**Author:** main

### Prompt Context

**Verbatim prompt:** Please start
**Interpretation:** Start iteration 1 from the `suggest-next-iteration` proposal: a route-level HTTP test host for Bff.WebApi.
**Inferred intent:** Prove that upstream 403 and 404 responses and `withinDays` validation work end to end through the real pipeline, not only through unit tests of the gateway and feature.

### What I did

Added `Microsoft.AspNetCore.Mvc.Testing` 11.0.1 to `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj`, matching the Mvc tests project.

Created `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/BffWebApiHostFactory.cs`, a `WebApplicationFactory<Program>` subclass. It:
- Replaces `IContactGateway` with a Moq mock exposed as `ContactGatewayMock`.
- Replaces `ITokenStorage` with a mock returning an unsigned JWT that carries the Microsoft token claim, so the domain permission check passes.
- Builds a valid `Schemes.Internal` cookie with `TicketDataFormat.Protect`, using the claims the `Policies.Contact` policy requires.

Created `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs` with three `IntegrationTest` tests covering a gateway 403 on `GET api/contact/{id}`, a gateway 404 on the same route, and `withinDays=366` on `GET api/contact/withbirthdays`.

### Why

The earlier host spike was reverted, and the existing tests only cover controllers and gateways in isolation. This test runs the real pipeline: cookie auth, the policy, the controller, the query feature, and the error filter.

### What worked

The host factory and first three tests built and passed on the first run after the fixes below. The full `Category=UnitTest` run of the Bff.WebApi.Tests project passed, 880 of 880.

### What didn't work

The first build failed with three compile errors:
- `ConfigureTestServices` needs `Microsoft.AspNetCore.TestHost`, which was not referenced.
- `RemoveAll` needs `Microsoft.Extensions.DependencyInjection.Extensions`, which was not imported.
- `ClaimTypes` is ambiguous between the BFF `Security` namespace and `System.Security.Claims`.

Each was fixed with a using or a fully qualified name.

### What I learned

The host starts only with local configuration (OpenID Connect, CORS, and trusted domains from user secrets), so the tests are tagged `IntegrationTest` and not `UnitTest`. The cookie ticket is produced with the same `TicketDataFormat` the app uses, so it validates without a real login. `Program` is reachable from the test assembly through `InternalsVisibleTo`, so no `partial class Program` declaration was needed.

### What was tricky

The cookie has `SecurePolicy = Always`, so the test client must use an `https://` base address, and the cookie has to be sent through a manual `Cookie` header. Without the HTTPS base address the cookie is not sent and the requests come back unauthenticated.

### What warrants review

Check that `BffWebApiHostFactory` replaces only the gateway and token storage, and that the cookie claims match `Policies.Contact` in `/OSDevGrp.OSIntranet.Bff.WebApi/Program.cs`. Check that the 403 detail string matches `ProblemDetailsFactory.cs`.

### Future work

Cover the happy-path 200 response for `GET api/contact/{id}` and `withbirthdays`. Once CI is confirmed, confirm the new tests are picked up by the CI test filter.

## Step 2: Fix follow-up caveats (diary date, solution build, CI check)

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets fix those
**Interpretation:** Fix the caveats raised about the first step: the diary date, the unverified solution build, and the unverified CI test filters.
**Inferred intent:** Leave the iteration in a state that can be reviewed and trusted without follow-up questions.

### What I did

Renamed the diary from `2026-12-22-bff-contact-route-host-tests.md` to `2026-12-21-bff-contact-route-host-tests.md` to match the date work started. Ran `dotnet build OSDevGrp.OSIntranet.Applications.sln`, which succeeded with 0 errors. Checked `/.github/workflows/`, which exists but is empty and untracked.

### Why

The diary date was wrong, the earlier claim covered only the test project build, and the earlier claim about CI workflows was not verified.

### What worked

The full solution build succeeded, and `AGENTS.md` documents `--filter "Category=UnitTest"` as the service-independent run, which is what was checked.

### What didn't work

Earlier I had said there were no `.github` workflows. That was wrong: `/.github/workflows/` exists but is empty, so the CI test filter cannot be confirmed from the repository.

### What I learned

The repository has no CI workflow files to inspect, so any CI test filter would be configured outside the repo.

### What was tricky

The mismatch between the empty workflows directory and the earlier claim was easy to miss. The directory exists in the working tree but holds no files.

### What warrants review

Confirm the CI setup outside the repo runs `--filter "Category=UnitTest"` or includes `IntegrationTest` tests as intended.

### Future work

Once the CI configuration is known, record its test filter in the repository's documentation.

## Step 3: Split route tests to one assertion per test

**Author:** main

### Prompt Context

**Verbatim prompt:** The tests does not following our pattern by testing only one thing at each method
**Interpretation:** Rewrite the route tests so each test makes exactly one assertion, following the `<Method>_When<Condition>_Assert<Thing>` naming used in `ContactAsyncTests.cs`.
**Inferred intent:** Match the repository's test convention so failures point to a single behavior.

### What I did

Replaced `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs` with nine single-assertion tests. Each test is named `<Method>_When<Condition>_Assert<Thing>` and carries its own `[Category("IntegrationTest")]`. The file has two helpers: `GetContactWhenGatewayThrowsAsync` and `GetAsync`. Removed duplicate `using` lines from `BffWebApiHostFactory.cs` that the build warned about.

The nine tests cover:
- Gateway 403 on `GET api/contact/{id}`: status is Forbidden, content type is `application/problem+json`, the fixed detail is present, the upstream message is not leaked, and the gateway was called once.
- Gateway 404 on `GET api/contact/{id}`: status is NotFound and content type is `application/problem+json`.
- `GET api/contact/withbirthdays?withinDays=366`: status is BadRequest, and the gateway is never called.

### Why

The repository convention is one assertion per test, and the first version made several assertions in one method.

### What worked

The rewritten file compiled on the first build. `dotnet test --filter "FullyQualifiedName~ContactRouteTests"` passed 9 of 9. The `Category=UnitTest` run of the project passed 880 of 880.

### What didn't work

An earlier edit to the test file was applied to a file that did not match the expected content. I removed the file and rewrote it in full rather than patching it.

### What I learned

Putting `[Category]` on the class is not the repository convention. `ContactAsyncTests.cs` puts `[Category]` on each method, so the route tests do the same.

### What was tricky

The gateway-called-once check is needed on the 403 path so that a 403 from the permission check cannot pass for the upstream 403.

### What warrants review

Check that each test asserts exactly one thing. Check that the 403 detail string matches `ProblemDetailsFactory.cs`.

### Future work

The happy-path 200 response is still not covered.

## Step 4: Add the happy-path contact route tests and rebuild the solution

**Author:** main

### Prompt Context

**Verbatim prompt:** Should we rebuild the solution just to make sure and implement the happy path
**Interpretation:** Rebuild the full solution to confirm the state, then cover the 200 response for `GET api/contact/{id}`, the open item from Step 1.
**Inferred intent:** Close the one coverage gap left in the iteration and confirm the solution still builds.

### What I did

Ran `dotnet build OSDevGrp.OSIntranet.Applications.sln`, which succeeded with 0 errors. Added three single-assertion tests to `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs`: status is OK, content type is `application/json`, and `externalIdentifier` is present in the body. They share a `GetContactWhenGatewayReturnsAsync` helper and a `CreateValidContactModel` helper.

### Why

The happy path is the only response shape the route tests did not cover, and a rebuild confirms the test changes compile against the current solution.

### What worked

The solution builds with 0 errors. The route tests pass 12 of 12, and the `Category=UnitTest` run passes 880 of 880.

### What didn't work

The first run of the happy-path tests failed. The status was `BadRequest` and the content type was `application/problem+json`. The problem body was: `"Multiple values does not satisfy the specified requirements"`, listing `PrimaryPhone`, `SecondaryPhone`, `HomePhone`, `MobilePhone` (maximum length 32 and a digits-only pattern) and `MailAddress` (email pattern). AutoFixture produces random strings, so the BFF's response validation rejected the contact.

### What I learned

The BFF validates the outgoing `ContactResponseDto`, not only the request, so a 200 test needs contact data that satisfies those patterns. `ContactModel` is constructed through its constructor, so the helper sets the phone and mail fields explicitly and takes the remaining fields from the fixture.

### What was tricky

The response failure looked like a routing or auth problem at first. Only the response body showed the real cause. Printing the body with a temporary `TestContext.Progress` line found it, and that line was removed afterwards.

### What warrants review

Check that `CreateValidContactModel` in `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs` matches the `ContactModel` constructor, and that the phone and mail values satisfy the patterns in the response DTO's validation attributes.

### Future work

`GET api/contact/withbirthdays` still has no 200 test. It needs upcoming-birthday data that passes the same response validation.

## Step 5: Use a private fixture and the shared contact builder

**Author:** main

### Prompt Context

**Verbatim prompt:** Other tests use AutoFixture as a private variable and uses extention metodes for building a contact
**Interpretation:** Match the convention used by the other test classes: a private `Fixture` field created in setup, and the shared `CreateContactModel` extension instead of a local helper.
**Inferred intent:** Remove the duplicated contact-building helper from the route tests, and make the shared test data valid for response validation so every test can use it.

### What I did

Added a `_fixture` field to `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs`, created in `SetUp`. The three happy-path tests now call `_fixture.CreateContactModel()`, and the local `CreateValidContactModel` helper is removed.

Changed the shared builder `CreateContactModel` in `/OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData/FixtureExtensions.cs`. Phone fields are now `+45` followed by digits from the fixture, and `mailAddress` is now `<fixture string>@example.com`. Previously they were random strings, which the BFF's response validation rejects.

### Why

The helper duplicated the builder and did not follow the repository pattern. The shared builder had to produce valid phone and mail values anyway, because the 200 tests depend on the response DTO validation.

### What worked

The route tests pass 12 of 12. The `Category=UnitTest` run of the Bff.WebApi.Tests project passes 880 of 880, so the builder change did not break the tests that compare contact objects.

### What didn't work

My first edit to `ContactRouteTests.cs` left the old helper in place. A grep ran before the edit took effect, and I trusted it at first. Viewing the file showed the helper was gone and only the three call sites needed changing.

### What I learned

The shared `CreateContactModel` is an extension on `Fixture`, so the route tests can call it directly through `_fixture`. The `TestData` project is already imported in the route tests, so no extra using is needed.

### What was tricky

Changing shared test data affects every test that uses the builder. The shared builder is used by other test classes, so the full `UnitTest` run was needed to confirm no other test depended on the old random strings.

### What warrants review

Check the phone and mail values in `CreateContactModel` against the patterns in `ContactResponseDto`, and confirm no other test relied on the previous string shape. The 200 tests in `ContactRouteTests.cs` now show the expected status, content type, and `externalIdentifier`.

### Future work

The `withbirthdays` 200 test is still missing. It needs upcoming-birthday data that passes the same response validation. Confirm the CI test filter once the CI configuration is known.

## Step 6: Stop the iteration and accept the risk

**Author:** main

### Prompt Context

**Verbatim prompt:** Still unsure what value we get. We don't have those tests for accounting, home, security ect

**Interpretation:** The route-level host tests cover only the contact controller. The other BFF controllers (`AccountingController`, `HomeController`, `SecurityController`) have no equivalent tests, so the value of this iteration is unclear.

**Inferred intent:** Stop this iteration rather than extend it across the BFF, and drop the changes.

**Verbatim prompt:** I think we shop stop and remove the changes. Write a diary saying we accept this risk

**Interpretation:** Stop the iteration, revert its code and test changes, and record in the diary that the team accepts the lack of route-level HTTP coverage for the BFF.

**Inferred intent:** Leave the repository with no test-infrastructure changes from this iteration, and keep a clear record of the decision.

### What I did

Reverted the code and test changes from this iteration. `OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/BffWebApiHostFactory.cs` and `OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs` were removed from the index and the working tree. `OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData/FixtureExtensions.cs` and `OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj` were restored to their committed state, which removes the `Microsoft.AspNetCore.Mvc.Testing` reference. This diary file is kept as the record of the decision.

### Why

The route tests cover one controller out of four. Extending them would mean the same work for `AccountingController`, `HomeController`, and `SecurityController`, and the team decided that cost was not justified for now.

### What worked

The test project builds with 0 errors after the revert, so the repository is back to its prior state apart from this diary.

### What didn't work

Nothing failed in this step. Earlier in the session, `git status` showed the iteration's files staged, and I had to revert both the index and the working tree.

### What I learned

The shared `CreateContactModel` builder was changed to satisfy response validation for the 200 tests. Reverting it removes that change. Any future route test will have to fix the same validation issue, so the finding is recorded here.

### What was tricky

The revert had to cover staged and unstaged changes, and the diary had to stay in place even though it was staged too.

### What warrants review

Confirm that the BFF's HTTP routes, including the 403 and 404 mapping and the `withinDays` validation, are accepted as untested at the route level. The gap is that the only check is unit tests of the controllers, gateways, and features.

### Future work

None planned. If the team later wants route-level coverage, the lessons here apply: the BFF validates `ContactResponseDto` on output, so test data must satisfy the phone and mail patterns, and the test client must use an `https://` base address because the auth cookie is secure.

**Risk accepted:** The BFF has no route-level HTTP tests for any controller. Authentication wiring, policy checks, and error mapping are covered only by unit tests. The team accepts this risk for now.
