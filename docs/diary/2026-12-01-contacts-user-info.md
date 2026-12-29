# Diary: Contacts access and default country code in user info (backend slice)

Adds Contacts access and a default country code to the BFF user info, following `tasks/2026-12-01-contacts-user-info/PRD.md`. This iteration ("Option A") covers the backend (acceptance criteria 1-5) and the BFF unit tests (AC 7). The React display (AC 6) is deferred.

## Step 1: Backend slice for Contacts access and default country code

**Author:** main

### Prompt Context

**Verbatim prompt:** Go implement
**Interpretation:** Implement the approved eight-step Option A plan: claims, cookie allowlist, permission checks, country code helper, user info model, static texts, validation DTOs, and build/test verification.
**Inferred intent:** Deliver the backend slice of the contacts PRD as one reviewable change that keeps main green, without the React part.

### What I did
- Added `ContactsClaimType`, `CountryCodeClaimType`, and `MicrosoftTokenClaimType` to [ClaimTypes.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Security/ClaimTypes.cs).
- Allowlisted the Contacts and country code claims in [CookieSigningInContextExtensions.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi/Security/CookieSigningInContextExtensions.cs). The Microsoft token claim is left out on purpose.
- Added `HasContactsAccess` and `HasMicrosoftToken` to `IPermissionChecker`/`UserHelper`, and `GetDefaultCountryCode` to `IUserHelper`.
- Added `HasContactsAccess` and `DefaultCountryCode` to `IUserInfoModel`/`UserInfoModel`. [UserInfoProvider.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Logic/UserInfo/UserInfoProvider.cs) reads the country code only when Contacts access is granted.
- Added `Contacts` and `DefaultCountryCode` static text keys with Danish texts, and wired them into `UserInfoFeature`.
- Added `HasContactsAccess` and `DefaultCountryCode` to `UserInfoDto` and `UserInfoResponseDto`. Added `CountryCodeMinLength` and `CountryCodeRegexPattern` to `ValidationValues`, instead of a separate rule-set class, as the user chose.
- Updated AC 4 of the PRD to reference the `ValidationValues` constants.
- Added unit tests for the helper methods, the cookie transform, `UserInfoProvider`, and static text lookup.

### Why
The PRD's acceptance criteria are satisfied from the claim source through to the DTO, and the React work can build on a stable contract later. Gating the country code behind Contacts access keeps the value from leaking to users who cannot use contacts.

### What worked
- `dotnet build OSDevGrp.OSIntranet.Applications.sln` succeeded with 0 warnings (about 67 s).
- `Bff.DomainServices.Tests` unit tests: 2229 passed. `Bff.WebApi.Tests` unit tests: 736 passed.
- The existing `UserHelper` test base and `UserInfoModel` fixture extensions absorbed the new parameters with defaults, so existing call sites did not change.

### What didn't work
Nothing failed on the first build or test run. Two earlier edits failed for trivial reasons: an edit anchored on a line near the end of a file with no trailing newline failed, and was fixed by anchoring on the closing brace.

### What I learned
- The BFF keeps its own copies of the claim URNs, matching `ClaimHelper` in `OSDevGrp.OSIntranet.Domain/Security/ClaimHelper.cs`. The BFF does not reference the Domain project for them.
- `CookieSigningInContextExtensions.WellknownClaimTypes` is an allowlist. Any claim not listed is dropped at sign-in, so a claim only reaches the BFF's cookie principal if it is listed there.
- `UserHelper.GetClaimValue` maps null, empty, and whitespace values to null. Presence-only checks (`HasContactsAccess`) and value checks (`HasMicrosoftToken`) therefore behave differently.
- `UserInfoResponseDto.Map` duplicates the field mapping from `UserInfoDto.Map`, so both must be updated when a field is added.

### What was tricky
- The UserHelper test base always generated non-blank claim values, so blank-value behaviour needed its own test that builds the claim directly.
- The `UserHelperMockExtensions.Setup` method was missing a `HasMicrosoftToken` setup. Mocks silently returned `false` until it was added.

