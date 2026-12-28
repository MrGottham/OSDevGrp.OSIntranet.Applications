# Diary: BFF contact filter, iteration 1 (gateway and domain)

Forward an optional `filter` from the BFF contact-list request through the domain layer to the existing generated upstream client overload. This is iteration 1 of [PRD.md](/tasks/2026-12-28-bff-filter-contacts/PRD.md). The HTTP contract is unchanged in this slice: the controller passes `null` until iteration 2 binds and validates the query parameter.

## Step 1: Thread filter through gateway, request, and feature

**Author:** main

### Prompt Context

**Verbatim prompt:** "lets go implement"
**Interpretation:** Implement the approved iteration 1 plan: gateway, request, feature, controller call site, and unit tests, then validate.
**Inferred intent:** Get the gateway and domain plumbing merged so iteration 2 can add HTTP binding on top without touching the upstream call path.

### What I did

- [IContactGateway.cs](/OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces/IContactGateway.cs): changed `GetContactsAsync` to `(string? filter, CancellationToken cancellationToken = default)`. The parameter has no default, so every caller must pass it explicitly.
- [ContactGateway.cs](/OSDevGrp.OSIntranet.Bff.ServiceGateways/ContactGateway.cs): forwards `filter` unchanged to `WebApiClient.ContactsAsync(filter, ApiVersions.Version1_0, cancellationToken)` instead of `null`. The exception mapping is untouched.
- [ContactsRequest.cs](/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/Contacts/ContactsRequest.cs): added a `string? filter` constructor parameter and a `Filter` property.
- [ContactsFeature.cs](/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/Contacts/ContactsFeature.cs): calls `GetContactsAsync(request.Filter, cancellationToken)`.
- [ContactController.cs](/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Contact/ContactController.cs): passes `null` for the new constructor argument. The action signature is unchanged.
- [ContactFeatureTestBase.cs](/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/ContactFeatureTestBase.cs): `CreateContactsRequest` takes an optional `filter` (default `null`).
- [ExecuteAsyncTests.cs](/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/Contacts/ContactsFeature/ExecuteAsyncTests.cs): updated the existing verify and setup for the new signature. Added a `[TestCase]` test covering `null`, `""`, `"   "`, and `" Jane&Doe=1+2 #%? "`, asserting the gateway receives the value unchanged.
- [GetContactsAsyncTests.cs](/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/ContactGateway/GetContactsAsyncTests.cs): updated existing calls to pass `null` explicitly. Added a `[TestCase]` test with the same four value shapes, asserting the client receives the exact filter, `ApiVersions.Version1_0`, and a cancellation token.

Every new or changed test has `[Category("UnitTest")]`.

The generated client at [WebApiClient.generated.cs](/OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs) was not modified.

### Why

The PRD requires the gateway to forward the exact value to the existing `ContactsAsync(string? filter, ...)` overload. Keeping the controller on `null` means this slice can merge without changing production behavior, while the domain and gateway seams are in place for iteration 2.

### What worked

- The change compiled on the first build with zero warnings.
- Test counts rose by exactly the new cases: DomainServices.Tests went from 222 to 226 (four new feature cases) and ServiceGateways.Tests from 29 to 33 (four new gateway cases).
- WebApi.Tests passed 136 tests against the new production code, so the controller call site and unchanged action signature are consistent.

### What didn't work

- The first two gateway-test edits failed with `No match found: old_str not found in .../GetContactsAsyncTests.cs`. Cause: my `old_str` dropped the underscore in the method name (`GetContactsAsyncWhenWebApiClientThrows...` instead of `GetContactsAsync_WhenWebApiClientThrows...`). Retrying with the exact name succeeded. No file was corrupted.
- The first test run used `--no-build` and reported `No test matches the given testcase filter FullyQualifiedName~WithFilter`. Cause: `OSDevGrp.OSIntranet.Bff.WebApi.Tests` does not reference the gateway or domain test projects, so building that project did not rebuild them. The earlier passing counts (222 and 29) came from stale binaries. After running `dotnet build` on each test project and then `dotnet test --no-build`, the counts became 226 and 33.

### What I learned

- `dotnet build` on one test project does not rebuild sibling test projects that are not referenced by it. Build each affected test project before using `--no-build`.
- The generated client already exposes `ContactsAsync(string? filter, string api_version, CancellationToken)` with a required `filter` argument. The client omits the query parameter for `null`, so the gateway can pass the value through without any mapping.

### What was tricky

- The `ContactsRequest` filter is `null` in production until iteration 2, so the feature test cases that pass `""` or whitespace exercise a path that no HTTP request reaches yet. They guard the forwarding contract rather than current behavior.
- The git index already showed `IContactGateway.cs` and `ContactGateway.cs` as staged (`M ` in the first column) when I checked `git status`. I did not run `git add`. The other changed files were unstaged. This should be checked before any commit.

### What warrants review

- Interface change: `IContactGateway.GetContactsAsync` now requires a `filter` argument, so any future caller or mock must pass it. The only callers are the feature and the gateway tests in this repo.
- The controller passes `null` explicitly. Iteration 2 replaces that with the bound query value.
- Validation commands:
  - `dotnet build` on `OSDevGrp.OSIntranet.Bff.DomainServices.Tests`, `OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests`, and `OSDevGrp.OSIntranet.Bff.WebApi.Tests`.
  - `dotnet test <project>.csproj --no-build --filter "FullyQualifiedName~Contact&Category=UnitTest"` for the first two projects, which returned 226 and 33 passing. For WebApi.Tests, the same filter returned 136 passing.

### Future work

- Iteration 2: bind `filter` on `ContactsAsync` with the 256-character limit, reject repeated parameters, and replace the controller's `null` with the bound value. The ASP.NET Core empty-string-to-null conversion will need a spike, since the PRD requires `?filter=` to bind as `""`.
- Iteration 3: wire-level test through the real client with a recording handler, plus the OpenAPI check.
