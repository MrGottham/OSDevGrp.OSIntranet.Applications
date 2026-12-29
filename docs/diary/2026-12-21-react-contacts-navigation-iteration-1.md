# React contacts navigation: iteration 1 (BFF permission model)

## Shipped

- `IPermissionChecker.HasUsableMicrosoftToken(string accessToken)` in `Bff.DomainServices.Interfaces`, implemented by `UserHelper`. It returns true only when the embedded Microsoft token claim is readable and not expired.
- `IUserInfoModel.HasExternalContactsAccess`, computed in `UserInfoProvider` as `hasContactsAccess && HasUsableMicrosoftToken(...)`. The token check is skipped when Contacts access is missing.
- `HasMicrosoftToken` is unchanged and still used by `ExternalContactProviderFeatureBase`.

## Decisions

- The reader is plain `base64(JSON)` with `Expires`. The WebApi authorization-code flow uses `value => value`, so the BFF token is not protected. Mvc's cookie claim is protected, but it is not the BFF token.
- Any parse failure returns false (fail closed).
- The main API and the BFF WebApi DTO are unchanged. DTO exposure is iteration 2.

## Verification

- `Bff.DomainServices.Tests`: 2376 unit tests pass.
- Full solution build: 0 errors, 22 warnings (pre-existing package advisories).
- `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"`: all 9 test projects pass, 17,493 tests, 0 failures.
- Live check: logged in with a Microsoft account against the BFF and confirmed `GetMicrosoftTokenExpires` reads `Expires` correctly.
- Mutation check: removing the expiry comparison fails the expired-token test. The fix was restored and re-tested.
