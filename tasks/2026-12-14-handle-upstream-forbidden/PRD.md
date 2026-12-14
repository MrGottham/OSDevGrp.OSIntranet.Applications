# PRD: Handle upstream 403 Forbidden responses

## Problem

When the main Web API returns `403 Forbidden`, the generated client preserves the status, but the BFF's shared gateway exception conversion throws `NotSupportedException`. The BFF then returns `500 Internal Server Error`, making a permission denial look like an outage. Contacts are one example; the same conversion is used by the accounting, common, and security gateways.

## Relevant Codebase

- The [upstream contact controller](../../OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs) applies contact authorization policies. The external-provider policy requires both contacts access and a Microsoft-token claim; the action separately returns 401 when the token is missing, malformed, or expired.
- The upstream [authorization response filter](../../OSDevGrp.OSIntranet.WebApi/Filters/OperationAuthorizeFilterDescriptor.cs) already adds a 403 response to applicable OpenAPI operations. The [generated client](../../OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs) already throws a `WebApiClientException` with status 403 for both list routes, detail, and upcoming birthdays. The [contact gateway](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/ContactGateway.cs) already delegates client exceptions to the shared conversion.
- The [shared exception conversion](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/Extensions/WebApiClientExceptionExtensions.cs) handles 400, 401, 404, and 5xx, but not 403. The [404 exception](../../OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces/Exceptions/ServiceGatewayNotFoundException.cs) is the precedent for a typed gateway exception.
- The BFF [ProblemDetails factory](../../OSDevGrp.OSIntranet.Bff.WebApi/Filters/ErrorHandling/ProblemDetailsFactory.cs) maps known gateway exceptions to responses, and the [error handler](../../OSDevGrp.OSIntranet.Bff.WebApi/Filters/ErrorHandling/ErrorHandlerFilter.cs) emits `application/problem+json`.

## Goal

Return a safe `403 Forbidden` when an upstream Web API 403 reaches the BFF's gateway exception handler. Callers must be able to distinguish permission denial from a 401 authentication failure and a 500 server error. Follow the existing shared 404 pattern; do not add per-gateway handling.

## Acceptance Criteria

1. Add `ServiceGatewayForbiddenException` to the gateway contracts, following `ServiceGatewayNotFoundException`, with constructors for a message alone and a message with an inner exception.
2. The shared `ToServiceGatewayException` conversion maps status 403 to `ServiceGatewayForbiddenException` through all three existing overloads: `WebApiClientException`, `WebApiClientException<ErrorModel>`, and `WebApiClientException<ErrorResponseModel>`. The exception uses the fixed message `You are not permitted to perform the requested operation.` and retains the original client exception instance as its inner exception. Existing mappings for 400, 401, 404, and 5xx, and behavior for other unsupported statuses, remain unchanged.
3. The BFF returns HTTP 403 with `application/problem+json`. The body has `status: 403`, `title: "Forbidden"`, `detail: "You are not permitted to perform the requested operation."`, and `instance` set to the encoded BFF request URL, not the upstream URL. Neither the gateway exception's message nor the inner exception's message, body, headers, or tokens may leak into the response.
4. Verify that upstream OpenAPI declares 403 on `GET /api/contact`, `GET /api/contact/contacts`, `GET /api/contact/{externalIdentifier}`, and `GET /api/contact/withbirthdays`. Verify that `ContactAllAsync`, `ContactsAsync`, `ContactAsync`, and `WithbirthdaysAsync` throw `WebApiClientException` with `StatusCode == 403` when their HTTP transport returns 403. This is a verification step, not a request for new upstream metadata or regeneration.
5. Test the new mapping through each overload with distinct upstream messages or payloads and assert the exception type, fixed message, and inner exception identity. Replace the old 403 cases in the unsupported-status tests and keep the remaining cases. Test the factory with a forbidden exception carrying a different message, and verify the error filter returns HTTP 403 and `application/problem+json` with the safe ProblemDetails body. No test requires a live Microsoft Graph token or external service.

### Contact OpenAPI follow-up

When the [contacts PRD](../2026-12-11-expose-bff-contacts/PRD.md) delivers the four BFF GET routes listed above, their BFF OpenAPI entries must declare a gateway-originated 403 response with a `ProblemDetails` schema and `application/problem+json`. Verify the generated BFF document, not only the controller attributes. This requirement belongs with the contact endpoints and does not block delivery of the shared 403 fix.

## Scope

### In scope

- Shared handling of 403 responses received from the upstream Web API, for all BFF service gateways.
- BFF error translation and verification of the gateway-originated response contract.
- Verification of the existing upstream OpenAPI and generated-client 403 behavior.

### Out of scope

- Changes to the main Web API's authorization policies, runtime behavior, or OpenAPI contract. Do not hand-edit or regenerate the client for this fix.
- Changes to 403 responses generated by the BFF's own authorization middleware; those responses can take a different path from gateway exceptions.
- Creating the BFF contact endpoints or their OpenAPI metadata, changing React, and live Microsoft Graph integration tests.

## Dependencies and Risks

- The checkout already contains the shared 404 mapping and the contact gateway. The shared 403 fix does not require the BFF contact controller.
- Shared translation intentionally changes behavior for all gateway callers: an upstream 403 becomes `ServiceGatewayForbiddenException` rather than `NotSupportedException`. Check callers and regression tests for assumptions about the former behavior.
- Translate the status actually returned by upstream. If authorization rejects the request before the contact action runs, its 403 is preserved. If the action runs and returns 401 for a missing or invalid Microsoft token, the existing 401 mapping still applies.

## Delivery

- Verify the upstream contract as specified in AC4 and run the focused service-gateway and BFF Web API unit tests from AC5.
- Build the solution with `dotnet build OSDevGrp.OSIntranet.Applications.sln` and run service-independent tests with `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"`.

## Open Questions

None.
