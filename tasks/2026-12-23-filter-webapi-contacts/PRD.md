# PRD: Filter contacts in the upstream Web API

## Goal

Let authorized callers of the upstream Web API search their contacts by name, email address, or phone number. This prepares for React contact search without changing the BFF or React user experience in this iteration.

## Relevant Codebase

- The upstream [contact list action](../../OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs#L119) serves two routes and uses the same [conversion and sorting](../../OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs#L213) for contact results.
- The [matching query](../../OSDevGrp.OSIntranet.BusinessLogic/Contacts/Queries/GetMatchingContactCollectionQuery.cs#L8) exposes six search options. Its [handler](../../OSDevGrp.OSIntranet.BusinessLogic/Contacts/QueryHandlers/GetMatchingContactCollectionQueryHandler.cs#L26) matches Microsoft Graph contacts before applying stored supplements. Reuse that behavior as-is.
- The [generated client](../../OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs#L332) exposes both route aliases. The [BFF contact gateway](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/ContactGateway.cs#L20) uses the `ContactsAsync` overload that accepts a cancellation token.

## Acceptance Criteria

1. Both Web API v1.0 list routes (`GET /api/contact` and `GET /api/contact/contacts`) accept the same optional query parameter named `filter`. OpenAPI describes it as a non-required string with an allowed length of 0 through 256 inclusive. The existing authorization and Microsoft-token requirements remain in place.
2. Measure the decoded input before trimming or converting blanks to null. A value longer than 256 returns HTTP 400 using the Web API's existing validation response and does not dispatch either contact query. This applies to whitespace-only values as well. A valid 256-character nonblank value reaches the matching query unchanged.
3. If `filter` is omitted, empty, or whitespace-only and within the limit, use the existing `IGetContactCollectionQuery`. Otherwise, dispatch `IGetMatchingContactCollectionQuery` through the existing query bus with the same Microsoft token and the untrimmed `filter` as `SearchFor`. Enable all six options: name, email address, primary phone, secondary phone, home phone, and mobile phone. Leave matching rules, the fields searched, and supplement application to the existing handler.
4. Both query paths return the existing `200 OK` contact collection shape, ordered by display name (ordinal, case-insensitive), then by external identifier (ordinal). No matches return `200 OK` with an empty collection.
5. Regenerate the client through the existing Web API post-build pipeline. Keep the existing `IWebApiClient` method signatures for both aliases, with and without a cancellation token, so existing callers and implementations do not need to change. Add filtering support for both aliases without making old calls ambiguous. The shipped client's existing overloads still send requests without a `filter` parameter; the filter-capable calls omit it for `null` and URL-encode non-null values. Do not hand-edit generated output.
6. The BFF contact gateway continues to send an unfiltered request through its existing client overload (equivalent to a null filter), forwarding the existing API version and cancellation token. Its interface and externally observable behavior are unchanged; no gateway code change is needed if the existing call meets this requirement.

## Scope

- In scope: upstream Web API and its tests, regenerated Web API client and any narrowly required compatibility support, and keeping the BFF contact gateway compatible with that client.
- Out of scope: changes to domain matching or the business-logic query handler; BFF gateway interfaces, fixtures, and tests; BFF domain services and their interfaces/tests; BFF Web API and its tests; and React. The BFF does not accept or forward user-supplied filters in this iteration.

## Verification

- Add focused upstream Web API tests for query selection, unchanged search text, all six search options, and unchanged response behavior, including an empty result.
- Verify HTTP binding and validation for both routes without live Microsoft Graph: omitted and empty values, a 256-character whitespace-only value, a 256-character nonblank value, a 257-character nonblank value, and a 257-character whitespace-only value. Confirm that invalid input does not dispatch a query. Direct controller calls alone do not verify HTTP binding.
- Inspect the generated OpenAPI metadata for both routes. Verify that client calls without a filter omit the query parameter, that a filter containing reserved URL characters round-trips, and that existing client signatures still compile. Build the Web API first to regenerate the client, then build the solution and run the focused Web API tests and existing gateway regression tests.
