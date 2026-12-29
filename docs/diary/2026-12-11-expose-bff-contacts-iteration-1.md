# Diary: Expose BFF contacts, Iteration 1 (upstream upcoming birthday)

Iteration 1 of the `expose-bff-contacts` PRD moves the upcoming-birthday calculation to one upstream place. That place returns both the birthday date and the age the contact will turn. The MVC app and the Web API use that shared result, and the old `HasBirthdayWithinDays` method is removed. The `IBirthday` value-object refactor was split into a separate follow-up PRD, and `Age` was changed to `ushort`.

## Step 1: Implement upstream upcoming birthday and migrate MVC and Web API

**Author:** main

### Prompt Context

**Verbatim prompt:** Please implement the plan
**Interpretation:** Implement the seven-step Iteration 1 plan that was presented to the user. The plan moves the birthday calculation upstream, removes `HasBirthdayWithinDays`, migrates MVC and Web API, and updates the tests.
**Inferred intent:** Get Iteration 1 into a state that builds and passes the unit tests, so it can be reviewed as one slice of the PRD.

### What I did

- Added `IUpcomingBirthday` (`DateOnly Date`, `ushort Age`) and `IContactWithUpcomingBirthday` (`IContact Contact`, `IUpcomingBirthday UpcomingBirthday`) in `/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/`.
- Added the concrete `UpcomingBirthday` and `ContactWithUpcomingBirthday` classes in `/OSDevGrp.OSIntranet.Domain/Contacts/`.
- Replaced `IContact.HasBirthdayWithinDays(int)` with `IUpcomingBirthday GetUpcomingBirthday(DateOnly today)`. `Contact` implements it in `/OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs`.
- Changed `GetContactWithBirthdayCollectionQueryHandler` in `/OSDevGrp.OSIntranet.BusinessLogic/Contacts/QueryHandlers/` to capture today once, calculate the birthday once, and apply the inclusive window.
- Migrated `HomeController.UpcomingBirthdays` in `/OSDevGrp.OSIntranet.Mvc/Controllers/HomeController.cs`. I removed the duplicate birthday and age converters from `/OSDevGrp.OSIntranet.Mvc/Models/Home/HomeViewModelConverter.cs`.
- Added `ContactWithUpcomingBirthdayModel` in `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/` and its AutoMapper maps in `ContactModelConverter.cs`. `ContactController.ContactsWithBirthdayAsync` now returns this model.
- Replaced `HasBirthdayWithinDaysTests.cs` with `GetUpcomingBirthdayTests.cs`, and migrated the BusinessLogic, MVC, and WebApi test files and the `ContactMockBuilder` helper.
- Ran `dotnet build OSDevGrp.OSIntranet.Applications.sln` and `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"`.

### Why

Birthday logic was duplicated in the domain, the handler, and the MVC converter. Moving it to one upstream result makes the upcoming date and age consistent for every consumer. Returning the pair `(contact, upcoming birthday)` avoids a second calculation in each caller.

### What worked

- Putting the window filter and the calculation in one handler gave one source of truth, and the tests described the behavior well.
- `GetUpcomingBirthday` tests with fixed dates (same day, day before and after, year rollover, leap day clamped to Feb 28) caught the edge cases directly.
- A full unit-test run after the build showed which projects were affected, so the fixes stayed targeted.

### What didn't work

- **Build failure, stray semicolon.** My first MVC edit left a stray `;` in the `CreateMap` chain. The build reported:
  `HomeViewModelConverter.cs(41,85): error CS1513: } expected`
  I had removed the `ForMember` line from a multi-line chain but kept the terminating semicolon on the line before it.
- **Build failure, unbalanced region.** Removing the private classes also removed the `#region Private variables` and `#region Private classes` blocks, but one `#endregion` was left behind. The build reported:
  `HomeViewModelConverter.cs(115,9): error CS1028: Unexpected preprocessor directive`
  The original file has four regions in this area (lines 20 to 191). I should have checked the `#region`/`#endregion` pairs before making the removal.
