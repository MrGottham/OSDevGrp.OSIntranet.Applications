# Diary: BFF contact filter, iteration 2 (HTTP binding and validation)

Expose the optional `filter` query parameter on `GET api/contact` and `GET api/contact/contacts`, validate it at the BFF boundary, and forward the exact decoded value to the gateway. This is iteration 2 of [PRD.md](/tasks/2026-12-28-bff-filter-contacts/PRD.md), building on [iteration 1](./2026-12-28-bff-filter-contacts-gateway-domain.md).

## Step 1: Bind and validate `filter` on the list action

**Author:** main

### Prompt Context

**Verbatim prompt:** "Lets implement the plan"
**Interpretation:** Implement the approved iteration 2 plan: constants, spike, controller change, repeated-parameter rejection, host tests, validation, and diary.
**Inferred intent:** Make the BFF accept and validate the filter over HTTP, with the PRD's exact-value and rejection rules, without a live upstream.

### What I did

- [ValidationValues.cs](/OSDevGrp.OSIntranet.Bff.WebApi/Shared/ValidationValues.cs): added `ContactFilterMinLength = 0` and `ContactFilterMaxLength = 256`.
- [RawQueryStringModelBinder.cs](/OSDevGrp.OSIntranet.Bff.WebApi/ModelBinders/RawQueryStringModelBinder.cs): a model binder that reads the single `filter` query value as sent, so `""` and whitespace are not converted to `null`. A repeated value adds a model error and fails binding.
- [ContactController.cs](/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Contact/ContactController.cs): `ContactsAsync` takes `string? filter` bound by `RawQueryStringModelBinder`, with `[MinLength(ValidationValues.ContactFilterMinLength)]` and `[MaxLength(ValidationValues.ContactFilterMaxLength)]`. The existing `SchemaValidationFilter` returns the 400 before the gateway is called. The value is forwarded to `ContactsRequest` unchanged. `ContactAsync` is untouched.
- [HostAuthentication.cs](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/HostAuthentication.cs): new `withContactsPermission` option (default `true`) so a test can omit the contacts claim.
- [ContactRouteTests.cs](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs): `IntegrationTest` host tests for both aliases. They cover exact forwarding, 256 accepted, 257 and all-whitespace 257 rejected, repeated parameters rejected, rejection responses not echoing values, and a missing contacts claim returning 403. Every rejected case asserts the gateway was never called.
### Why

The PRD requires `?filter=` to reach the gateway as `""`, and an all-whitespace value of 257 characters to be rejected instead of normalized to `null`. The default binder normalizes both to `null`, so the custom binder keeps the raw value and the standard length attributes validate it.

### What worked

- Spike results, measured through the host with a strict gateway mock, against a temporary version of the controller that bound `string? filter` as a query parameter. The spike file was deleted afterwards. Each row is the value the gateway received:

  | Request | Gateway received |
  |---|---|
  | `?filter=` | `null` |
  | `?filter=%20%20` | `null` |
  | `?filter=a&filter=b` | `"a"` (first value) |
  | `?filter=&filter=` | `null` |

- Binding with the default binder did not show the PRD's `""` for `?filter=`, and whitespace was also converted to `null`. The custom binder fixes this, and the host tests confirm `""` and whitespace reach the gateway unchanged.
- Final result: `dotnet test` on `OSDevGrp.OSIntranet.Bff.WebApi.Tests` passed 954 of 954.

### What didn't work

- The first spike run used a bound parameter and showed every list request arriving as `null`. That was expected, since the controller still hardcoded `null`, so it did not yet answer the binding questions.
- The first controller build failed because `StringValues` needed `Microsoft.Extensions.Primitives`.
- Nine existing `ContactsAsync` unit tests threw `NullReferenceException`, because the action now reads `Request`. Fixed by setting `ControllerContext` in the test fixture.

### What I learned

- ASP.NET Core model binding converts `?filter=` and whitespace-only values to `null` for a `string?` query parameter. Attribute-based validation on such a parameter therefore cannot reject a 257-character whitespace value.
- The binder reads `Request.Query` for the field, so it can see repeated values. The default binder silently takes the first value.

### What was tricky

