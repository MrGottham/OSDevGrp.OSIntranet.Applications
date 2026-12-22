# PRD: Require a usable Microsoft token for external contacts

## Problem

The BFF can report that a user does not have external contacts access while still letting their query pass the permission gate. User info checks whether the embedded Microsoft token is usable, but the query gate only checks whether a nonblank token claim exists. An expired or malformed token claim can therefore pass the query gate.

## Relevant Codebase

- The BFF permission contract declares both checks ([IPermissionCheker.cs:23](../../OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Security/IPermissionCheker.cs#L23)). [UserHelper.cs:125](../../OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs#L125) implements the presence-only check; its usable-token check reads the claim from the BFF access token and requires a readable expiration that has not passed.
- [UserInfoProvider.cs:64](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/UserInfo/UserInfoProvider.cs#L64) already combines contacts permission with the usable-token check to report external contacts access.
- The contact detail, contacts list, and upcoming birthdays queries share the gate in [ExternalContactProviderFeatureBase.cs:30](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/ExternalContactProviderFeatureBase.cs#L30). It checks authentication, contacts permission, and finally the presence-only check using the access token from the security context. When the gate denies access, [QueryFeaturePermissionVerifier.cs:25](../../OSDevGrp.OSIntranet.Bff.DomainServices/Cqs/PipelineExtensions/FeaturePermissionVerifier/QueryFeaturePermissionVerifier.cs#L25) stops the query through the existing permission-denied path.
- [VerifyPermissionAsyncTests.cs:63](../../OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/ExternalContactProviderFeatureBase/VerifyPermissionAsyncTests.cs#L63) covers the shared gate's token-check call. [HasUsableMicrosoftTokenTests.cs:27](../../OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Security/UserHelper/HasUsableMicrosoftTokenTests.cs#L27) covers the existing usable-token behavior.

## Goal

Use the same Microsoft-token usability requirement when the BFF reports external contacts access and when it authorizes external contacts queries.

## User Stories

- As a contacts user, I want external contacts queries to follow the same Microsoft-token requirement as my reported access, so a query with an unusable token is denied before it runs.

## Acceptance Criteria

1. `HasMicrosoftToken` is absent from the BFF permission contract and its implementation. No production callers or test helpers reference it, and tests for the retired method are removed.
2. The shared gate for contact details, contacts lists, and upcoming birthdays checks `HasUsableMicrosoftToken` with the access token from the query's security context. It still denies unauthenticated users and users without contacts permission.
3. An authenticated user with contacts permission and a token that passes the existing usability check is allowed through the gate. If the Microsoft token claim is missing, malformed, or expired, the existing permission-denied path stops the query before it runs.
4. Focused tests cover the shared gate's allowance and denial based on the usable-token check. Existing usable-token and user-info behavior remains unchanged.

## Scope

### In scope

- The BFF permission contract, its implementation, the shared external contacts query gate, and their directly related tests and test helpers.

### Out of scope

- Changes to token parsing, expiration rules, token refresh, sign-in, or unrelated permissions.
- Changes to how user info reports external contacts access.

## Risks

- Accepted: An expired or malformed claim that previously passed the query gate will now be denied. This is intentional: external contacts queries should only proceed when a usable Microsoft token is available. The existing permission-denied path stays unchanged.
