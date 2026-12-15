# PRD: Contact dynamic texts

## Problem

The accounting area builds its display values through the dynamic-text pattern: an `IDynamicTexts` model holds `IValueDisplayer` values, and an `IDynamicTextsBuilder` creates them from a model, a format provider, and static texts. The contact area does not. `UpcomingBirthdayEntry` exposes five `IValueDisplayer` properties, and `UpcomingBirthdaysFeature` builds them inline. The feature also owns the age-formatting helper, the date formatting, and the static-text lookups. The same birthday display logic would have to be copied into any future contact feature that shows birthdays.

## Relevant Codebase

- The contract is in [IDynamicTexts.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/DynamicText/IDynamicTexts.cs) (a marker interface) and [IDynamicTextsBuilder.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/DynamicText/IDynamicTextsBuilder.cs), which has `BuildAsync` for one model and for a collection.
- The base classes are [DynamicTextsBase.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/DynamicText/DynamicTextsBase.cs) and [DynamicTextsBuilderBase.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/DynamicText/DynamicTextsBuilderBase.cs). The builder base provides `GetValueDisplayerAsync` and `GetStatusDateAsync`, which look up a static text and wrap the value in a `ValueDisplayer<TValue>`.
- The accounting pattern is [ContactAccountTexts.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/DynamicText/ContactAccountTexts.cs) (model plus displayers), [ContactAccountTextsBuilder.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/DynamicText/ContactAccountTextsBuilder.cs) (builds the parts in parallel), and [ContactAccountValuesDisplayer.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/DynamicText/ContactAccountValuesDisplayer.cs).
- Builders are registered explicitly in [ServiceCollectionExtensions.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/ServiceCollectionExtensions.cs) (lines 48–53), not by assembly scan.
- The contact birthday logic is in [UpcomingBirthdaysFeature.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdaysFeature.cs). It holds the `DateOfBirth`, `Age`, and `UpcomingBirthday` static-text specifications, the `D` date format, the `AgeAndYears` formatting helper, and the skip rule for missing birthdays and ages outside 0–999.
- [UpcomingBirthdayEntry.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdayEntry.cs) takes the contact plus four `IValueDisplayer` constructor arguments.
- The existing tests are in [UpcomingBirthdaysFeature/ExecuteAsyncTests.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdaysFeature/ExecuteAsyncTests.cs). They assert the entry's displayer labels and values.

## Goal

Move the contact birthday display logic into the dynamic-text pattern used by accounting. A `ContactTexts` model with an `IContactTextsBuilder` builds the labels and values. `UpcomingBirthdaysFeature` keeps fetching, filtering, and ordering, and it delegates display building to the builder. Behavior the React client sees stays the same.

## Acceptance Criteria

1. Add `IContactTexts : IDynamicTexts` and `IContactTextsBuilder : IDynamicTextsBuilder<ContactModel, IContactTexts>` to the `*.Interfaces` project, next to the accounting interfaces.
2. Add `ContactTexts : DynamicTextsBase<ContactModel>` in `Logic/DynamicText`. It exposes `Birthday`, `BirthdayAge`, `UpcomingBirthday`, and `UpcomingBirthdayAge` as `IValueDisplayer`. Each is present only when the matching `BirthdayModel` is present.
3. Add `ContactTextsBuilder : DynamicTextsBuilderBase<ContactModel, IContactTexts>`. It builds the four displayers from static texts with `GetValueDisplayerAsync`. Dates keep the long format (`"D"`). Ages use `AgeAndYears` per value, which moves out of `UpcomingBirthdaysFeature`.
4. Register `IContactTextsBuilder` and `ContactTextsBuilder` in `ServiceCollectionExtensions.cs` beside the accounting builders.
5. `UpcomingBirthdayEntry` takes the contact and an `IContactTexts` instead of four `IValueDisplayer` arguments. Its public property names and their rendered values stay unchanged for existing consumers.
6. `UpcomingBirthdaysFeature` no longer contains the date or age formatting helpers. It still fetches contacts, applies the skip rule, keeps the gateway order, and returns the `StaticTexts` dictionary with the same keys.
7. Builder unit tests follow the existing accounting builder tests. They cover each displayer's label and value, including the Danish long date, `AgeAndYears` per value, and null cases. Each case is written once. The existing feature tests keep passing, with assertions changed only where the entry shape changed.
8. `dotnet build OSDevGrp.OSIntranet.Applications.sln` succeeds. `dotnet test` with `--filter "FullyQualifiedName~Contact&Category=UnitTest"` on `Bff.DomainServices.Tests` passes.

## Scope

### In scope

- Contact birthday display values: `ContactTexts`, `ContactTextsBuilder`, their interfaces, and registration.
- Refactoring `UpcomingBirthdayEntry` and `UpcomingBirthdaysFeature` to use them.

### Out of scope

- `ContactFeature` and `ContactsFeature`. They return static-text dictionaries, not displayers. Moving them is a later decision.
- Changes to the upstream Web API, the generated client, or the React frontend.
- Changing the skip rule or the static-text keys.

## Dependencies and Risks

- The contacts PRD (`tasks/2026-12-11-expose-bff-contacts`) defines the upcoming birthdays feature. This PRD changes its internal structure, so that PRD's endpoint behavior must stay the same.
- Changing the `UpcomingBirthdayEntry` constructor affects every caller. Check the BFF Web API for mapping code that reads the entry's properties.
- Moving age formatting into the builder must keep the per-entry `AgeAndYears` call. Using the per-response specification would throw `FormatException`, because `"{0} år"` needs one argument.

## Delivery

- Build the solution, then run the focused `Contact` unit tests from AC8.
- Add a diary entry under `docs/diary/` when the work is complete.

## Open Questions

1. Scope: is birthday only enough (this PRD), or should `ContactFeature` and `ContactsFeature` also move to displayers?
2. Where should the skip rule live: in `ContactTextsBuilder`, which would return null for an invalid contact, or in the feature as today?
3. Naming: `IContactTexts` and `IContactTextsBuilder`, or something more specific such as `IContactBirthdayTexts`?
