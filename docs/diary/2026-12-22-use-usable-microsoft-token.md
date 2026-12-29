# Diary: Require a usable Microsoft token for external contacts

Iteration covering the full PRD in [use-usable-microsoft-token](../../tasks/2026-12-22-use-usable-microsoft-token/PRD.md). The contacts query gate used the presence-only `HasMicrosoftToken`, so an expired or malformed claim could pass it. The gate now uses `HasUsableMicrosoftToken`, the same check that `UserInfoProvider` uses to report external contacts access.

## Step 1: Switch the shared contacts gate to the usable-token check

**Author:** main

### Prompt Context

**Verbatim prompt:** "Lets go"
**Interpretation:** Implement the agreed plan for the full PRD in one change.
**Inferred intent:** External contacts queries should be denied when the embedded Microsoft token is unusable, matching the reported access.

### What I did
- In [ExternalContactProviderFeatureBase.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/ExternalContactProviderFeatureBase.cs), `VerifyPermissionAsync` now calls `HasUsableMicrosoftToken(securityContext.AccessToken.Token)`. Authentication and contacts checks are unchanged.
- Removed `HasMicrosoftToken` from [IPermissionCheker.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Security/IPermissionCheker.cs) and [UserHelper.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs). The interface comment now describes the expiry check on `HasUsableMicrosoftToken`.
- Deleted `HasMicrosoftTokenTests.cs`. The `HasUsableMicrosoftTokenTests.cs` file covers the parsing rules and is unchanged.
- Removed the `hasMicrosoftToken` parameter and setup from `PermissionCheckerMockExtensions` and `UserHelperMockExtensions`.
- Renamed the token parameter and test names in the gate test and the three concrete feature tests (`ContactFeature`, `ContactsFeature`, `UpcomingBirthdaysFeature`) to `hasUsableMicrosoftToken`. The shared gate test now verifies `HasUsableMicrosoftToken`. The existing `(true, true, false, false)` case covers the usable-token denial, so no new case was needed.

### Why
The concrete feature tests passed a `hasMicrosoftToken` argument into the shared mock setup. Removing the method forced them to change too, so they were updated in the same step.

### Verification
- `dotnet build OSDevGrp.OSIntranet.Applications.sln`: 0 errors.
- `dotnet test OSDevGrp.OSIntranet.Bff.DomainServices.Tests/OSDevGrp.OSIntranet.Bff.DomainServices.Tests.csproj --filter "Category=UnitTest"`: Passed 2367, Failed 0.
- A grep for `HasMicrosoftToken` in the BFF projects returns no matches. The remaining `hasMicrosoftToken` matches are local helpers in the Mvc and BusinessLogic test projects.

## Step 2: Run the unit tests across the whole solution

**Author:** main

### Prompt Context

**Verbatim prompt:** "Did we run all tests?"
**Interpretation:** Confirm whether the earlier verification covered every test project, not only the BFF DomainServices tests.
**Inferred intent:** Know whether the change is verified beyond the project it was first tested in.

### What I did
- Ran `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"` from the repository root. It exited with code 0.
- Per-project results, all with 0 failures: Core.Tests 776, Domain.Tests 2643, Repositories.Tests 340, BusinessLogic.Tests 6533, Bff.ServiceGateways.Tests 293, Bff.DomainServices.Tests 2367, Bff.WebApi.Tests 880, WebApi.Tests 1382, Mvc.Tests 3123. Total 18,337 tests.

### Why
Step 1 only ran `OSDevGrp.OSIntranet.Bff.DomainServices.Tests`. The change removes an interface member that other BFF projects could mock, so the wider suite needed to run too.

### What worked
The solution-wide unit-test run passed on the first attempt after the Step 1 change. No further code changes were needed.

### What didn't work
Nothing failed. The gap was in the first verification: it covered one test project, and the Step 1 diary entry did not say so clearly enough.

### What I learned
The solution-wide unit run takes about 20 minutes of wall-clock time. Most of it is the Domain, BusinessLogic, Mvc, and WebApi test projects.

### What was tricky
The full run has no progress output until the end, so it looks stalled for long periods.

### What warrants review
Run `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"` to reproduce the counts above. Tests without the `UnitTest` category were not run. They need MySQL and external auth or services.

### Future work
Run the integration tests in an environment that has those services.

## Open items
- The gate denies unusable tokens by mocking the permission checker. Real parsing of missing, malformed, and expired claims stays covered by `HasUsableMicrosoftTokenTests.cs`.
