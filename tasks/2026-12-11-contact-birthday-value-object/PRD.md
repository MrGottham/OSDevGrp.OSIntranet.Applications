# PRD: Contact Birthday Value Object

## Problem

`IContact` exposes birthday data as two loosely related members: `DateTime? Birthday` and `ushort? Age`. The date part of `Birthday` carries a time component that is never meaningful, and `Age` is a derived value that is only computed on the fly. Callers that need the upcoming birthday (see `2026-12-11-expose-bff-contacts`, Iteration 1) must reconstruct the date and age themselves, which duplicates logic in `Contact` and `HomeViewModelConverter`.

## Relevant Codebase

- `OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IBirthday.cs`: already exists, created by `2026-12-11-expose-bff-contacts` Iteration 1. It is a get-only interface with `DateOnly Date` and `ushort Age`. Its only implementation is `OSDevGrp.OSIntranet.Domain/Contacts/UpcomingBirthday.cs`, and it is returned by `IContact.GetUpcomingBirthday(DateOnly today)`. There, `Age` is the age the contact will turn on `Date`, not the current age.
- `OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IContact.cs`: `Birthday` (line 26), `Age` (line 28), `GetUpcomingBirthday` (line 46).
- `OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs`: `GetUpcomingBirthday` (around line 164), `CalculateAge` (around line 284).
- `Birthday` is referenced in about 27 `.cs` files, including persistence (`20200103000_CreateContactSupplements.cs`, `DATE` column as `DateTime`) and `MicrosoftGraphModelConverter.cs` (line 85, `Birthday?.Date.AddHours(12)`).

## Goal

Replace `Birthday` and `Age` on `IContact` with a single `IBirthday` value object that exposes:

- `DateOnly Date`
- `ushort Age`, the current age computed from `Date` at the time of access

Callers read birthday information through one type, and no `DateTime` time-of-day handling is needed for birthdays.

## Open Decisions

These must be resolved before implementation starts:

1. Nullability: should `IContact.Birthday` stay nullable (`IBirthday?`), or should a null-object represent "no birthday"?
2. Storage: keep the `DATE` column as `DateTime` and convert at the mapping boundary, or migrate the column type?
3. Age: computed on access (current behaviour) or stored?
4. MVC scope: does this include migrating `HomeViewModelConverter`'s birthday calculation, or only the domain and persistence layers?
5. `IBirthday.Age` meaning: Iteration 1 defines `Age` as the age the contact will turn on `Date`, which is a future-dated value. Goal and AC 3 define it as the current age. Pick one meaning. If both are needed, the upcoming-birthday result should use a separate type or property name, so the current-age `IBirthday.Age` stays unambiguous.

## User Stories

- As a developer, I read a contact's birthday date and current age through one `IBirthday` value, so I do not recompute them in each caller.
- As a user, contact birthdays are saved and shown exactly as before.

## Acceptance Criteria

1. `IBirthday` is defined in `OSDevGrp.OSIntranet.Domain.Interfaces` with `DateOnly Date` and `ushort Age`.
2. `IContact` no longer exposes `Birthday` (`DateTime?`) or `Age` (`ushort?`). It exposes the birthday value object instead.
3. `Age` is calculated from `Date` against the current date, matching the existing `CalculateAge` result for the same inputs.
4. Persistence and the Microsoft Graph converter round-trip birthdays with no change in stored or sent values.
5. All call sites compile, and `dotnet build OSDevGrp.OSIntranet.Applications.sln` passes.
6. `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"` passes, and tests cover the age calculation at the boundary birthday (today, and the day before).

## Scope

In scope:

- Domain interface and implementation for `IBirthday`.
- Changes to `IContact`, `Contact`, and all call sites that read or write `Birthday` or `Age`.
- Persistence and Graph mapping adjustments required by the type change.

Out of scope:

- The upcoming-birthday query (`IBirthday`, `GetUpcomingBirthday`), which is owned by `2026-12-11-expose-bff-contacts`.
- Changes to the public Web API contract beyond what the type change forces.

## Risks

- The change touches about 27 files and the persistence model. It must be reviewed as a refactor with no behaviour change.
- Changing the `DATE` column type would require an EF migration. Converting at the mapping boundary avoids that.
- Coordinate with `2026-12-11-expose-bff-contacts` so that Iteration 1 does not land on a shape that this refactor then has to undo.
