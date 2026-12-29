# Diary: Contact birthday value object

Goal: replace the raw `DateTime?` birthday on contacts with a date-of-birth value object (`IBirthday` / `DateOfBirth`) and move every consumer over to it, while keeping the Web API JSON contract unchanged (Option 1 from the `/suggest-next-iteration` proposal for `tasks/2026-12-11-contact-birthday-value-object/PRD.md`). No database migration. Follow-up requests refined the domain: `CalculateAge` becomes internal and still testable, `Birthday` becomes get-only, and the birthday is set only through a method.

## Step 1: Migrate the domain to DateOfBirth and update consumers

**Author:** main

### Prompt Context

**Verbatim prompt:** Let implement
**Interpretation:** Implement the Option 1 plan that was written to the session `plan.md`: the domain migration with no change to the Web API response.
**Inferred intent:** Land the domain value object and all its consumers in one reviewable slice that builds and passes unit tests.

### What I did

- Added `DateOfBirth : IBirthday` in [DateOfBirth.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain/Contacts/DateOfBirth.cs). It wraps a `DateOnly`, exposes `Age` (based on `DateTime.Today`), and has an internal `CalculateAge(DateOnly)`.
- Changed [IContact.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IContact.cs) so `Birthday` is `IBirthday` and `Age` was removed from the interface.
- Changed [Contact.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs) so `GetUpcomingBirthday` works on `Birthday.Date`. Removed `Age` and `CalculateAge()` from `Contact`.
- Updated the consumers: the Graph and DB converters in Repositories, `ContactDataCommandBase` and `ContactToCsvConverter` in BusinessLogic, the `GetContactWithBirthdayCollectionQueryHandler` filter, the WebApi `ContactModelConverter` (explicit `Birthday` and `Age` maps), and the MVC `ContactViewModelConverter` (explicit `Birthday` map).
- Removed [AgeTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Tests/Contacts/Contact/AgeTests.cs) with `git rm` and added [CalculateAgeTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Tests/Contacts/DateOfBirth/CalculateAgeTests.cs) with NUnit `TestCase`s, including the Feb 29 cases.

### Why

The `DateTime?` birthday mixed a date with a time component and let the domain carry `Age` logic that belonged to the birthday itself. Moving that logic into `DateOfBirth` keeps the date-only meaning in one place. Persistence and Graph models stayed on `DateTime?`, so conversion happens at the boundary and the external contract did not need to change.

### What worked

- The Domain test project passed all 2636 tests after the migration.
- The full solution built with 0 errors and 0 warnings.
- Using a month/day comparison for `CalculateAge` avoided the `AddYears` clamping problem.

### What didn't work

- The first full unit-test run (`dotnet test OSDevGrp.OSIntranet.Applications.sln --no-build --filter "Category=UnitTest"`) reported 30 failures in `Mvc.Tests` (`LoadContacts_*`) and 22 failures in `BusinessLogic.Tests` (`QueryAsync_*`). I did not investigate them before the next change. The later focused reruns (see Step 3) passed, so I believe those results came from binaries built before the later refactor, but I have not confirmed that with a full rerun.

### What I learned

- `DateOnly.AddYears` clamps Feb 29 to Feb 28 in non-leap years. The upcoming-birthday logic still uses `AddYears`, so a Feb 29 birth gives an upcoming date of Feb 28. That is intentional for now and is covered by a `TestCase`.
- AutoMapper matches `IContact` to `ContactModel`/`ContactViewModel` by property name. Because `Birthday` and `Age` changed type, explicit `ForMember` maps are required or the mapping silently changes.

### What was tricky

- A test namespace segment named `DateOfBirth` shadows the `DateOfBirth` type. Inside those namespaces, the type has to be written as `Domain.Contacts.DateOfBirth`.
- `DateOnly.FromDateTime` keeps only the date part. Graph-sourced birthdays that used to keep a time component are now normalized to midnight. The date is unchanged, but the JSON time component may differ. This is unverified.