- The validation problem shape has to match the existing 400 response: `errors` keyed by parameter name, with `filter` as the key here. Error text does not echo the supplied value.

### What warrants review

- The `filter` parameter has `[MinLength]`/`[MaxLength]`, but OpenAPI generation may not describe them as min 0 and max 256 for both aliases. Iteration 3 must verify this.
- The PRD's "without calling upstream" requirement is verified by the `receivedFilters` assertions in the host tests.
- Validation commands:
  - `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --filter "FullyQualifiedName~ContactRouteTests"` (49 passing).
  - `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj` (954 passing).

### Future work

- Iteration 3: wire-level test through the real generated client with a recording HTTP handler, and the OpenAPI check for `filter` on both aliases.

## Step 2: Declarative filter validation with a raw query binder

**Author:** main

### Prompt Context

**Verbatim prompt:** "I thought that we added af string? parameter for the filter to [ContactsAsync](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Contact/ContactController.cs#L49) . With MinLengthAttribute and MaxLengthAttirbute. I really don't like the way we are doing the validation inside the method."
**Interpretation:** Replace the in-method checks with a bound `string? filter` parameter that carries `[MinLength]` and `[MaxLength]`. Keep the PRD rules: `?filter=` reaches the gateway as `""`, whitespace is not normalized to `null`, and repeated values are rejected. Later prompts in the same step: "Lets make it internal without unit test" and "We did not following the test pattern having one method testing one thing in [ContactRouteTests.cs](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs)".
**Inferred intent:** Put validation in the action signature, where it is visible and can feed OpenAPI, instead of hiding it in method code. Keep the test suite to one behavior per method.

### What I did

- [ContactController.cs](/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Contact/ContactController.cs): `ContactsAsync` now takes `string? filter = null`, marked `[FromQuery][ModelBinder(typeof(RawQueryStringModelBinder))][MinLength(ValidationValues.ContactFilterMinLength)][MaxLength(ValidationValues.ContactFilterMaxLength)]`. The in-method checks and the `Microsoft.Extensions.Primitives` using are gone.
- [RawQueryStringModelBinder.cs](/OSDevGrp.OSIntranet.Bff.WebApi/ModelBinders/RawQueryStringModelBinder.cs) (new): an `internal sealed` binder. It reads the single `filter` value as sent, so `""` and whitespace stay as they are. A repeated value adds a model error keyed `filter` and fails binding.
- [ContactsAsyncTests.cs](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactController/ContactsAsyncTests.cs): reverted the `DefaultHttpContext` fixture change, since the action no longer reads `Request`.
- [ContactRouteTests.cs](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs): split the multi-case tests so that each method covers one scenario and makes one assertion. The file now has 49 filter tests, up from 33.
- Step 1 of this diary was updated to describe the binder approach.

### Why

The default binder converts `""` and whitespace-only values to `null` for a `string?` parameter. That means `[MaxLength]` never sees a 257-character whitespace value and would let it through. The raw binder keeps the value, so the attributes can validate it. `SchemaValidationFilter` runs `OnActionExecuting`, so the 400 comes back before the action body runs, with the same problem shape as `withbirthdays`.

### What worked

- The full `OSDevGrp.OSIntranet.Bff.WebApi.Tests` project passes, 970 of 970.
- All 49 `ContactRouteTests` pass after the test split. The 33 tests passed after the binder change, before the split.
- Making the binder `internal` required no test changes, since `InternalsVisibleTo` already covers the test assembly.

### What didn't work

- Creating [RawQueryStringModelBinder.cs](/OSDevGrp.OSIntranet.Bff.WebApi/ModelBinders/RawQueryStringModelBinder.cs) failed with `Parent directory /home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi/ModelBinders does not exist. You need to create it before creating the file.` A `mkdir -p` fixed it.

### What I learned

- For a `string?` query parameter, the default binder turns `?filter=` and whitespace into `null`. Attributes such as `[MinLength]` and `[MaxLength]` only run on the bound value, so they cannot reject those inputs by themselves.
- A custom binder on the parameter is enough to keep the value raw. It can also see repeated values, which the default binder hides by taking the first one.

### What was tricky

