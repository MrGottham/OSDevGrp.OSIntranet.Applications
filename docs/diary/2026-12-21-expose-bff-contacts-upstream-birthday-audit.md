# Diary: Auditing upstream birthday tests for expose-BFF-contacts

This iteration audits the upstream half of acceptance criterion 9 of the [expose-BFF-contacts PRD](../../tasks/2026-12-11-expose-bff-contacts/PRD.md): window boundaries, year rollover, leap-day behavior, missing birth dates, and calculated response fields. It adds the missing leap-day cases and changes no production code.

## Step 1: Audit the upstream birthday tests

**Author:** main

### Prompt Context

**Verbatim prompt:** "Yes let go to iteration 2"
**Interpretation:** Run the second proposed iteration: audit the upstream birthday tests against AC9 and fill any gaps.
**Inferred intent:** Confirm the upstream birthday rules are pinned by tests before the BFF features depend on them.

### What I did

- Mapped each AC9 requirement to an existing test:
  - Missing birth date: `GetUpcomingBirthday_WhenCalledOnContactWithoutBirthday_ReturnsNull` in [GetUpcomingBirthdayTests.cs](../../OSDevGrp.OSIntranet.Domain.Tests/Contacts/Contact/GetUpcomingBirthdayTests.cs), and the handler test that excludes contacts without a birthday in [QueryAsyncTests.cs](../../OSDevGrp.OSIntranet.BusinessLogic.Tests/Contacts/QueryHandlers/GetContactWithBirthdayCollectionQueryHandler/QueryAsyncTests.cs).
  - Window boundaries: the handler test `ReturnsOnlyContactsWithUpcomingBirthdayWithinBirthdayWithinDays` covers today, the last day of the window, and the day after it.
  - Year rollover: the domain cases `2026-12-31` → `2027-01-02` and `2026-12-01` cases.
  - Current age and calculated fields: [CalculateAgeTests.cs](../../OSDevGrp.OSIntranet.Domain.Tests/Contacts/DateOfBirth/CalculateAgeTests.cs) and the converter tests in [ConvertTests.cs](../../OSDevGrp.OSIntranet.WebApi.Tests/Models/Contacts/ContactModelConverter/ConvertTests.cs), which check the upcoming date and age and the nested `birthday.age`.
- Found the leap-day gap: every upcoming-birthday case with a Feb 29 birth date used a non-leap target year (2026). No case covered a leap target year or a leap-to-non-leap rollover.
- Added four date cases and four age cases to `GetUpcomingBirthday_WhenCalled_ReturnsExpectedDate` and `GetUpcomingBirthday_WhenCalled_ReturnsExpectedAge`:
  - `2000-02-29` from `2027-03-01` → `2028-02-29`, age 28
  - `2000-02-29` from `2028-02-28` → `2028-02-29`, age 28
  - `2000-02-29` from `2028-02-29` → `2028-02-29`, age 28
  - `2000-02-29` from `2028-03-01` → `2029-02-28`, age 29
- Ran `dotnet test` on Domain.Tests with `FullyQualifiedName~Contacts&Category=UnitTest`: 105 passed. Ran BusinessLogic.Tests with `FullyQualifiedName~GetContactWithBirthdayCollectionQueryHandler&Category=UnitTest`: 11 passed.

### Why

AC9 requires the upstream leap-day behavior to be pinned, and the BFF's upcoming birthday age checks depend on that behavior. Feb 29 birthdays are the only inputs where `DateOnly.AddYears` clamps the date, so a target-year case is the only way to catch a regression in that path.

### What worked

The existing test fixtures covered most of the rules without change. The new cases pass on the current implementation, so they document existing behavior rather than changing it.

### What didn't work

Nothing failed. The handler's missing-birthday test looked weak at first, because the mock's default upcoming date is today, which is inside the window. On review it does discriminate: removing the `Birthday != null` filter would include that contact. No change was needed.

### What I learned

`BuildContactMock` returns the same `UpcomingBirthday` from `GetUpcomingBirthday` regardless of `hasBirthday`. A test that uses `hasBirthday: false` only proves the handler's birthday filter if the default upcoming date falls inside the window.

### What was tricky

The handler's window check uses `DateTime.Today` internally, so year rollover at the handler level cannot be tested without a clock abstraction. The rollover arithmetic is covered in the domain tests, and the window check compares `DayNumber` values, so it handles year boundaries the same way.

### What warrants review

- The new age expectations use the existing `Contact.GetUpcomingBirthday` age formula (`upcoming.Year - birth.Year`), so they pin current behavior. Confirm that a contact turning age 28 on Feb 29, 2028 is the intended meaning.

### Future work

- AC9's BFF tests (malformed-entry skipping, ages 0/999/1000, localization, and so on) are separate and belong to later iterations.
- Route-level checks for AC3 and AC4 are still open. They need a decision about reinstating an HTTP test host.
