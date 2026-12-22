# PRD: Contacts navigation in React

## Problem

React has no Contacts navigation or Upcoming Birthdays entry point. The BFF exposes general Contacts access, but React cannot tell whether the signed-in user also has a usable Microsoft token for external contacts. General Contacts permission alone must not make external Contacts pages available.

## Relevant Codebase

- [`UserInfoProvider.GetUserInfoAsync`](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/UserInfo/UserInfoProvider.cs#L37) returns no user info for unauthenticated requests. For authenticated requests it reads general Contacts access from the claims principal and builds a constructor-initialized [`UserInfoModel`](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/UserInfo/UserInfoModel.cs#L9) implementing [`IUserInfoModel`](../../OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/UserInfo/IUserInfoModel.cs#L31).
- The [security user-info query](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Security/UserInfo/UserInfoFeature.cs#L39) and the [home index query](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Home/Index/IndexFeature.cs#L37) both use this provider. [`UserInfoResponseDto.Map`](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Security/Dtos/UserInfoResponseDto.cs#L12) maps the security response directly; [`IndexResponseDto.Map`](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Home/Dtos/IndexResponseDto.cs#L19) maps nested user info via [`UserInfoDto.Map`](../../OSDevGrp.OSIntranet.Bff.WebApi/Shared/Dtos/UserInfoDto.cs#L55).
- [`HomeService.getLayoutContext`](../../osdevgrp.osintranet.react/src/services/HomeService.jsx#L4) fetches `/api/home/index`. [`Layout`](../../osdevgrp.osintranet.react/src/components/Layout.jsx#L37) passes that context to `Navigation` and `Main`; [`Home`](../../osdevgrp.osintranet.react/src/components/Home.jsx#L17) fetches it separately.
- The existing BFF [`HasMicrosoftToken`](../../OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs#L124) checks claim presence, not the embedded token's expiry. The [existing BFF contact feature permission check](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/ExternalContactProviderFeatureBase.cs#L29) uses that helper. The [main API's contact controller](../../OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs#L189) already reads the embedded Microsoft token and rejects malformed or expired values.
- React has existing patterns for [strict Contacts permission checks](../../osdevgrp.osintranet.react/src/helpers/AuthorizationHelper.jsx#L44), [guarded routes](../../osdevgrp.osintranet.react/src/components/Main.jsx#L22), [route parameters](../../osdevgrp.osintranet.react/src/components/Accounting.jsx#L27), and [permission-based dropdowns](../../osdevgrp.osintranet.react/src/components/Navigation.jsx#L60). The home index already provides the localized [Contacts label](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Home/Index/IndexFeature.cs#L81), exposed by [`getContactsText`](../../osdevgrp.osintranet.react/src/helpers/StaticTextHelper.jsx#L86). [`Home.getSecondaryContent`](../../osdevgrp.osintranet.react/src/components/Home.jsx#L84) currently renders nothing.

## Goal

Make external Contacts routes and the Upcoming Birthdays placeholder available only to signed-in users who have both general Contacts permission and a readable, unexpired Microsoft token. Keep general Contacts access distinct from external Contacts access in both the BFF and React.

## User Stories

- As a user with external Contacts access, I want a Contacts link and an Upcoming Birthdays area on Home so I can find the new Contacts entry points.
- As a user with general Contacts access but no usable Microsoft token, I want the Contacts dropdown to reflect my general permission without offering links to pages I cannot access.
- As a user without general Contacts permission, I should not see Contacts navigation or Upcoming Birthdays or be able to open external Contacts pages by URL.

## Acceptance Criteria

1. `IUserInfoModel` exposes a get-only Boolean `HasExternalContactsAccess`, initialized by the `UserInfoModel` constructor. For authenticated users, `GetUserInfoAsync` sets it to `true` only if general Contacts access is granted and a claim in the outer access token contains a readable, unexpired Microsoft token. No general Contacts permission or a missing or malformed Microsoft token results in `false`. An expired embedded Microsoft token results in `false` even when the user has general Contacts access and the outer access token is still valid. Unauthenticated requests still produce no user-info model.
2. `UserInfoDto` exposes a required get/init Boolean `HasExternalContactsAccess`. `/api/security/userinfo` exposes it as `hasExternalContactsAccess`, and `/api/home/index` exposes it as `userInfo.hasExternalContactsAccess`. Both map the model value unchanged for `true` and `false`; existing unauthenticated response behavior is unchanged.
3. React's `AuthorizationHelper.hasExternalContactsAccess(userInfo)` follows existing validation patterns: it requires authenticated user info, general Contacts access, and a JSON `hasExternalContactsAccess` value strictly equal to `true`. Missing, null, or non-Boolean flag values never grant access; a `true` flag without general Contacts access does not grant access either.
4. `Main` uses `AuthorizationHelper.hasExternalContactsAccess(userInfo)` to guard `/contacts`, `/contacts/:externalIdentifier`, and `/contacts/upcomingbirthdays`, rendering `AccessDenied` otherwise. When authorized, the routes render `Contacts`, `Contact`, and `UpcomingBirthdays` respectively, each with only a header naming the component. `Contact` receives the route's `externalIdentifier`; `/contacts/upcomingbirthdays` resolves to the birthdays component, not the dynamic contact route.
5. `Navigation.buildPrimaryNavigationContent` calls `buildContactManagementNavigationContent` immediately before `buildFinancialManagementNavigationContent`. General Contacts access alone controls dropdown visibility: the builder returns an empty fragment without it and renders the localized Contacts dropdown with it. The builder uses `AuthorizationHelper.hasExternalContactsAccess(userInfo)` to decide whether to include the localized Contacts link to `/contacts`; otherwise the dropdown has no items.
6. `Home.getSecondaryContent` uses `AuthorizationHelper.hasExternalContactsAccess(userInfo)` to render `UpcomingBirthdays` in the existing responsive secondary-content placements when access is granted and an empty fragment otherwise.
7. Automated BFF DomainServices tests cover the permission and token combinations, including a usable Microsoft token without general Contacts access and missing, malformed, and expired Microsoft tokens with general Contacts access. The expired case uses a still-valid outer access token and expects `false`. Automated BFF WebApi tests verify the serialized Boolean field, including `false`, at the exact JSON paths in criterion 2 for both endpoints. Each test method checks one behavior. Existing BFF contact feature authorization remains unchanged.
8. Manual React verification covers the dropdown, the Contacts link, direct visits to all three routes, and Home for unauthenticated users and for each permission state. Include a session with general Contacts access, a valid outer access token, and an expired Microsoft token in the second row:

   | General Contacts access | External Contacts access | Navigation | Direct routes | Home birthdays |
   | --- | --- | --- | --- | --- |
   | No | No (including when the JSON flag is `true`) | No dropdown | `AccessDenied` | Hidden |
   | Yes | No | Empty Contacts dropdown | `AccessDenied` | Hidden |
   | Yes | Yes | Contacts dropdown with Contacts link | Matching headers; detail route receives `externalIdentifier` | Shown |

## Scope

### In scope

- BFF DomainServices, BFF WebApi, and React changes for the permission and placeholder navigation, plus automated tests in BFF DomainServices.Tests and BFF WebApi.Tests.
- In BFF DomainServices.Interfaces, only the `IUserInfoModel` property addition and a `HasUsableMicrosoftToken(string accessToken)` method on `IPermissionChecker` (inherited by `IUserHelper`).

### Out of scope

- BFF ServiceGateways, its interfaces, test data, and tests; all other changes to BFF DomainServices.Interfaces beyond those listed in scope.
- Changing existing BFF contact feature authorization, Microsoft token refresh, or main API behavior.
- Loading or displaying actual contact lists, contact details, or birthdays; changes to the React user-info screen; automated React tests.

## Risks

- **React route guards are not server-side authorization.** Keep existing server checks unchanged; when the placeholders start fetching real contact data, enforce authorization server-side rather than relying on the UI gate.