- The repeated-value check had to move into the binder. Without it, the parameter would silently take the first value.
- The "one method, one thing" rule turned the 8-case and 4-case `TestCase` sets into separate methods. The `ContactsRoute`/`ContactAliasRoute` parameter stays, since it checks the same behavior on both routes.

### What warrants review

- [RawQueryStringModelBinder.cs](/OSDevGrp.OSIntranet.Bff.WebApi/ModelBinders/RawQueryStringModelBinder.cs): confirm that repeated values fail binding and that the 400 is keyed `filter` without echoing the value.
- [ContactRouteTests.cs](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs): run `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --filter "FullyQualifiedName~ContactRouteTests"` (49 passing).
- OpenAPI verified by running the BFF in Development (`ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile --urls http://localhost:5000`) and reading `/openapi/swagger.json`. Both `GET /api/contact` and `GET /api/contact/contacts` show `filter` as an optional query string with `minLength` 0 and `maxLength` 256.
- The code is uncommitted. `ValidationValues.cs` is still staged.

### Future work

- Iteration 3: OpenAPI check for `filter` on both aliases, and a wire-level test through the generated client.

## Step 3: Verifying the OpenAPI contract and wire-level filter forwarding

**Author:** main

### Prompt Context

**Verbatim prompt:** "You should be able to run the application and read the swagger contract"
**Interpretation:** Run the BFF locally in Development, read the generated OpenAPI document, and check the `filter` parameter on both contact aliases. Then add the wire-level test that was still open: send the filter through the generated client and inspect the request.
**Inferred intent:** Close the remaining iteration 2 acceptance gaps with evidence from a running app and from the HTTP request, not from reading the code.

### What I did

- Built [OSDevGrp.OSIntranet.Bff.WebApi.csproj](/OSDevGrp.OSIntranet.Bff.WebApi/OSDevGrp.OSIntranet.Bff.WebApi.csproj) and ran it with `ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile --urls http://localhost:5000`. `ProgramHelper.GetOpenApiDocumentUrl` only maps the document in Development, at `/openapi/swagger.json`. My first request used `/openapi/` and returned 404.
- Read `/openapi/swagger.json`. Both `GET /api/contact` and `GET /api/contact/contacts` list `filter` as an optional query parameter of type string, with `minLength` 0 and `maxLength` 256.
- Added two `UnitTest` cases to [ContactsAsyncTests.cs](/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/WebApiClient/ContactsAsyncTests.cs): one sends `""` and one sends `"   "`. Each checks the parsed `filter` query value. The file already had a null case and a reserved-characters case.
- Stopped the server and removed the temp file.

### Why

The TODO criteria say the filter must be forwarded even when null, empty, or whitespace. The OpenAPI check confirms the BFF contract. The generated client writes `filter` only when the value is non-null (`WebApiClient.generated.cs`, line 3803), so `""` and whitespace should reach the wire. The existing tests did not cover those two cases.

### What worked

- The OpenAPI document matched the PRD on both aliases with no code change.
- `dotnet test OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.csproj --filter "FullyQualifiedName~WebApiClient.ContactsAsyncTests&Category=UnitTest"` passed 4 of 4 (the two existing tests and the two new ones).

### What didn't work

- The first `curl` to `http://localhost:5000/openapi/` returned 404. The document name is `swagger`, not empty. `ProgramHelper.GetOpenApiDocumentName` returns `"swagger"`.

### What I learned

- The BFF's OpenAPI document is only available in Development. `ProgramHelper.GetOpenApiDocumentUrl` returns null otherwise.
- The generated client is the only wire path for the upstream call. Its `null` check means only `null` removes the `filter` parameter.

### What was tricky

- The new tests need to tell `filter=` apart from an absent key. `HttpUtility.ParseQueryString(...)["filter"]` returns `""` for `filter=` and `null` when the key is missing, so the assertion checks the value.

### What warrants review

- [ContactsAsyncTests.cs](/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/WebApiClient/ContactsAsyncTests.cs): the two new methods. They are regression guards, since the generated client already behaves this way.
- Run `dotnet test OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.csproj --filter "FullyQualifiedName~WebApiClient.ContactsAsyncTests&Category=UnitTest"`.

### Future work

- Commit iteration 2 (not done; wait for the user's instruction). The commit should include the diary, the TODO fix, and the test additions.
