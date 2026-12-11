# PRD: Contact Birthday Value Object

## Problem

`IContact` exposes the date of birth and current age as two loosely related members: `DateTime? Birthday` and `ushort? Age`. A contact's date of birth is a calendar date, but the domain currently allows it to carry a time of day. Current age is derived from the date of birth and is not stored.

## Relevant Codebase

- `IBirthday` already exposes get-only `DateOnly Date` and `ushort Age`. Its existing implementation, `UpcomingBirthday`, is used by `IContact.UpcomingBirthday` and `IContact.GetUpcomingBirthday(DateOnly today)`.
- The upstream upcoming-birthday work from [Expose BFF contacts, Iteration 1](../2026-12-11-expose-bff-contacts/PRD.md) is already in place. The MVC home converter and Web API map the shared result; they do not independently calculate the occurrence or age.
- `DateOfBirth.CalculateAge(DateOnly today)` is internal and is tested through `InternalsVisibleTo`. `DateOfBirth.Age` computes current age against `DateTime.Today`. Contact supplements use a nullable SQL `DATE` mapped as `DateTime?`; the Microsoft Graph converter sends birthdays at noon.

## Goal

Replace the existing `IContact.Birthday` and standalone `IContact.Age` with a get-only `IBirthday Birthday`, which may be absent, initialized only through `SetBirthday(DateTime?)`, which is the single mutation path. Keep `IBirthday` as the shared, read-only interface for both date-of-birth and upcoming-birthday values. The supplying member determines what the two properties mean:

| Supplying member | `DateOnly Date` | `ushort Age` |
| --- | --- | --- |
| `IContact.Birthday` | Date of birth | Current age, calculated on access using the server's local calendar date |
| `IContact.UpcomingBirthday` / `GetUpcomingBirthday(today)` | Date of the upcoming occurrence | Age the contact will turn on that occurrence; fixed when the result is calculated |

Both values are absent when the contact has no date of birth. Document the two meanings at the supplying members. Callers must not substitute an upcoming-birthday result for the contact's date of birth.

In the backend Web API, change `ContactModel.Birthday` from `DateTime?` to a nullable `BirthdayModel` and remove the top-level `ContactModel.Age`. Reuse the same `BirthdayModel` already used by `UpcomingBirthday`, without renaming its fields. For example:

```json
{
  "birthday": { "birthday": "1990-06-15", "age": 35 },
  "upcomingBirthday": { "birthday": "2026-06-15", "age": 36 }
}
```

The two dates are date-only strings (`YYYY-MM-DD`). When there is no date of birth, both properties are null.

## Compatibility

- Keep the nullable SQL `DATE` column, its existing EF mapping, and the rules for applying a contact supplement. Convert at the mapping boundary; no schema migration.
- The new `birthday` object and removal of the top-level `age` are intentional breaking Web API changes. Preserve the birth date's calendar day without a time-zone shift; leave `upcomingBirthday` and unrelated fields unchanged. Regenerate the Web API client and update affected consumers in the same change.
- Keep Microsoft Graph's outbound noon convention and preserve nulls and calendar dates on round-trip. Inbound Graph birthdays are normalized to midnight on read, so any time component is dropped. This is accepted, because the domain stores only the date, and it was verified against a real Graph response by manual testing.
- In MVC, map `IContact.Birthday.Date` (or null when no birthday is recorded) to the existing `DateTime?` contact form field. On create and update, preserve the submitted calendar date or absence through the existing command flow. Keep form binding, validation, and display formatting unchanged. MVC uses the domain value, not the Web API's `BirthdayModel`.
- The MVC upcoming-birthday page continues to use `IContact.UpcomingBirthday.Date` and `.Age`; it must not display the current age in place of the age on the upcoming occurrence.
- Preserve existing current-age and upcoming-birthday rules independently. For a Feb 29 birth date in a non-leap year, current age still increments on March 1, while the upcoming occurrence can fall on Feb 28.

## User Stories

- As a developer, I read a contact's birthday date and current age through one `IBirthday` value, so I do not recompute them in each caller.
- As a user, contact birthdays are saved and shown exactly as before.

## Acceptance Criteria

1. `IContact.Birthday` returns a date-of-birth value or null. It is set only through `SetBirthday(DateTime?)`, and `IContact` no longer exposes standalone `Age`. Both birthday results use the existing get-only `IBirthday` interface with the meanings documented above.
2. Deterministic tests verify `DateOfBirth.CalculateAge(today)` on the day before the birthday, on the birthday, and across Feb 28 and March 1 for a Feb 29 birth date in a non-leap year. `Age` itself is not tested deterministically because it reads `DateTime.Today`. An upcoming-birthday test shows that, before an occurrence, its age can differ from current age. Contacts without a date of birth still have neither value.
3. Tests verify that persistence keeps the same date and nulls and Graph still sends the same date at noon. Web API response tests verify the nested date-only `birthday` and current age, the absence of a top-level `age`, unchanged `upcomingBirthday` output, and nulls for a contact without a birth date.
4. MVC mapping tests cover a recorded and a missing birth date when displaying and saving a contact. The upcoming-birthday query window, result semantics, and MVC presentation remain unchanged. Existing upcoming-birthday tests still pass.
5. `dotnet build OSDevGrp.OSIntranet.Applications.sln` and `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"` pass.

## Status

- Criteria 1 and 2 are covered by the domain changes and unit tests. Criterion 3's Web API response behavior (nested `birthday`, no top-level `age`, unchanged `upcomingBirthday`, nulls) was closed by manual testing. The automated persistence and Graph tests are deferred.
- Criteria 3 (Web API, persistence, and Graph parts) and 4 were closed by manual verification of all PRD areas, not by automated tests, as confirmed by the user. MVC mapping for recorded and missing birth dates (criterion 4) was also confirmed by manual testing. The Graph midnight read-back was also confirmed by manual testing against a real Graph response. See [the manual verification diary](../../docs/diary/2026-12-11-contact-birthday-manual-verification.md).
- Criterion 5 passed: the solution build succeeded with 0 warnings and 0 errors, and the `Category=UnitTest` suite passed in every test project.

## Scope

In scope:

- A date-of-birth implementation of `IBirthday`, changes to `IContact` and `Contact`, and migration of affected birthday and current-age callers, including MVC and Web API mappings.
- The persistence and Graph conversions required by the domain type change.
- The backend Web API response change, generated client update, and migration of affected consumers.

Out of scope:

- Changes to upcoming-birthday calculation, filtering, public response shape, or BFF behavior. Adapt the calculation's input to `Birthday.Date` without changing its result.
- Database migrations, unrelated Web API schema changes, and UI redesign.

## Delivery

Deliver one end-to-end change: introduce the date-of-birth value, switch the domain contract and migrate its consumers together, then verify the age rules and boundary mappings. Domain age tests and Web API response tests run as focused unit tests without live MySQL or Graph access. The persistence, Graph, and MVC boundary tests were deferred in favor of manual verification (see Status), and the solution build and unit suite provide the final check.
