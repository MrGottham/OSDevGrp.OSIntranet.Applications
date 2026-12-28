# PRD: Forward contact filters through the BFF

## Problem and goal

The upstream Web API already supports contact filtering, but the BFF contact gateway always passes `null`. Allow callers to supply the same optional `filter` on either BFF contact-list route so a future React change can use upstream filtering without fetching the entire contact list.

## Scope

- In scope: the BFF Web API, domain services, service gateways and their contracts, and directly related BFF tests and test data.
- Out of scope: React, the upstream Web API and its tests, the generated Web API client, and changes to contact matching rules. The contact-detail and upcoming-birthday endpoints are unchanged.

## HTTP contract

- `GET /api/contact` and `GET /api/contact/contacts` expose the same optional query parameter, `filter`. Its length is 0 through 256 inclusive, measured as the decoded .NET string length.
- An omitted `filter` binds as `null`; `?filter=` binds as `""`; a whitespace-only value remains the exact decoded string. Do not trim or normalize supplied values, including leading or trailing whitespace in nonblank text.
- For an authorized request, a decoded value longer than 256 characters or more than one occurrence of `filter` returns HTTP 400 with the existing validation problem response, without executing the contact-list query or calling upstream. The length limit applies to whitespace-only values, and repeated parameters are invalid even if their values match or are empty. Validation responses must not echo raw filter values.
- Keep the existing authorization, response shape and mapping, and upstream error handling. The BFF does not filter results itself; the upstream API continues to decide what matches and treats omitted, empty, and whitespace-only filters as unfiltered requests.

## BFF changes

1. Add a nullable query parameter `string? filter = null` to [the list action, `ContactsAsync`](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Contact/ContactController.cs#L48), which serves both aliases. The similarly named `ContactAsync` serves contact details and does not change. Ensure this parameter's binding preserves empty and whitespace-only strings before length validation; leave binding behavior for other parameters unchanged.
2. Initialize a nullable `Filter` property on [ContactsRequest](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/Contacts/ContactsRequest.cs) from its constructor. The list action passes the bound value, and [ContactsFeature](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/Contacts/ContactsFeature.cs) forwards it unchanged with the existing cancellation token.
3. Add a nullable `string? filter` parameter before the cancellation token on [IContactGateway.GetContactsAsync](../../OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces/IContactGateway.cs) and [ContactGateway.GetContactsAsync](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/ContactGateway.cs#L20). Update their callers and mocks. The gateway forwards the exact value to the [existing generated `IWebApiClient.ContactsAsync` overload](../../OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs#L3783), retaining API version `1.0` and the cancellation token. The client already omits the query parameter for `null` and URL-encodes non-null values.

## Acceptance tests

- Extend the [BFF contact host tests](../../OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs) to exercise both aliases with an authorized identity and no live upstream service. Verify HTTP 200, the existing list response shape, and the exact value received by the gateway for omitted, empty, whitespace-only, and nonblank filters. Include leading/trailing whitespace and encoded reserved characters in a nonblank case.
- Verify decoded 256-character values succeed and 257-character values return HTTP 400 without calling the gateway, including an all-whitespace case so normalizing to `null` cannot bypass validation.
- On both aliases, verify repeated `filter` parameters return a validation problem response without calling the gateway. Include two ordinary values, two empty values, and a valid first value followed by a 257-character second value. Verify validation responses do not echo the supplied values.
- On both aliases, verify that an authenticated caller without contact permission is rejected and the contact gateway is not called when a filter is supplied.
- Use focused feature and gateway unit tests to verify forwarding of `null`, `""`, whitespace-only, and nonblank values without alteration. At the gateway boundary, verify the existing client overload receives the expected filter, API version, and cancellation token.
- Verify the generated BFF OpenAPI document describes `filter` on both aliases as an optional query string with minimum length 0 and maximum length 256, even with the parameter-specific binding behavior.
- Exercise the real gateway and generated upstream client with a recording HTTP handler. Verify the outgoing request omits `filter` for `null`, sends `filter=` for the empty string, and preserves whitespace and reserved characters after URL encoding and decoding.
- Run the focused BFF unit and contact host tests, including the existing contact-detail and upcoming-birthday regression cases. These automated tests require neither live services nor React changes.

## Release gates

- **Query privacy:** Filter values can contain contact names, email addresses, or phone numbers. Send a synthetic marker through the deployed request path and verify raw values (including URL-encoded forms) are not retained in ingress, BFF, or upstream logs or traces. If they are retained, redact the parameter or disable query-string capture before enabling the feature. Do not add filter values to diagnostic logs.
- **Shared caching:** Verify that shared caches on the deployed request path do not store authenticated contact-list responses, whether filtered or unfiltered.
- **Upstream readiness and rollback:** Deploy or confirm upstream filter support before releasing the BFF change. With synthetic contacts, compare filtered and unfiltered results through the BFF and confirm the known nonmatch is excluded only by the filtered request. Repeat the smoke check after rollout against the serving deployment. An HTTP 200 alone does not prove the filter was honored. Do not route requests that depend on filtering to versions of either service that ignore it; if upstream filter support must be rolled back, stop callers from relying on filtering first.

## Accepted residual risks

- **Upstream load:** Accepted. The [upstream matching handler](../../OSDevGrp.OSIntranet.BusinessLogic/Contacts/QueryHandlers/GetMatchingContactCollectionQueryHandler.cs#L35) fetches contacts from Microsoft Graph before applying the filter. Smaller responses do not reduce that fetch work.
- **Client-side URL exposure:** Accepted. Even with server-side redaction and no shared caching, filter values can still appear in browser or client diagnostics. The server-side query privacy and shared-cache release gates are accepted without verification (see below).
- **Development log exposure:** Accepted. `appsettings.Development.json` sets `Microsoft.AspNetCore` to `Information`, so ASP.NET logs the request query string (`Microsoft.AspNetCore.Hosting.Diagnostics`) and bound action arguments (`Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker`) in local development, which can include the filter value. Production sets `Logging:LogLevel:Default` to `Warning` and is not affected. Log-capture tests were not added, because the test host does not load development configuration. Deployed environments must not use Development logging settings.
- **Unverified deployed release gates:** Accepted. The query-privacy, shared-caching, and upstream readiness and rollback gates above were not verified against a deployed environment. This includes retention of filter values in ingress, BFF, and upstream logs or traces, shared-cache behaviour on the deployed path, upstream filter support being live before the BFF change, and the post-rollout smoke check. The release owner accepts this residual risk.