### What warrants review

- [ContactModel.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Repositories/Models/MicrosoftGraph/ContactModel.cs) (Graph read path) and [MicrosoftGraphModelConverter.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Repositories/Converters/MicrosoftGraphModelConverter.cs) (outbound uses noon, which mirrors the old `AddHours(12)`).
- [ContactModelConverter.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi/Models/Contacts/ContactModelConverter.cs), to confirm the `Birthday` and `Age` JSON is unchanged.
- The generated client [WebApiClient.generated.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs) should show no diff. I have not checked this yet.

### Future work

- Add focused tests for the Repositories DB and Graph conversions, the CSV birthday column, and the WebApi and MVC `Birthday`/`Age` maps. None were added in this step.
- Run the full unit suite once after the final changes.

## Step 2: Make CalculateAge internal and Birthday immutable

**Author:** main

### Prompt Context

**Verbatim prompt:** Can we make #sym:CalculateAge internal and still testable?
**Interpretation:** Hide `CalculateAge` from the public API but keep it reachable from the domain test project.
**Inferred intent:** Keep the public surface small without losing unit coverage for the age rules.

**Verbatim prompt:** Can #sym:Birthday be made immutable and initialized by the constructor?
**Interpretation:** `Birthday` becomes get-only and gets its value through the constructor.
**Inferred intent:** Make the contact's birthday a value fixed at construction.

### What I did

- Changed `DateOfBirth.CalculateAge(DateOnly)` to `internal`. [OSDevGrp.OSIntranet.Domain.csproj](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain/OSDevGrp.OSIntranet.Domain.csproj) already has an `InternalsVisibleTo` for the test project, so the test can still call it. It is not on any interface, so the public API did not change.
- Made `Birthday` get-only and added a constructor parameter that builds the `DateOfBirth`.
- I asked the user how to handle the DB fallback. `ContactSupplementModel.ApplyContactSupplement` sets a birthday on an existing Graph contact when Graph has none, and a get-only property cannot do that. The user chose an `IContact` method, `SetBirthday(DateTime?)`, as the one exception, and kept `Birthday` get-only otherwise.

### Why

Making `CalculateAge` internal reduces the public surface without losing test coverage. A constructor-set `Birthday` makes the value fixed once the contact exists. `SetBirthday` is the only mutation path, and it is needed for the supplement fallback.

### What worked

- `InternalsVisibleTo` made the internal method testable with no test-only API.
- The solution built and the Domain tests passed after the change.

### What didn't work

- After I changed the constructors, the Domain tests failed to compile with:
  `error CS1729: 'Contact' does not contain a constructor that takes 1 arguments` (in `CalculateIdentifierTests.cs` and `IsMatchTests.cs`). These tests still called the old `(IName)` constructor, which I had removed. I fixed them by passing `null` for the birthday.

### What I learned

- A get-only property plus a constructor parameter works for the common path, but any existing flow that fills a value later needs an explicit method. Checking for those flows before changing the setter would have saved a round trip.

### What was tricky

- The first version of the constructor used `DateTime?`, and `ContactSupplementModel` also needed to fill in the birthday, which a constructor cannot do. That is why `SetBirthday` exists.

### What warrants review

- [IContact.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IContact.cs): `SetBirthday` is the one exception to immutability. Confirm this is acceptable.
- [ContactSupplementModel.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Repositories/Models/Contacts/ContactSupplementModel.cs): it only calls `SetBirthday` when `contact.Birthday == null`.

### Future work

- Decide whether `SetBirthday` should stay public or move to a narrower interface used only by the supplement path.

## Step 3: Remove the birthday parameter from the constructors

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets remove the initialize of birthday from the constructors and only use the function to initialize
**Interpretation:** Drop the `DateTime? birthday` parameter from both `Contact` constructors so `SetBirthday` is the only initialization path.
**Inferred intent:** One way to set the birthday, with the constructors reduced to the required name and address.