- **Test data type error.** The domain test passed `int` literals to a `ushort` parameter. The run reported:
  `System.ArgumentException : Object of type 'System.Int32' cannot be converted to type 'System.UInt16'.`
  Fixed by casting each test case to `(ushort)`.
- **Mapper validation failure.** The first `IContact → ContactWithUpcomingBirthdayModel` map used `IncludeBase` without ignoring the two new members. `ConverterBase_ForAllConvertersBasedOnConverterBase_AssertMapperConfigurationIsValid` reported:
  `Unmapped properties: UpcomingBirthday, UpcomingAge`
  Adding `.ForMember(..., opt => opt.Ignore())` for both members fixed it.
- **Regression from a wrong fix.** I removed the `IContact → ContactWithUpcomingBirthdayModel` map, thinking it was unused. The pair map uses `IncludeMembers(src => src.Contact)`, which needs that map. The next WebApi run failed 67 tests with:
  `System.InvalidOperationException : Missing map from ...IContact to ...ContactWithUpcomingBirthdayModel`
  I restored the map and ignored the two members instead.

### What I learned

- AutoMapper's `IncludeMembers` needs a map from the source type to the destination type. You cannot use it on a pair type unless the inner type already has its own map.
- `Ignore()` on `ForMember` is needed when a destination property has no source counterpart, even on a derived map that inherits base members.
- NUnit `TestCase` arguments must match the parameter types exactly. Integer literals do not convert to `ushort`.
- The build's post-build step regenerates `WebApiClient.generated.cs`, which is tracked in git. It shows up as modified after every WebApi build.

### What was tricky

- Removing duplicate code in a file with nested `#region` blocks is easy to get wrong. A missing `#endregion` only shows up at build time, and the error points at a later line.
- The full unit-test run takes about 20 minutes, mostly in MVC, BusinessLogic, and WebApi. That makes the failure-fix loop slow, so I used `--no-build` filters on the failing projects.
- The DTO property had to be named `UpcomingAge`, not `Age`, because `ContactModel` already has `Age` (`ushort?`). A same-named property would hide it.

### What warrants review

- `/OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs`: `GetUpcomingBirthday`. A birthday after `today` in the current year returns age 0. Feb 29 uses `AddYears`, which clamps to Feb 28 in non-leap years.
- `/OSDevGrp.OSIntranet.BusinessLogic/Contacts/QueryHandlers/GetContactWithBirthdayCollectionQueryHandler.cs`: one `DateOnly.FromDateTime(DateTime.Today)` per request, and the inclusive `[0, withinDays]` window.
- `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/ContactModelConverter.cs`: the two `Ignore()` calls and the pair map.
- `/OSDevGrp.OSIntranet.Mvc/Models/Home/HomeViewModelConverter.cs`: check that the `#region`/`#endregion` pairs are balanced.
- Design decisions to confirm: the `UpcomingAge` property name, which differs from the PRD's `Age`, and the new pair type `IContactWithUpcomingBirthday`.

### Future work

- Iteration 2 (from `/tasks/2026-12-11-expose-bff-contacts/PRD.md`) will consume the upstream response in the BFF.
- The follow-up `IBirthday` value-object refactor is tracked in `/tasks/2026-12-11-contact-birthday-value-object/PRD.md`.
- `TODO.md` and the parent PRD still need the Iteration 1 outcome recorded.

## Step 2: Rename `IUpcomingBirthday` to `IBirthday` and document it in the follow-up PRD

**Author:** main

### Prompt Context

