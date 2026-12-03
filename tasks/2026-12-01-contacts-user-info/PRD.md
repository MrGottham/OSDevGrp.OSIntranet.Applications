# PRD: Contacts access and default country code in React user info

## Problem

Signed-in users cannot see whether they have Contacts access or which default country code is configured for them. The claims already exist upstream, but the BFF drops them at sign-in and the React user-info page has no Contacts information.

## Relevant Codebase

- **Sign-in:** The identity provider includes the contacts and country-code claims in the [Web API scope](../../OSDevGrp.OSIntranet.BusinessLogic/Security/Logic/SupportedScopesProvider.cs#L47) and can include the Microsoft token claim in the [ID token](../../OSDevGrp.OSIntranet.BusinessLogic/Security/CommandHandlers/GenerateIdTokenCommandHandler.cs#L66). The [BFF cookie sign-in allowlist](../../OSDevGrp.OSIntranet.Bff.WebApi/Security/CookieSigningInContextExtensions.cs#L12) keeps only the contacts claim; the country-code claim is read from the stored access token instead. The BFF keeps its own claim constants in [ClaimTypes.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Security/ClaimTypes.cs#L3).
- **Domain services:** [IUserHelper](../../OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Security/IUserHelper.cs#L5) extends [IPermissionChecker](../../OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Security/IPermissionCheker.cs#L5). [UserHelper](../../OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs#L118) distinguishes checking for claim presence from extracting a nonblank value. [UserInfoProvider](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/UserInfo/UserInfoProvider.cs#L36) builds an [IUserInfoModel](../../OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/UserInfo/IUserInfoModel.cs#L3) for authenticated principals. [UserInfoFeature](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Security/UserInfo/UserInfoFeature.cs#L35) selects the page's localized strings from the [static text provider](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/StaticText/StaticTextProvider.cs#L56) and wraps the model and strings in [UserInfoResponse](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Security/UserInfo/UserInfoResponse.cs#L6).
- **BFF API:** [GET `/api/security/userinfo`](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Security/SecurityController.cs#L91) maps the feature result to [UserInfoResponseDto](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Security/Dtos/UserInfoResponseDto.cs#L7), which inherits from [UserInfoDto](../../OSDevGrp.OSIntranet.Bff.WebApi/Shared/Dtos/UserInfoDto.cs#L7) but populates its fields separately. The [home-index feature](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Home/Index/IndexFeature.cs#L37) uses the same provider, and [IndexResponseDto](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Home/Dtos/IndexResponseDto.cs#L27) uses the shared DTO's own mapper.
- **React:** [SecurityService](../../osdevgrp.osintranet.react/src/services/SecurityService.jsx#L13) fetches user info. [AuthorizationHelper](../../osdevgrp.osintranet.react/src/helpers/AuthorizationHelper.jsx#L10) checks permission flags and [StaticTextHelper](../../osdevgrp.osintranet.react/src/helpers/StaticTextHelper.jsx#L86) resolves labels by key. [UserInfo](../../osdevgrp.osintranet.react/src/components/UserInfo.jsx#L92) displays only granted permissions and uses a separate card for the [Financial Management default](../../osdevgrp.osintranet.react/src/components/UserInfo.jsx#L125).

## Goal

The React user-info page shows Contacts access and the configured default country code to users who have access, without exposing Microsoft token information.

## User Stories

- As a signed-in user, I want my granted permissions to show whether I have Contacts access so I know whether I can use Contacts.
- As a signed-in user with Contacts access, I want to see my configured default country code so I know which default applies to me.

## Acceptance Criteria

1. The BFF defines `ContactsClaimType` (`urn:osdevgrp:osintranet:claims:contacts`), `CountryCodeClaimType` (`urn:osdevgrp:osintranet:claims:countrycode`), and `MicrosoftTokenClaimType` (`urn:osdevgrp:osintranet:claims:tokens:external:microsoft`). Sign-in preserves only the contacts claim on the BFF cookie principal. The country-code claim is not kept there; it is read from the stored access token. Sign-in continues to exclude the Microsoft token claim.
2. `IPermissionChecker.HasContactsAccess` returns true when the contacts claim is present, regardless of its value, and false when it is absent. `IPermissionChecker.HasMicrosoftToken(string accessToken)` returns true only when the stored access token has a Microsoft token claim with a nonblank value, and false for a blank or unreadable token. It is a server-side presence check, not token validation.
3. `IUserHelper.GetDefaultCountryCode(string accessToken)` reads the country-code claim from the stored access token and returns its value unchanged if it is nonblank. It returns `null` if the claim is absent, null, empty, or whitespace, or if the token is blank or unreadable. `GetUserInfoAsync(ISecurityContext, CancellationToken)` passes `ISecurityContext.AccessToken.Token` to `GetDefaultCountryCode` only when the user has Contacts access. It uses `IUserHelper` to populate the constructor-initialized `HasContactsAccess` and nullable `DefaultCountryCode` properties of `IUserInfoModel`. No country-code value is carried in the model without Contacts access. `UserInfoResponse` is unchanged. Neither the user-info model nor API responses expose the Microsoft token or its presence.
4. Both the security user-info response and the home-index response's nested user info map the same two properties from `IUserInfoModel`. `UserInfoDto.HasContactsAccess` is a required `bool` decorated with `[Required]`. `UserInfoDto.DefaultCountryCode` is an optional nullable `string` decorated with `[MinLength]` and `[RegularExpression]` using the internal constants `CountryCodeMinLength = 1` and `CountryCodeRegexPattern = "[A-Z]{1,4}"` in [ValidationValues](../../OSDevGrp.OSIntranet.Bff.WebApi/Shared/ValidationValues.cs). The annotations describe the DTO contract; the claim helper does not normalize or validate nonblank values.
5. `StaticTextKey` and `StaticTextProvider` define `Contacts` as “Kontakter” and `DefaultCountryCode` as “Primær landekode”. `UserInfoFeature` requests both texts for the security user-info response, and React resolves them via `getContactsText` and `getDefaultCountryCodeText`.
6. React's `AuthorizationHelper.hasContactsAccess` reads the access flag from user info. With access, “Kontakter” appears immediately after the Permissions heading and before the Financial Management permission when that permission is present. A separate “Kontakter” card appears between Permissions and Financial Management, with “Primær landekode” followed by the configured value on its own line. If no default is configured, the card shows the label only. Without Contacts access, neither the Contacts permission entry nor its card is shown. Existing permissions and accounting content remain unchanged.
7. Focused tests in BFF Domain Services and BFF Web API cover claim retention and handling, user-info population, response mappings, and localized text selection. Each new text key has a test case in [GetStaticTextAsync_WhenCalledWithSpecificStaticTextKey_ReturnsExpectedStaticText](../../OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Logic/StaticText/StaticTextProvider/GetStaticTextAsyncTests.cs#L154). Each test method covers one behavior. React is verified manually with access and a configured code, with access and no code, and without access.

## Scope

### In scope

BFF Domain Services contracts and implementation, BFF Web API sign-in claim retention and user-info DTOs, their backend tests, and display in the existing React user-info component and helpers.

### Out of scope

A Contacts page, navigation, contact operations, changes to identity-provider claim issuance, changes to BFF Service Gateways or their contracts and tests, Microsoft token persistence or use, and automated React tests.

## Risks

- Existing BFF cookies created before the allowlist change will not contain these claims. Verify the signed-in flow using a fresh sign-in.
- The security and home-index responses map user info separately. They must agree on both field values and never disclose a country code to a user without Contacts access.
- The country-code DTO annotations do not by themselves reject malformed outgoing claim values. The format relies on the existing upstream claim source.
- The country-code claim reaches `GetDefaultCountryCode` only through the stored access token. The claim must be in the Web API scope ([SupportedScopesProvider](../../OSDevGrp.OSIntranet.BusinessLogic/Security/Logic/SupportedScopesProvider.cs#L59)) for it to be present. The token is read without signature validation, which is acceptable only because it is stored server-side. Verify this with a fresh sign-in.
- `HasMicrosoftToken` reads the Microsoft token claim from the stored access token, but the claim is added only to the [ID token](../../OSDevGrp.OSIntranet.BusinessLogic/Security/CommandHandlers/GenerateIdTokenCommandHandler.cs#L67) and is not in the Web API scope. Unless the access token also carries it, `HasMicrosoftToken` returns false in production even though its unit tests pass. Nothing calls `HasMicrosoftToken` yet, so this does not affect current behavior. Resolve this before any caller depends on it.