### What warrants review
- [UserInfoProvider.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Logic/UserInfo/UserInfoProvider.cs): the country code must only be read when Contacts access is granted.
- [UserHelper.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs): `HasMicrosoftToken` must not expose the token value anywhere, and `IUserInfoModel` must not carry any Microsoft token information.
- Manual check still open: old cookies lack the new claims, so sign in again, then call `GET /api/security/userinfo` and confirm the new fields appear.

### Future work
- React display of the contacts section and default country code (AC 6).
- Decide where `DefaultCountryCode` comes from (see Step 2).

## Step 2: Review corrections to the backend slice

**Author:** main

### Prompt Context

**Verbatim prompt:** We do not need to expose DomainServices.Security.ClaimTypes.CountryCodeClaimType [WellknownClaimTypes](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi/Security/CookieSigningInContextExtensions.cs#L11) as
**Interpretation:** Remove `CountryCodeClaimType` from the cookie claim allowlist. The message was cut off after "as", so the user was asked to confirm. They chose "remove", noting that the cookie does not need the user's default country code.
**Inferred intent:** Keep the cookie minimal and carry only the claims the BFF needs to decide on access.

### What I did
- Removed `CountryCodeClaimType` from `WellknownClaimTypes` in [CookieSigningInContextExtensions.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi/Security/CookieSigningInContextExtensions.cs).
- Changed the Contacts transform test so it checks only that the Contacts claim is kept, and added a separate test that checks the country code claim is dropped. The first version of this test had two asserts, which the user pointed out.
- Added a `hasMicrosoftToken` parameter and setup to `UserHelperMockExtensions`.
- Split the blank-value `HasMicrosoftToken` cases into a parameterized test for `""`, `" "`, and `"\t"`.

### Why
The cookie should not carry the default country code. A claim that is not on the cookie is not available to the BFF, so the cookie allowlist and the test had to change together.

### What worked
- `Bff.WebApi.Tests` unit tests: 736 passed after the allowlist change. The four `CookieSigningInContextExtensions` tests passed after the split.
- `Bff.DomainServices.Tests` unit tests: 2232 passed after the mock change.

### What didn't work
- No failures in the test runs. The `HasMicrosoftToken` mock was missing, and nothing flagged it because the mock returned `false` by default. Only a review of the mock file found it.

### What I learned
- Removing a claim from the allowlist is a silent change. The code still compiles, and `DefaultCountryCode` quietly becomes always null in production. Tests for the allowlist did not catch this, because the country code path is mocked in `UserInfoProvider` tests.
- Default mock values can hide missing setups. A missing `Setup` returns `false` or `null` and does not fail.

### What was tricky
- The user's message was cut off mid-sentence after "as". I asked for clarification rather than guessing, and the user answered with the choice and a note.
- The decision breaks AC 3-4 of the PRD as written: `DefaultCountryCode` now has no source at runtime.

### What warrants review
- **Open decision:** `DefaultCountryCode` needs another source. The options are to read it from the Web API via `ClaimResolver` in `OSDevGrp.OSIntranet.BusinessLogic`, or to keep the claim on the cookie. The PRD and `UserInfoProvider` must be updated to match whichever is chosen.
- Check that no other code reads `CountryCodeClaimType` from the BFF principal. The only BFF reader is `UserHelper.GetDefaultCountryCode`.

### Future work
- Resolve the `DefaultCountryCode` source before the React work (AC 6), so the frontend receives a real value.

## Step 3: Reading the default country code from the stored access token

**Author:** main

### Prompt Context

**Verbatim prompt:** Now lets change the signature to: string? GetDefaultCountryCode(string accessToken) and take a relook at what we need to changes aswell
**Interpretation:** Resolve the open `DefaultCountryCode` source from Step 2 by making `IUserHelper.GetDefaultCountryCode` take the stored access token. Earlier proposals (`ClaimsPrincipal`, then `IToken`, then `ISecurityContext`) were rejected or reverted first, so this was the agreed signature.
**Inferred intent:** Get a real country code at runtime without putting the claim back on the cookie, and keep the helper signature small.

### What I did
- Changed `IUserHelper.GetDefaultCountryCode` to `string? GetDefaultCountryCode(string accessToken)` in [IUserHelper.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Security/IUserHelper.cs).
- Added a private `GetClaimsPrincipalFromAccessToken` to [UserHelper.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs). It reads the JWT with `JwtSecurityTokenHandler.ReadJwtToken`, wraps its claims in a `ClaimsPrincipal`, and returns null for a blank or unreadable token. `GetDefaultCountryCode` then reuses `GetClaimValue`.
- Added the `System.IdentityModel.Tokens.Jwt` 8.23.0 package to [OSDevGrp.OSIntranet.Bff.DomainServices.csproj](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/OSDevGrp.OSIntranet.Bff.DomainServices.csproj).
- Changed `IUserInfoProvider.GetUserInfoAsync` to take `ISecurityContext`. [UserInfoProvider.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Logic/UserInfo/UserInfoProvider.cs) calls the helper with `securityContext.AccessToken.Token`, only when Contacts access is granted. `UserInfoFeature` and `IndexFeature` pass `request.SecurityContext`.
- Rewrote `GetDefaultCountryCodeTests` to use real unsigned JWTs built by a `CreateAccessToken` helper. Added a parameterized test for null, empty, and whitespace tokens.
- Added a test-only `UserInfoProviderExtensions.GetUserInfoAsync(ClaimsPrincipal)` overload, so the 54 existing call sites in `GetUserInfoAsyncTests` stay unchanged.
- Added `Contacts` and `DefaultCountryCode` to the static text key list in the `UserInfoFeature` test.
- Updated the PRD: AC 1 (sign-in keeps only the contacts claim), AC 3 (new signature and source), the codebase notes, and a new risk about the scope and unvalidated token read.

### Why
The cookie no longer holds the country code claim, so the helper must read it from the token the BFF already stores server-side. Passing the access token string keeps `IUserHelper` free of `ISecurityContext`, and the `ClaimsPrincipal` conversion lives in one private method.

### What worked
- The solution built with 0 warnings after the signature change.
- `Bff.DomainServices.Tests` unit tests: 2233 passed after the signature change, and 2238 passed after the coverage gaps were closed.
- The `GetDefaultCountryCode` tests use real JWTs, so they exercise the token-reading path that the mocked tests skipped.

### What didn't work
- An earlier attempt passed `ClaimsPrincipal`, then `IToken`, then `ISecurityContext` into the helper. Those changes spanned several layers and were reverted on the user's instruction ("Lets stop this and undo changes"). Only the staged backend slice was kept, and the 13 in-progress files were restored with `git checkout`.
- Adding the test for `GetUserInfoAsync` failed to compile with `error CS0246: The type or namespace name 'ISecurityContext' could not be found`. The type is in `OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext`, not in `Bff.ServiceGateways.Interfaces`. Adding that `using` fixed it.

### What I learned
- The access token is a JWT built from the full `ClaimsIdentity` in `GenerateTokenCommandHandler`, so the country code claim is in it only if `SupportedScopesProvider.BuildWebApiScope` includes it. That is a runtime fact that unit tests cannot prove.
- `JwtSecurityTokenHandler.ReadJwtToken` does not validate the signature. This is acceptable only because the token comes from server-side storage (`TokenStorage`, backed by `IMemoryCache`).
- The test helper `CreateSecurityContext` generates a random token by default, so the mock-based tests never reached the JWT path. The explicit token overload is needed to assert the token passed in.

### What was tricky
- Keeping the signature as a plain string means the caller must pick the token from `ISecurityContext`. The provider does that, but nothing in the helper's signature says which token.
- Blank-value handling is inherited from `GetClaimValue`, which turns empty and whitespace into null. `HasContactsAccess` only checks presence, so the two rules differ on purpose.

### What warrants review
- [UserHelper.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs): the token is read without signature validation. This is only safe while tokens stay in server-side storage.
- [UserInfoProvider.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Logic/UserInfo/UserInfoProvider.cs): the helper is called only with Contacts access, and the token comes from `securityContext.AccessToken.Token`.
- Manual check still open: sign in again and confirm `defaultCountryCode` is populated from `GET /api/security/userinfo`.

### Future work
- Decide whether to validate the token signature or keep the server-side-storage assumption documented in the PRD.
- React display of the contacts section and default country code (AC 6).

## Step 4: Closing test gaps and syncing the PRD

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets make sure we have all the need tests
**Interpretation:** Audit the PRD's acceptance criteria against the existing tests, add the missing focused tests, and update the PRD where the design changed.
**Inferred intent:** Make the backend slice's tests cover the behavior the PRD requires, and keep the PRD accurate for the reviewer.

### What I did
- Added `Contacts` and `DefaultCountryCode` to the `UserInfoFeature` static text test cases.
- Added a parameterized test for null, empty, and whitespace access tokens in `GetDefaultCountryCodeTests`.
- Added `GetUserInfoAsync_WhenCalledWithSecurityContextWhichHasContactsAccess_AssertGetDefaultCountryCodeWasCalledOnUserHelperWithAccessTokenFromSecurityContext` to [GetUserInfoAsyncTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Logic/UserInfo/UserInfoProvider/GetUserInfoAsyncTests.cs). It asserts that the helper receives the exact token from the security context.
- Updated [PRD.md](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/tasks/2026-12-01-contacts-user-info/PRD.md) for AC 1 and AC 3, the codebase notes, and the risks.

### Why
The PRD asks for focused tests in each area it lists. The helper's null-token branch and the token-to-helper call were the two gaps that could hide a regression. The PRD was out of date after the signature change.

### What worked
- `GetUserInfoAsyncTests` passed 67 of 67 after the new test was added.
- The PRD edits describe the current design, with the risks listed.

### What didn't work
- Nothing failed in the test runs after the `using` fix described in Step 3.

### What I learned
- Mocks that set up the helper with `It.IsAny<string>()` pass even when the wrong token is sent. The new test pins the exact token, which closes that gap.
- The PRD's AC 1 still described the country-code claim on the cookie. Without the update, a reviewer would expect a claim that is now deliberately dropped.

### What was tricky
- Deciding which AC 2 test to skip. `HasContactsAccess` only checks presence, so a blank-value test would lock in behavior the PRD describes as presence-only, and I left it out.
- The DTO mapping tests (AC 4) are still missing. The existing controller test only checks the response type, and no test covers `UserInfoDto.Map` or the DTO validation attributes.

### What warrants review
- [GetUserInfoAsyncTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Logic/UserInfo/UserInfoProvider/GetUserInfoAsyncTests.cs): the new test checks the exact token passed to the helper.
- [PRD.md](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/tasks/2026-12-01-contacts-user-info/PRD.md): AC 1 and AC 3 now describe the access token source.

### Future work
- Add DTO mapping and validation tests for AC 4 (`UserInfoDto.Map`, `[RegularExpression]`, `[MinLength]`), if the user wants them.
- Rerun the full DomainServices and WebApi unit suites after the latest test addition.
- Verify the country code claim in a real access token after a fresh sign-in.

## Step 5: Taking the access token in HasMicrosoftToken

**Author:** main

### Prompt Context

**Verbatim prompt:** "We need to do the same with bool HasMicrosoftToken(ClaimsPrincipal user), so change the signature to bool HasMicrosoftToken(string accessToken)"
**Interpretation:** Apply the `GetDefaultCountryCode(string accessToken)` pattern to `HasMicrosoftToken`. The check reads the Microsoft token claim from the stored access token, not from the cookie principal.
**Inferred intent:** Keep the BFF cookie principal free of the Microsoft token claim, and still allow the server to check that the token is present.

### What I did
- Changed `IPermissionChecker.HasMicrosoftToken` to `bool HasMicrosoftToken(string accessToken)` in [IPermissionCheker.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Security/IPermissionCheker.cs).
- `UserHelper.HasMicrosoftToken` now reuses the private `GetClaimsPrincipalFromAccessToken` helper, then checks `GetClaimValue` for a nonblank value.
- Moved `CreateAccessToken` from `GetDefaultCountryCodeTests` into `UserHelperTestBase` so both test classes share it.
- Rewrote [HasMicrosoftTokenTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Security/UserHelper/HasMicrosoftTokenTests.cs) to use JWTs. It covers a value (true), blank values (false), an absent claim (false), and null, blank, or unreadable tokens (false).
- Updated the `HasMicrosoftToken` mock setup to `It.IsAny<string>()` and AC 2 in the PRD.

### Why
The access token is now the single source of truth for claims the cookie principal no longer holds. A `ClaimsPrincipal` overload would have kept the same bug that broke `GetDefaultCountryCode`.

### What worked
- The grep for `HasMicrosoftToken(` found no production callers outside `UserHelper`, so the signature change touched only the interface, implementation, mock, and tests.
- The build passed with 0 errors and 0 warnings.
- DomainServices unit tests: 2243/2243. WebApi unit tests: 737/737.

### What didn't work
- My first edit attempt was a no-op because `old_str` and `new_str` were identical. I caught it from the tool output and made the real change.

### What I learned
- `HasMicrosoftToken` is the only token-reading check that still tests for a nonblank value. `HasContactsAccess` tests presence only, so the two checks behave differently for blank values.

### What was tricky
- The test helper had to move to the shared base class to avoid duplicating the JWT builder in two test files.

### What warrants review
- [UserHelper.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs): `HasMicrosoftToken` uses `ReadJwtToken`, which does not validate the signature. The stored token is server-side, so this is accepted and documented in the PRD.
- [UserHelperTestBase.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Security/UserHelper/UserHelperTestBase.cs): new protected `CreateAccessToken` helper.

### Future work
- Verify in a real sign-in that the Microsoft token claim is present in the stored access token. The unit tests build their own tokens.
- AC 4 DTO mapping and validation tests are still open.

## Step 6: Checking HasMicrosoftToken coverage and recording the token-scope risk in the PRD

**Author:** main

### Prompt Context

**Verbatim prompt:** "Update the PRD"
**Interpretation:** Bring the PRD in line with the current `HasMicrosoftToken(string accessToken)` state. This includes the test coverage check the user asked for just before it, "Do we have all the need tests for [HasMicrosoftToken]".
**Inferred intent:** Keep the PRD an accurate record of what is built, and surface any gap that would make the feature misbehave in production.

### What I did
- Checked [HasMicrosoftTokenTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Security/UserHelper/HasMicrosoftTokenTests.cs) against the branches in [UserHelper.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs). Every branch has a test: a nonblank value, blank values, an absent claim, null or blank tokens, and an unreadable token.
- Read [PRD.md](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/tasks/2026-12-01-contacts-user-info/PRD.md). AC 2 already described the string signature, so I left it alone.
- Grepped [SupportedScopesProvider.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.BusinessLogic/Security/Logic/SupportedScopesProvider.cs) and [GenerateIdTokenCommandHandler.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.BusinessLogic/Security/CommandHandlers/GenerateIdTokenCommandHandler.cs). The Microsoft token claim is added only to the ID token (line 67). The Web API scope lists only the Contacts and country-code claims (lines 59–60).
- Added a risk to PRD.md. `HasMicrosoftToken` reads the access token, which may not carry the Microsoft token claim, so the method could return false in production. I also corrected the `SupportedScopesProvider` link in the country-code risk from line 44 to line 59.

### Why
The unit tests build their own JWTs, so they cannot show whether the real access token carries the claim. The PRD is the place to record that gap until someone checks it.

### What worked
- The test coverage check matched the code branch by branch. No new tests were needed.
- The grep for the ID-token and scope claims showed the gap quickly, before any caller depended on the method.

### What didn't work
- Nothing failed in this step. The first pass at the PRD could have left the risk out, because AC 2 already looked complete.

### What I learned
- The Microsoft token claim and the country-code claim take different paths. The country-code claim is in the Web API scope, and the Microsoft token claim is only in the ID token. Tests that build their own tokens cannot reveal this difference.

### What was tricky
- AC 2 reads as finished, so the gap is easy to miss. It only shows up when you compare the scope configuration with the ID token generator.

### What warrants review
- [PRD.md](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/tasks/2026-12-01-contacts-user-info/PRD.md): the new risk in the Risks section and the corrected line-59 link.
- [SupportedScopesProvider.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.BusinessLogic/Security/Logic/SupportedScopesProvider.cs) lines 55–62: confirm whether the Microsoft token claim belongs in the Web API scope.

### Future work
- Decide whether the Microsoft token claim should be added to the access token scope. Resolve this before any caller uses `HasMicrosoftToken`.
- Verify with a fresh sign-in which claims the stored access token actually contains.