**Verbatim prompt:** I like the [IUpcomingBirthday](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IUpcomingBirthday.cs#L5) interface but want to rename this to IBirthday so we can reuse it later on

Follow-up prompt: Now update the  [PRD.md](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/tasks/2026-12-11-contact-birthday-value-object/PRD.md) with information about the interface [IBirthday.cs](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IBirthday.cs)

**Interpretation:** Rename the Iteration 1 interface to a general-purpose `IBirthday` so the follow-up `IContact` refactor can reuse it. Then record the interface in the follow-up PRD.
**Inferred intent:** Make the birthday value type reusable before the `IContact` refactor, and keep the follow-up PRD accurate for the next reviewer.

### What I did

- Renamed `IUpcomingBirthday.cs` to `/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IBirthday.cs` and updated the interface name. Its members are unchanged: `DateOnly Date` and `ushort Age`.
- Updated every reference to `IUpcomingBirthday` in the interfaces, domain, BusinessLogic, MVC, WebApi, and test projects. `IContactWithUpcomingBirthday` and `IContact.GetUpcomingBirthday` now return `IBirthday`.
- Kept the concrete class name `UpcomingBirthday`. A class named `Birthday` would clash with the `Birthday` property on `Contact`.
- Updated `TODO.md` (lines 38, 39, 42) and the parent PRD `/tasks/2026-12-11-expose-bff-contacts/PRD.md` (lines 33, 63) to refer to `IBirthday`.
- Added a "Relevant Codebase" section to `/tasks/2026-12-11-contact-birthday-value-object/PRD.md` that describes `IBirthday.cs`, its only implementation, and where it is returned. I also added open decision 5 about `Age`, described below.
- Ran `dotnet build OSDevGrp.OSIntranet.Applications.sln` after the rename. It passed with 0 errors. The domain `GetUpcomingBirthday` tests (8) passed.

### Why

`IBirthday` is a general value type, so the follow-up refactor can reuse it on `IContact` instead of defining a second type. The PRD update keeps the follow-up task aligned with the code that already exists.

### What worked

- The rename was mechanical. The build caught any reference that was missed, and the domain tests covered the changed signature.
- Keeping the `Date` and `Age` member names unchanged meant no test assertions needed to change.

### What didn't work

- Nothing failed in this step. The full solution test suite was not re-run after the rename. Only the build and the domain birthday tests were re-run.

### What I learned

- `Age` in `IBirthday` means the age the contact will turn on `Date`, not the current age. That is a future-dated value. The follow-up PRD says `Age` is the current age, so the two documents conflict.
- A value type named after the concrete class would collide with a same-named property on `Contact`. Keeping the class name `UpcomingBirthday` avoids that.

### What was tricky

- The follow-up PRD and the parent PRD describe `Age` differently. Iteration 1 shipped the upcoming-age meaning, so the follow-up PRD needs a decision before the `IContact` refactor starts.

### What warrants review

- `/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IBirthday.cs`: the interface name and the meaning of `Age`.
- `/OSDevGrp.OSIntranet.Domain/Contacts/UpcomingBirthday.cs`: the concrete class name, which is kept as `UpcomingBirthday`.
- `/tasks/2026-12-11-contact-birthday-value-object/PRD.md`: open decision 5 (the `Age` meaning) and the "Relevant Codebase" section.
- Run `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"` before committing. The full suite has not been re-run since the rename.

### Future work

- Decide the `Age` meaning (open decision 5 in the follow-up PRD) before refactoring `IContact`.
- Decide whether the DTO property should be `UpcomingAge` or `Age`. The current code uses `UpcomingAge` because `ContactModel.Age` already exists.
- Commit the Iteration 1 changes, this diary, and the renamed files once the user asks for a commit.

## Step 3: Expose `UpcomingBirthday` on `IContact`

**Author:** main

### Prompt Context

**Verbatim prompt:** I like the exposed function [GetUpcomingBirthday](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IContact.cs#L46) at [IContact.cs](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IContact.cs) . But I also think we should expose a get property named UpcommingBirthday which use the function with the current date.

Follow-up prompt: It look like tests in @GetUpcomingBirthdayTests.cs tests more than one thing in each method

**Interpretation:** Add a get-only `UpcomingBirthday` property to `IContact` that calls `GetUpcomingBirthday` with today's date. Then split the birthday tests so each one asserts a single value.
**Inferred intent:** Give callers a property-style way to read the next birthday without passing a date, and keep the tests focused enough to show which behavior broke.

### What I did

- Added `IBirthday UpcomingBirthday { get; }` to `/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IContact.cs`, after `Age`. The name is `UpcomingBirthday`, not `UpcommingBirthday` as the user typed it.
- Implemented it in `/OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs` as `GetUpcomingBirthday(DateOnly.FromDateTime(DateTime.Today))`. This is the same date expression the query handler uses.
- Added two tests to `/OSDevGrp.OSIntranet.Domain.Tests/Contacts/Contact/GetUpcomingBirthdayTests.cs`. One checks that it returns null without a birthday. The other two check the date and the age against `GetUpcomingBirthday` with today's date.
- Split the parameterized `GetUpcomingBirthday_WhenCalled_ReturnsExpectedDateAndAge` into `..._ReturnsExpectedDate` and `..._ReturnsExpectedAge`. Each has one assertion. The null check was removed, because a null result fails the value assertion anyway.
- Split the `UpcomingBirthday` test that asserted three things into a date test and an age test.
- Built the solution with 0 errors. Ran the 18 birthday domain tests (pass) and the 92 WebApi tests matching `ConverterBase|ContactModelConverter|ContactController` (pass).

### Why

The property gives a shorter call site than passing `DateOnly.FromDateTime(DateTime.Today)` each time. Splitting the tests keeps each failure pointing at one behavior.

### What worked

- Putting the new property on the interface and the implementation as an expression-bodied getter kept the change to three lines.
- The AutoMapper configuration tests did not need changes. The existing `Ignore()` calls on `ContactWithUpcomingBirthdayModel` cover the new `UpcomingBirthday` source member.

### What didn't work

- A test run I started before the split was still running when the user interrupted the read, and it used the old build. I stopped it, rebuilt, and re-ran the tests.
- The name in the request, `UpcommingBirthday`, is a typo. I used `UpcomingBirthday` to match the rest of the codebase.

### What I learned

- Adding a property to `IContact` also adds it to the source side of every AutoMapper map that starts from `IContact`. Maps with no matching destination member do not fail, and maps with a destination member of the same name need `Ignore()` or a matching type.
- `DateTime.Today` in a getter makes the result depend on the clock at each access. The two tests compare against a call made in the same test, so they stay stable.

### What was tricky

- The `UpcomingBirthday` tests read `DateTime.Today` in two places. If the test runs across midnight, the two dates can differ. The window is very small, and I accepted it.
- Splitting the parameterized test duplicates the input rows, because each test needs a different expected column.

### What warrants review

- `/OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs`: the `UpcomingBirthday` getter. Check that reading the clock in the domain is acceptable, or whether the value should come from an injected clock.
- `/OSDevGrp.OSIntranet.Domain.Tests/Contacts/Contact/GetUpcomingBirthdayTests.cs`: the duplicated test-case rows across the date and age tests.
- Run `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"` before committing. The full suite has not been re-run since this change.

### Future work

- Decide whether `UpcomingBirthday` should read the clock through an injected abstraction, so the domain stays deterministic.
- Resolve the `Age` meaning in the follow-up PRD (open decision 5) before the `IContact` refactor, since `UpcomingBirthday.Age` is the age the contact turns on that date.

## Step 4: Removing `IContactWithUpcomingBirthday`

**Author:** main

### Prompt Context

**Verbatim prompt:** "I dont see the need of [IContactWithUpcomingBirthday](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IContactWithUpcomingBirthday.cs#L3) as we have the upcomming birthday as a property at  [IContact.cs](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IContact.cs) '"
**Interpretation:** The pair type is redundant now that `IContact` exposes `UpcomingBirthday`. The query should return the contacts themselves.
**Inferred intent:** Simplify the query result so that the WebApi and MVC layers read the birthday from the contact.

### What I did
- Deleted `IContactWithUpcomingBirthday` and the concrete `ContactWithUpcomingBirthday` (`/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IContactWithUpcomingBirthday.cs`, `/OSDevGrp.OSIntranet.Domain/Contacts/ContactWithUpcomingBirthday.cs`).
- `GetContactWithBirthdayCollectionQueryHandler` now returns `IEnumerable<IContact>`. It filters with `contact.GetUpcomingBirthday(today)` using one captured `today`.
- `ContactController` (WebApi) and `HomeController` (MVC) now read `contact.UpcomingBirthday`.
- `ContactModelConverter` maps `IContact → ContactWithUpcomingBirthdayModel` directly. `UpcomingBirthday` and `UpcomingAge` map from `src.UpcomingBirthday.Date` and `.Age`, replacing the `Ignore()` calls.
- `ContactMockBuilder.BuildContactMock` now sets both `GetUpcomingBirthday` and `UpcomingBirthday` to the same birthday mock. The wrapper builder was removed.
- Updated the handler, WebApi, and MVC tests to use `IContact`.

### Why
A wrapper that only pairs a contact with its birthday duplicates `IContact`. Once the property exists, the pair adds no information. The handler keeps the captured `today` for the window filter, so the filter stays consistent within one query even though the property reads `DateTime.Today` on each access.

### What worked
- The solution built with 0 errors and 0 warnings after the change.
- The targeted tests passed: 11 handler tests, 92 WebApi tests, 11 MVC tests, and 18 domain birthday tests.

### What didn't work
- Nothing failed in this step.

### What I learned
- The `IncludeMembers` map from the wrapper is no longer needed. `IContact → ContactWithUpcomingBirthdayModel` with `MapFrom` on the two birthday fields covers the same ground.

### What was tricky
- The handler and the consumers each read `DateTime.Today`. If the date changes between the handler's filter and the controller's mapping, a contact could in theory be filtered out or included on the wrong day. The window is tiny, and I accepted it.

### What warrants review
- `/OSDevGrp.OSIntranet.BusinessLogic/Contacts/QueryHandlers/GetContactWithBirthdayCollectionQueryHandler.cs`: the filter uses `GetUpcomingBirthday(today)`, not the property, to keep one clock read.
- `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/ContactModelConverter.cs`: the `UpcomingBirthday` map throws if the contact has no birthday. The handler guarantees one.
- The full unit suite has not been re-run since this step.

### Future work
- Consider an injected clock so the handler, the property, and the controllers share one source of "today".

## Step 5: Moving the MVC birthday mapping into HomeViewModelConverter

**Author:** main

### Prompt Context

**Verbatim prompt:** Could the initialize of [UpcomingBirthday](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Mvc/Models/Home/ContactWithUpcomingBirthdayViewModel.cs#L11) and [AgeOnUpcomingBirthday](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Mvc/Models/Home/ContactWithUpcomingBirthdayViewModel.cs#L17) be moved to the [HomeViewModelConverter](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Mvc/Models/Home/HomeViewModelConverter.cs#L18) as we have the UpcommingBirthday property on IContact?
**Interpretation:** The MVC view model should fill its birthday fields through the AutoMapper map instead of the controller.
**Inferred intent:** Keep the controller thin and have the birthday fields come from `IContact.UpcomingBirthday`.

### What I did
- `/OSDevGrp.OSIntranet.Mvc/Models/Home/HomeViewModelConverter.cs`: the `IContact → ContactWithUpcomingBirthdayViewModel` map now sets `UpcomingBirthday` from `src.UpcomingBirthday.Date.ToDateTime(TimeOnly.MinValue)` and `AgeOnUpcomingBirthday` from `src.UpcomingBirthday.Age`. Both `Ignore()` calls were replaced.
- `/OSDevGrp.OSIntranet.Mvc/Controllers/HomeController.cs`: `UpcomingBirthdays` now makes one `Convert<IContact, ContactWithUpcomingBirthdayViewModel>` call per contact and no longer sets the birthday fields itself.

### Why
The controller had duplicated the birthday calculation that `IContact` now exposes. Moving the mapping into the converter follows the existing pattern for the other fields in the same map.

### What worked
- The MVC build passed with 0 errors.
- 117 related MVC tests passed (`UpcomingBirthdays`, `HomeViewModelConverter`, `HomeController`).

### What didn't work
- Nothing failed in this step.

### What I learned
- The MVC `HomeViewModelConverter` has no unit tests. The controller tests mock the converter, so they do not check the mapped birthday values.

### What was tricky
- `DateOnly` to `DateTime` needs `ToDateTime(TimeOnly.MinValue)`, because the MVC view model still uses `DateTime`.

### What warrants review
- `/OSDevGrp.OSIntranet.Mvc/Models/Home/HomeViewModelConverter.cs`: confirm that `UpcomingBirthday` maps to midnight of the birthday date, as the view expects.
- No new test covers the mapped values. Add a converter-level test if the view depends on them.

### Future work
- Add a focused test for the MVC birthday mapping if the converter gets tests.

## Step 6: Replacing the wrapper DTO with BirthdayModel on ContactModel

**Author:** main

### Prompt Context

**Verbatim prompt:** I dont like the [ContactWithUpcomingBirthdayModel](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi/Models/Contacts/ContactWithUpcomingBirthdayModel.cs#L7) . We need a BirthdayModel containing the Birthday and Age properties. This Model should be exposed at ContactModel in a property named UpcommingBirthday'
**Interpretation:** The WebApi response should not use a subclass of `ContactModel` for the upcoming birthday. A `BirthdayModel` with `Birthday` and `Age` should sit on `ContactModel` as a nested object.
**Inferred intent:** Match the domain shape (`IContact.UpcomingBirthday` → `IBirthday`) in the API contract and drop the extra DTO subclass.

### What I did
- Added `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/BirthdayModel.cs` with `DateOnly Birthday` and `ushort Age`.
- Added `BirthdayModel UpcomingBirthday` to `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/ContactModel.cs`. I used the spelling `UpcomingBirthday`, which matches the domain property and the earlier steps. The prompt's `UpcommingBirthday` looks like a typo.
- Deleted `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/ContactWithUpcomingBirthdayModel.cs`.
- In `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/ContactModelConverter.cs`, replaced the `IContact → ContactWithUpcomingBirthdayModel` map with `IBirthday → BirthdayModel` (`Birthday` from `Date`). `IContact → ContactModel` now maps `UpcomingBirthday` by convention.
- In `/OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs`, `ContactsWithBirthdayAsync` returns `ContactModel` items. I removed `ConvertContactsWithUpcomingBirthday`, since it duplicated `ConvertContacts`.
- Updated `/OSDevGrp.OSIntranet.WebApi.Tests/Controllers/ContactController/ContactsWithBirthdayAsyncTests.cs` for the new return type.
- Added two tests to `/OSDevGrp.OSIntranet.WebApi.Tests/Models/Contacts/ContactModelConverter/ConvertTests.cs`: one that maps the birthday date and age, and one that maps a missing upcoming birthday to null.

### Why
A subclass that only adds two fields is a second contact shape. A nested `BirthdayModel` keeps one contact DTO. It also matches the domain, where `IContact` exposes `UpcomingBirthday`.

### What worked
- The solution builds with 0 errors and 0 warnings.
- 93 WebApi tests pass: the `ContactController` tests and the `ContactModelConverter` tests, including the two new ones.
- The generated client (`WebApiClient.generated.cs`) now has `BirthdayModel` and `ContactModel.UpcomingBirthday`.

### What didn't work
- Building only `OSDevGrp.OSIntranet.WebApi.csproj` failed in the post-build step with `No arguments matching: (--solutionDir){1}\s([A-Za-z0-9/\/.]+){1}` (exit 134). The post-build needs `$(SolutionDir)`, which is only set when building the `.sln`. Building `OSDevGrp.OSIntranet.Applications.sln` fixed it.
- My first edit to `ContactModelConverter.cs` added a duplicate `using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts;`. The compiler flagged the duplicate. I removed it, and the build then had 0 warnings.

### What I learned
- `ContactModel` is only a response DTO in WebApi. No reverse map exists there, so a new property has no inbound mapping effects.
- AutoMapper maps a null nested source to a null destination, so contacts without a birthday serialize `upcomingBirthday` as `null` without extra handling.

### What was tricky
- `ContactModel` is shared by every contact endpoint. `ContactsAsync` and `ContactAsync` now compute and return `upcomingBirthday` for each contact, not just the birthday endpoint. The cost is small, but the response shape changes for those endpoints.
- `BirthdayModel.Birthday` is a `DateOnly`, but `ContactModel.Birthday` is a `DateTime?`. The two names mean different things, so the JSON contract needs care.

### What warrants review
- `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/ContactModel.cs`: confirm that `upcomingBirthday` on every contact response is acceptable.
- `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/ContactModelConverter.cs`: `IBirthday → BirthdayModel` maps `Date` to `Birthday`.
- Check the regenerated `WebApiClient.generated.cs` after the solution build. Do not hand-edit it.

### Future work
- Decide whether the BFF and React frontend should read `upcomingBirthday.birthday` and `upcomingBirthday.age`. The frontend does not use the old `upcomingAge` field, so nothing breaks today.

## Step 7: Required validation on BirthdayModel and single-assertion converter tests

**Author:** main

### Prompt Context

**Verbatim prompt:** When having #sym:JsonRequired we should also set the Required validation attribute

**Interpretation:** Every `[JsonRequired]` property in the WebApi models should also carry `[Required]`. The new `BirthdayModel` does not follow that pattern yet.

**Inferred intent:** Keep the request/response models consistent, so the required-ness of a field is expressed both in the generated contract and in validation.

**Verbatim prompt:** The [ConvertTests](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi.Tests/Models/Contacts/ContactModelConverter/ConvertTests.cs#L14) does not following our test pattern with testing one thing in each method

**Interpretation:** One of the two new `ConvertTests` cases asserts two things (birthday and age), so it breaks the one-assertion-per-test rule.

**Inferred intent:** Make the new converter tests follow the existing test convention in this file.

### What I did
- In `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/BirthdayModel.cs`, added `[Required]` to `Birthday` and to `Age`, next to the existing `[JsonRequired]` attributes. Every other `[JsonRequired]` property in `/OSDevGrp.OSIntranet.WebApi/Models` already has `[Required]`. I checked this with a grep.
- In `/OSDevGrp.OSIntranet.WebApi.Tests/Models/Contacts/ContactModelConverter/ConvertTests.cs`, split `Convert_WhenConvertingContactWithUpcomingBirthday_MapsBirthdayAndAge` into `Convert_WhenConvertingContactWithUpcomingBirthday_MapsBirthday` and `Convert_WhenConvertingContactWithUpcomingBirthday_MapsAge`. The other tests in the file already had one assertion each.
- Ran `dotnet build OSDevGrp.OSIntranet.Applications.sln`, then the WebApi tests.

### Why
A `[JsonRequired]` on its own only affects deserialization. Adding `[Required]` makes the same rule apply to model validation, which is how the rest of the WebApi models are written. The one-assertion split follows the repo's test convention, which is why the test name now names a single behaviour.

### What worked
- The solution build finished with 0 errors and 0 warnings.
- The `ContactModelConverter` tests pass: 39 of 39.
- The earlier run of all `Contact` WebApi tests also passed: 165 of 165, after the `[Required]` change.

### What didn't work
Nothing failed in this step.

### What I learned
- The repository pattern is that `[Required]` sits above `[JsonRequired]` on each property, with the same indentation. I matched that.
- `[Required]` on a value type such as `DateOnly` or `ushort` never fails for a non-null value. It is there for consistency and for the generated contract, not for runtime validation of the value.

### What was tricky
- The converter tests share `Mock<IContact>` setup, so splitting the birthday test left some duplicated setup. I kept the duplication, because each test stays readable on its own and the repo's tests are written this way.
- Step 6 above still describes the combined two-assertion test. I did not edit it, because it is a historical entry.

### What warrants review
- `/OSDevGrp.OSIntranet.WebApi/Models/Contacts/BirthdayModel.cs`: confirm the `[Required]` attributes match the other models.
- `/OSDevGrp.OSIntranet.WebApi.Tests/Models/Contacts/ContactModelConverter/ConvertTests.cs`: the two new `UpcomingBirthday` tests.

### Future work
- Decide whether `ContactModel.UpcomingBirthday` should be marked `[Required]`. It is null for contacts without a birthday, so it is not required today.
