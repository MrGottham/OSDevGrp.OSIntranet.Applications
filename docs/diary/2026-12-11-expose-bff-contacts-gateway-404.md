# Diary: Expose BFF contacts, gateway and 404 contract

This entry covers the first slice of the `expose-bff-contacts` PRD: a BFF contact gateway, and a 404 contract that turns an upstream not-found into a typed BFF error. No query features or HTTP endpoints are exposed yet.

## Step 1: Add the contact gateway and the 404 error contract

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets go implement the plan
**Interpretation:** Implement the agreed plan. Declare the upstream 404 in the Web API, add `ServiceGatewayNotFoundException`, map every gateway's upstream 404 to it, add `IContactGateway`/`ContactGateway`, forward the token for `/api/contact`, and map the exception to a 404 ProblemDetails.
**Inferred intent:** Give later iterations a tested gateway and a stable not-found contract, without exposing new endpoints yet.

### What I did

- Added `[ProducesResponseType(StatusCodes.Status404NotFound)]` to `ContactAsync` in [ContactController.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs). The build regenerated [WebApiClient.generated.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs) with the 404 branch.
- Added [ServiceGatewayNotFoundException.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces/Exceptions/ServiceGatewayNotFoundException.cs).
- Added a 404 branch to [WebApiClientExceptionExtensions.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways/Extensions/WebApiClientExceptionExtensions.cs). Both the generic and the non-generic `WebApiClientException` paths go through it.
- Added [IContactGateway.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces/IContactGateway.cs) and [ContactGateway.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways/ContactGateway.cs). DI picks the gateway up through the assembly scan.
- Added the `/api/contact` branch to [WebApiClientSecurityHandler.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways/Handlers/WebApiClientSecurityHandler.cs), so the bearer token is forwarded.
- Added a 404 entry to [ProblemDetailsFactory.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi/Filters/ErrorHandling/ProblemDetailsFactory.cs). It returns "Not Found" with a fixed detail, so no upstream text reaches the client.
- Updated the PRD. AC4 and the Risks section now say that every upstream 404 becomes `ServiceGatewayNotFoundException`.

### Why

The PRD needs a not-found result that the BFF can map. Before this change, an upstream 404 on the accounting, common, or security gateways became `NotSupportedException`. The user chose a global mapping, so the change applies to all gateways.

### What worked

- The full solution builds with 0 errors.
- `Category=UnitTest` passes: ServiceGateways 275/275, Bff.WebApi 754/754.
- The contact gateway tests cover all three methods: argument forwarding, the return value, and BadRequest for both exception types. The integration tests were subsequently removed because live Microsoft Graph tests are out of scope.
- The 404 mapping is tested once, in `ToServiceGatewayExceptionTests`, along with the BadRequest and Unauthorized mappings. The gateway tests do not repeat the 404 case. Also one ProblemDetails test.

### What didn't work

- The first contact test used AutoFixture to create `ContactModel`, and it failed on `DateOnly`. Registering a `DateOnly` factory in `SetUp` fixed it. Using `new ContactModel()` does not compile, because the generated constructor requires arguments.

### What I learned

- An upstream `NotFound()` with no body makes NSwag throw an untyped `WebApiClientException`. The `StatusCode` check handles it, so the typed catch is not needed.
- The regenerated client changes some doc comments from "OK" to "Success". That is a side effect of the generator and not a contract change.

### What warrants review

- The global 404 mapping changes behavior for accounting, common, and security. Callers that caught `NotSupportedException` for upstream 404s will now get `ServiceGatewayNotFoundException`. Check for callers.
- `WebApiClientSecurityHandler` has no unit test for the `/api/contact` token forwarding. No handler test infrastructure exists yet.
- `GetUpcomingBirthdays` has no `Async` suffix. The PRD names it that way, while the rest of the codebase uses `Async`.

### Future work

- Iteration 2: query features on top of `IContactGateway`, with a fake gateway.
- Iteration 3: the HTTP surface, including `application/problem+json` in the BFF OpenAPI.

## Step 2: Consolidate the 404 tests and complete the contact gateway tests

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets redesign [GetContactAsync_WhenWebApiClientThrowsGenericWebApiClientExceptionWithProblemDetailsAndNotFound_ThrowsServiceGatewayNotFoundException](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/ContactGateway/GetContactAsyncTests.cs#L85) so moving this to [ToServiceGatewayExceptionTests](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/Extensions/WebApiClientExceptionExtensions/ToServiceGatewayExceptionTests.cs#L12) where we will have 2 tests testing 404 one without the problemdetails and one with
**Interpretation:** The 404 ProblemDetails test belongs with the shared mapping tests, not with the contact gateway. After the move, `ToServiceGatewayExceptionTests` has one 404 test for the non-generic `WebApiClientException` and one for `WebApiClientException<ProblemDetails>`.
**Inferred intent:** Keep 404 mapping coverage in one place, and avoid per-gateway repetition.

### What I did

- Added `ToServiceGatewayException_WithGenericWebApiClientExceptionWithProblemDetailsWhereStatusCodeEqualToNotFound_ReturnsServiceGatewayNotFoundException` to [ToServiceGatewayExceptionTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/Extensions/WebApiClientExceptionExtensions/ToServiceGatewayExceptionTests.cs), next to the existing non-generic 404 tests. It calls `ToServiceGatewayException()` directly on the `ProblemDetails` exception.
- Removed the gateway-level `GetContactAsync_WhenWebApiClientThrowsGenericWebApiClientExceptionWithProblemDetailsAndNotFound_ThrowsServiceGatewayNotFoundException` from [GetContactAsyncTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/ContactGateway/GetContactAsyncTests.cs).
- Built the solution and ran `Category=UnitTest` on the ServiceGateways tests.

### Why

Step 1 put a 404 test in each gateway. After the user reviewed them, the gateway tests were only checking that the shared mapping was wired up, so the 404 cases were removed from the accounting, common, and security gateways. The ProblemDetails variant was the last gateway-level 404 test. The shared file is where the mapping logic lives, so the test belongs there.

### What worked

- The solution builds with 0 errors.
- ServiceGateways unit tests pass 284 of 284. The total is unchanged from before the move: the shared file gained one test and the gateway file lost one.

### What didn't work

- The first insert into `ToServiceGatewayExceptionTests.cs` failed because the anchor text was not unique. The tool reported: `Ambiguous match for old_str in .../ToServiceGatewayExceptionTests.cs: pattern starting with "        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));" matched at lines 217-222, 431-436, 646-651. No changes made; try again with a more specific old_str.` The retry used the 404 test method name as the anchor, which matched once.

### What I learned

- The generated client throws `WebApiClientException<ProblemDetails>` for a 404. There is no typed overload for `ProblemDetails`, so the mapping goes through the non-generic path. A direct test on the `ProblemDetails` exception covers that path without a gateway.

### What was tricky

- The shared test file has several copies of the same `InnerException` assertion, so edits need a method-name anchor.

### What warrants review

- Check that [ToServiceGatewayExceptionTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/Extensions/WebApiClientExceptionExtensions/ToServiceGatewayExceptionTests.cs) has exactly two 404 tests, one per exception type.
- `Bff.WebApi.Tests` has not been run since the gateway test changes. Run it before merging.

### Future work

- Decide whether a 200 response with a null body should map to something other than `NotSupportedException`. The generated client throws `"Response was null which was not expected."` for that case.
- Decide whether to rename `GetUpcomingBirthdays` to `GetUpcomingBirthdaysAsync`, to match the rest of the codebase.
