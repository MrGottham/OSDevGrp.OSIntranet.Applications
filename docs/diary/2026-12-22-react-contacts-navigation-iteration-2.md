# Diary: react-contacts-navigation iteration 2 (BFF WebApi exposes hasExternalContactsAccess)

Iteration 2 of the [react-contacts-navigation PRD](/tasks/2026-12-21-react-contacts-navigation/PRD.md). Iteration 1 added `IUserInfoModel.HasExternalContactsAccess`. This iteration exposes that flag through the BFF WebApi DTOs so `/api/security/userinfo` and `/api/home/index` return `hasExternalContactsAccess`. The route-level JSON path tests (AC2, AC7 end-to-end) are deferred until the [host test PRD](/tasks/2026-12-22-bff-webapi-host-tests/PRD.md) is approved.

## Step 1: Expose HasExternalContactsAccess on the BFF user-info DTOs

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets implement the plan
**Interpretation:** Implement the approved iteration-2 plan (option 1 from `/suggest-next-iteration`) in the BFF WebApi.
**Inferred intent:** Get `hasExternalContactsAccess` into the BFF JSON responses with unit-test coverage, while keeping main green.

### What I did
- Added `public required bool HasExternalContactsAccess { get; init; }` to [UserInfoDto.cs](/OSDevGrp.OSIntranet.Bff.WebApi/Shared/Dtos/UserInfoDto.cs) and mapped it in `UserInfoDto.Map`.
- Mapped the same property in [UserInfoResponseDto.cs](/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Security/Dtos/UserInfoResponseDto.cs). It has its own initializer and does not call the base `Map`.
- Added an optional `hasExternalContactsAccess = true` parameter to `CreateUserInfoModel` and `CreateUserInfoModelMock` in [FixtureExtensions.cs](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Shared/Dtos/FixtureExtensions.cs), with the mock setup next to `HasContactsAccess`.
- Added true and false Map tests to [UserInfoDto MapTests](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Shared/Dtos/UserInfoDto/MapTests.cs), [UserInfoResponseDto MapTests](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Security/SecurityController/Dtos/UserInfoResponseDto/MapTests.cs), and [IndexResponseDto MapTests](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Home/IndexController/Dtos/IndexResponseDto/MapTests.cs).

### Why
`IndexResponseDto` nests `UserInfoDto`, so one property on the base DTO covers both endpoints. `UserInfoResponseDto` needs its own mapping because its initializer is separate. Each Map test checks one behavior, and all of them use the `UnitTest` category.

### What worked
- `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --filter "Category=UnitTest"` passed: 886 of 886, 0 failed.
- The build did not change `OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs`. `git status` showed only the six intended source files. The generated client comes from WebApi, not BFF, so the BFF DTO change does not affect it.

### What didn't work
Nothing failed. The NU1903 warnings for `Microsoft.Bcl.Cryptography` 10.0.2 were already present and are not related to this change.

### What I learned
`UserInfoResponseDto` duplicates `UserInfoDto.Map` by hand. Any future property on `UserInfoDto` must also be added to `UserInfoResponseDto.Map`, or the security route will silently omit it. Nothing in the compiler catches that, because the properties are `required` only on the base class.

### What was tricky
The plan listed `UserInfoDto/MapTests.cs` under a different path than the one in the tree. The files live under `Shared/Dtos/UserInfoDto/`, `Controllers/Security/SecurityController/Dtos/UserInfoResponseDto/`, and `Controllers/Home/IndexController/Dtos/IndexResponseDto/` in the test project.

### What warrants review
- Compare `UserInfoDto.Map` and `UserInfoResponseDto.Map`. Both must set `HasExternalContactsAccess`.
- Run `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --filter "Category=UnitTest"`.

### Future work
- Route-level JSON path tests for `api/security/userinfo` and `api/home/index` (AC2 and AC7). These are deferred until the host test PRD is approved.
- React helper and Contacts dropdown (option 2), and React routes and Home birthdays (option 3).

## Step 2: Full-solution build and unit test verification

**Author:** main

### Prompt Context

**Verbatim prompt:** Should we build and make a fully test of the solution?
**Interpretation:** Build the whole solution and run every test project, not just the BFF WebApi tests from step 1.
**Inferred intent:** Confirm that the DTO change does not break any other project before the iteration is treated as done.

### What I did
- Ran `dotnet build OSDevGrp.OSIntranet.Applications.sln` from the repository root. It succeeded with 0 errors and 22 warnings.
- Ran `dotnet test OSDevGrp.OSIntranet.Applications.sln --no-build --filter "Category=UnitTest"`. Every test project passed with 0 failures, for 18,046 tests in total across nine projects.
- Did not run the unfiltered test suite, because the repository notes say it includes integration tests that need MySQL and external auth and services.
- Did not touch the React frontend, so its lint and build were not run.

### Why
Step 1 verified only `OSDevGrp.OSIntranet.Bff.WebApi.Tests`. The solution build is the check that no other project consumes the changed DTOs in a way that breaks. The filtered run keeps the check to the same category the team uses for unit tests.

### What worked
- The solution build passed on the first attempt, so no other project depends on the changed DTO initializers.
- Per-project results: ServiceGateways 293, Core 776, Repositories 340, Bff.WebApi 886, Bff.DomainServices 2,367, WebApi 1,382, Mvc 3,123, Domain 2,643, and BusinessLogic 6,533. All passed.

### What didn't work
Nothing failed. The first run of the filtered test command produced no output for about 10 minutes, because the test run is long. The Domain.Tests project alone took 12 minutes 37 seconds, and BusinessLogic.Tests took 15 minutes 5 seconds. Read the background shell output rather than restarting the command. Restarting would waste time.

### What I learned
The full filtered unit run takes about 25 minutes wall clock. Run it in the background and read its output when it finishes, rather than waiting on a short timeout.

### What was tricky
The repository's unit filter is `Category=UnitTest` on individual methods, so a project with no tagged tests would silently report zero. Every project here reported a non-zero count, which makes the totals meaningful.

### What warrants review
- Confirm the total of 18,046 unit tests, and that no project reports zero.
- The integration tests that need MySQL and external services were not run. Changes to the Bff.WebApi host or to `Program.cs` would need those, or the host tests from the new PRD, to be verified separately.

### Future work
- Route-level JSON path tests for `api/security/userinfo` and `api/home/index`, still deferred until the host test PRD at `tasks/2026-12-22-bff-webapi-host-tests/PRD.md` is approved.
- Frontend lint and build in `osdevgrp.osintranet.react/`, if the React work in option 2 or 3 is picked up next.
