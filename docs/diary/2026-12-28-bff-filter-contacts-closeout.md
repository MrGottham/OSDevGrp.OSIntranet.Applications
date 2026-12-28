# Diary: Close the BFF contact filter PRD

This entry closes the [BFF contact filter PRD](../../tasks/2026-12-28-bff-filter-contacts/PRD.md). The code and automated tests were committed in iterations 1 and 2 and the acceptance-gap commit. No production code changed in this step.

## Step 1: Close the PRD

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets go
**Interpretation:** Carry out option A from the `/suggest-next-iteration` proposal: close the PRD with a docs-only change.
**Inferred intent:** Record that every in-scope acceptance criterion has a covering automated test, and that the remaining release gates are accepted residual risks rather than open work.

### What I did

- Recorded the closure here. The PRD has no status field, so this entry is the completion record, following [2026-12-22-bff-webapi-host-tests-closeout.md](./2026-12-22-bff-webapi-host-tests-closeout.md).
- Added a status line to [TODO.md](../../TODO.md) that points here.

### Acceptance evidence

| Acceptance criterion | Evidence |
| --- | --- |
| `IContactGateway.GetContactsAsync` has nullable `filter` | [ContactGateway/GetContactsAsyncTests.cs](../../OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/ContactGateway/GetContactsAsyncTests.cs) `GetContactsAsync_WhenCalledWithFilter_AssertContactsAsyncWasCalledOnWebApiClientWithFilterUnchanged` |
| `ContactGateway` forwards the filter unchanged to `IWebApiClient.ContactsAsync` | Same file, plus [WebApiClient/ContactsAsyncTests.cs](../../OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/WebApiClient/ContactsAsyncTests.cs) for null, empty, whitespace, and reserved characters on the wire, and `GetContactsAsync_WhenCalledThroughContactGateway_ForwardsFilterToGeneratedClient` |
| `ContactsRequest.Filter` initialized by the constructor | Covered through the feature test below and the host forwarding tests |
| `ContactsFeature` forwards the filter unchanged | [ExecuteAsyncTests.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/Contacts/ContactsFeature/ExecuteAsyncTests.cs) `ExecuteAsync_WhenCalledWithFilterOnRequest_AssertGetContactsAsyncWasCalledOnContactGatewayWithFilterUnchanged` |
| `ContactsAsync` on `ContactController` has nullable `filter`, length 0 to 256 | [ContactRouteTests.cs](../../OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs) `GetContacts_WhenFilterHasMaximumLength_ReturnsOk`, `GetContacts_WhenFilterExceedsMaximumLength_ReturnsBadRequest`, `GetContacts_WhenFilterExceedsMaximumLength_DoesNotCallGateway`, and the four `GetOpenApiDocument_WhenContactRoute_Describes*` methods |
| Empty and whitespace values reach the controller and feature unchanged | `GetContacts_WhenFilterEmpty_ForwardsEmptyStringToGateway`, `GetContacts_WhenFilterWhitespace_ForwardsWhitespaceToGateway`, `GetContacts_WhenFilterIsMaximumLengthWhitespace_ForwardsWhitespaceToGateway` in [ContactRouteTests.cs](../../OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs) |

Each PRD test requirement is also covered:

- Both aliases with an authorized identity: the host tests are parameterised over `ContactsRoute` and `ContactAliasRoute`.
- Repeated `filter` parameters: `GetContacts_WhenFilterRepeated_*` and `GetContacts_WhenFilterRepeatedWith*`, all on both aliases.
- No echo of supplied values: `GetContacts_WhenFilterRejected_DoesNotEchoSuppliedValue`, `GetContacts_WhenFilterTooLong_DoesNotReturnMarkerInResponse`.
- Permission rejection with a filter: `GetContacts_WhenContactsPermissionMissing_ReturnsForbidden` and `GetContacts_WhenContactsPermissionMissing_DoesNotCallGateway`, both sending `?filter=value` on both aliases.
- Existing contact-detail and upcoming-birthday behaviour: unchanged, and covered by their existing tests.

### Accepted residual risks

These come from the PRD's "Accepted Residual Risks" section and are not open work in this PRD:

- Upstream load: the upstream handler still fetches all contacts from Microsoft Graph before filtering.
- Client-side URL exposure in browser or client diagnostics.
- Development log exposure: `appsettings.Development.json` sets `Microsoft.AspNetCore` to `Information`. Production sets the default to `Warning` in [appsettings.json](../../OSDevGrp.OSIntranet.Bff.WebApi/appsettings.json).
- Unverified deployed release gates: query privacy in ingress, BFF, and upstream logs; shared-cache behaviour on the deployed path; upstream filter support being live before the BFF change; and the post-rollout smoke check. The release owner accepted these risks.

### Verification

No code changed, so no build or test run was needed. The test evidence above comes from the committed iteration runs recorded in [2026-12-28-bff-filter-contacts-unit-test-verification.md](./2026-12-28-bff-filter-contacts-unit-test-verification.md).

### What warrants review

- Confirm that the release owner is happy to ship with the deployed release gates still unverified, as the PRD records.