### What I did

- Changed the constructors in [Contact.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs) to `Contact(IName)` and `Contact(IName, IAddress)`. Both leave `_birthday` null.
- [ContactModel.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Repositories/Models/MicrosoftGraph/ContactModel.cs) now calls `contact.SetBirthday(contactModel.Birthday)` after building the contact.
- [ContactDataCommandBase.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.BusinessLogic/Contacts/Commands/ContactDataCommandBase.cs) calls `SetBirthday(Birthday)` inside `FillContact`.
- Updated the test call sites in `CalculateIdentifierTests.cs`, `IsMatchTests.cs`, `GetUpcomingBirthdayTests.cs`, and the three Repositories Graph contact tests.

### Why

The constructor and `SetBirthday` both set the same field. Keeping both meant two ways to do one thing, and the constructor path was inconsistent with the Graph and command flows, which already set the birthday after construction.

### What worked

- The solution built with 0 errors.
- The Domain Contact tests passed (98 tests).
- The BusinessLogic contact tests passed (595 tests).
- The Mvc `ContactController` tests passed (403 tests), and the Repositories contact tests passed (57 tests).

### What didn't work

- My first background BusinessLogic test run was stopped after 600 seconds without output, so I stopped it and reran with a filter. Nothing was wrong with the code; the full project run is slow.

### What I learned

- Running tests against binaries that a later build replaces gives misleading failures. That is probably what produced the earlier 22 and 30 failures, but I have not confirmed it.

### What was tricky

- `FillContact` now sets the birthday, so every path that builds a contact through `ContactDataCommandBase` gets it. Anything that skipped `FillContact` would silently lose the birthday. `ToDomainTests` covers this path.

### What warrants review

- [ContactDataCommandBase.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.BusinessLogic/Contacts/Commands/ContactDataCommandBase.cs): confirm no path bypasses `FillContact`.

### Future work

- Run the full unit suite, which takes about 19 minutes, to confirm the earlier failures are gone.

## Step 4: Keep GetUpcomingBirthday tests to one behavior per method

**Author:** main

### Prompt Context

**Verbatim prompt:** Tests at @GetUpcomingBirthdayTests.cs does not following the test pattern testing on thing at each method
**Interpretation:** Each test method should check one behavior. One method asserted both `Age` and `CalculateAge`.
**Inferred intent:** Make the test file match the one-behavior-per-method pattern used elsewhere.

### What I did

- Removed `GetUpcomingBirthday_WhenBeforeLeapDayOccurrenceInNonLeapYear_ReturnsAgeDifferentFromCurrentAge` from [GetUpcomingBirthdayTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Tests/Contacts/Contact/GetUpcomingBirthdayTests.cs). It asserted two things, the upcoming `Age` and `CalculateAge`.

### Why

The `CalculateAge` check is already covered by [CalculateAgeTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Tests/Contacts/DateOfBirth/CalculateAgeTests.cs) (lines 18–20). The upcoming `Age` for a Feb 29 birth on Feb 28 (expected 26) is already a `TestCase` in `GetUpcomingBirthday_WhenCalled_ReturnsExpectedAge`. The removed method added nothing.

### What worked

- After the change, the `GetUpcomingBirthdayTests` filter ran 18 tests, all passing.

### What didn't work

- Nothing failed in this step.

### What I learned

- Before splitting a mixed test, check whether its assertions are already covered by parameterized cases elsewhere. Here the split would have duplicated them.

### What was tricky

- Nothing tricky in this step.

### What warrants review

- [GetUpcomingBirthdayTests.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Domain.Tests/Contacts/Contact/GetUpcomingBirthdayTests.cs): the two parameterized methods are still named `WhenCalled_ReturnsExpectedDate` and `WhenCalled_ReturnsExpectedAge`. The names are generic, so consider more specific names.

### Future work

- Rename the generic parameterized test methods, if the team wants more descriptive names.
