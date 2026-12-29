# PRD: Contact dynamic texts

## Problem

The accounting area builds its display values through the dynamic-text pattern: an `IDynamicTexts` model holds `IValueDisplayer` values, and an `IDynamicTextsBuilder` creates them from a model, a format provider, and static texts. `UpcomingBirthdaysFeature` instead builds the four birthday displayers inline. `ContactFeature` returns the raw contact and static texts but has no reusable birthday displayers. Unlike an upcoming birthday entry, a contact detail can have either or both birthday models missing.

## Relevant Codebase

- The contract is in [IDynamicTexts.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/DynamicText/IDynamicTexts.cs) (a marker interface) and [IDynamicTextsBuilder.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/DynamicText/IDynamicTextsBuilder.cs), which has `BuildAsync` for one model and for a collection.
- The base classes are [DynamicTextsBase.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/DynamicText/DynamicTextsBase.cs) and [DynamicTextsBuilderBase.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/DynamicText/DynamicTextsBuilderBase.cs). The builder base provides `GetValueDisplayerAsync` and `GetStatusDateAsync`, which look up a static text and wrap the value in a `ValueDisplayer<TValue>`.
- The accounting pattern is [ContactAccountTexts.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/DynamicText/ContactAccountTexts.cs) (model plus displayers), [ContactAccountTextsBuilder.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/DynamicText/ContactAccountTextsBuilder.cs) (builds the parts in parallel), and [ContactAccountValuesDisplayer.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/DynamicText/ContactAccountValuesDisplayer.cs).
- Builders are registered explicitly in [ServiceCollectionExtensions.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/ServiceCollectionExtensions.cs) (lines 48–53), not by assembly scan.
- The contact birthday logic is in [UpcomingBirthdaysFeature.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdaysFeature.cs). It holds the `DateOfBirth`, `Age`, and `UpcomingBirthday` static-text specifications, the `D` date format, the `AgeAndYears` formatting helper, and the skip rule for missing birthdays and ages outside 0–999.
- [UpcomingBirthdayEntry.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdayEntry.cs) takes the contact plus four `IValueDisplayer` constructor arguments.
- [ContactFeature.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/Contact/ContactFeature.cs) returns the raw contact and static texts in [ContactResponse.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/Contact/ContactResponse.cs).
- The existing tests are in [UpcomingBirthdaysFeature/ExecuteAsyncTests.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdaysFeature/ExecuteAsyncTests.cs). They assert the entry's displayer labels and values.

## Goal

Share localized birthday displayers between upcoming birthday entries and contact detail through `IContactTexts` and `IContactTextsBuilder`. Contact detail can represent missing birthdays; the upcoming birthdays feature keeps its stricter eligibility rules. No HTTP contract or React behavior changes in this slice.

## Acceptance Criteria

1. Add `IContactTexts : IDynamicTexts` and `IContactTextsBuilder : IDynamicTextsBuilder<ContactModel, IContactTexts>` to the `*.Interfaces` project, next to the accounting interfaces. `IContactTexts` exposes only `Birthday`, `Age`, `UpcomingBirthday`, and `UpcomingAge`, all typed `IValueDisplayer?`.
2. Add `ContactTexts : DynamicTextsBase<ContactModel>, IContactTexts` in `Logic/DynamicText`. If `ContactModel.Birthday` is absent, `Birthday` and `Age` are null. If `ContactModel.UpcomingBirthday` is absent, `UpcomingBirthday` and `UpcomingAge` are null. The pairs are independent; the builder returns a non-null `IContactTexts` even when both pairs are absent. Do not invent dates or ages or fall back from one pair to the other.
3. Add `ContactTextsBuilder : DynamicTextsBuilderBase<ContactModel, IContactTexts>`. Use `GetValueDisplayerAsync` to build displayers for each present pair from its own upstream date and age, without recalculating either. The date labels are `DateOfBirth` and `UpcomingBirthday`, respectively, and both date values use the request culture's long date format (`"D"`). Both age labels are `Age`; resolve `AgeAndYears` separately for each present age, passing that age as the sole formatting argument. `AgeAndYears` is a value template, not a key in either response's `StaticTexts` dictionary.
4. Register `IContactTextsBuilder` and `ContactTextsBuilder` in `ServiceCollectionExtensions.cs` beside the accounting builders.
5. `UpcomingBirthdayEntry` takes the contact and an `IContactTexts` instead of four `IValueDisplayer` arguments. It still exposes the same four non-null displayer properties with the same names, labels, and rendered values; nullable displayers are part of the shared contract, not the emitted entry contract.
6. `UpcomingBirthdaysFeature` calls the builder only after applying its existing skip rule: both birthday models must be present and both ages must be within 0–999 inclusive, using `ContactRuleSetSpecifications`. It skips invalid entries without logging, preserves relative gateway order, and returns the same `StaticTexts` keys. It no longer formats dates or ages.
7. `ContactFeature` uses the same builder with the request format provider and cancellation token. `ContactResponse` exposes the resulting non-null `IContactTexts` as `DynamicTexts`, alongside the existing raw `Contact`, matching `AccountingIdentificationResponseBase`. Its `StaticTexts` dictionary retains all existing keys and adds `DateOfBirth`, `Age`, and `UpcomingBirthday`, even when birthday data is missing. A contact without birthday data is still returned normally, with null displayers for the missing pairs. The upcoming birthdays skip rule does not apply to contact detail.
8. Builder tests cover all four labels and rendered values using Danish long dates and distinct current and upcoming ages. Exercise the parameterized Danish `AgeAndYears` template so missing arguments or swapped ages fail the test. Cover both models present, either model missing, and both missing. Upcoming birthday feature tests verify filtering before building, preserved order, and unchanged entry and static-text behavior. Contact detail feature tests verify that the built texts are returned alongside the raw contact and that `StaticTexts` includes the three birthday labels even for a contact with no birthday data. Keep detailed formatting checks in the builder tests rather than duplicating them in both feature suites.
9. `dotnet build OSDevGrp.OSIntranet.Applications.sln` and `dotnet test OSDevGrp.OSIntranet.Bff.DomainServices.Tests/OSDevGrp.OSIntranet.Bff.DomainServices.Tests.csproj --filter "FullyQualifiedName~Contact&Category=UnitTest"` succeed.

## Scope

### In scope

- Contact birthday display values: `ContactTexts`, `ContactTextsBuilder`, their interfaces, and registration.
- Using the shared builder in `UpcomingBirthdaysFeature` and `ContactFeature`, and exposing its results through `UpcomingBirthdayEntry` and `ContactResponse`.

### Out of scope

- `ContactsFeature` and displayers for non-birthday fields.
- Changes to BFF HTTP endpoints or DTOs, the upstream Web API, the generated client, or the React frontend.
- Changing the upcoming birthdays skip rule or its response static-text keys.

## Dependencies and Risks

- This slice provides birthday displayers in the BFF domain-service responses only; it does not change HTTP responses. The [BFF contacts PRD](../2026-12-11-expose-bff-contacts/PRD.md) owns mapping those displayers to DTOs and defining and testing the serialized HTTP contract.
- **Constructor compatibility:** The only current in-repository construction sites are `UpcomingBirthdaysFeature` and `ContactFeature`, respectively. Update both in the same slice and check for new callers before changing the constructors. Preserve existing readable properties and their semantics; use the solution build to catch stale constructor calls and the feature tests to verify the response behavior.
- **Parameterized age formatting:** Resolving `AgeAndYears` as a response-wide label would omit the argument required by `"{0} år"` and can throw `FormatException`. Keep `Age` as the response label and resolve `AgeAndYears` only in the builder for each present age. AC8 guards against missing formatting arguments and reuse of the wrong age.
- **Naming:** The contact texts use the accounting naming: `DynamicTexts` for the response property and `Age`/`UpcomingAge` for the age displayers. The earlier `Texts`, `BirthdayAge`, and `UpcomingBirthdayAge` names are not used.

## Delivery

- Deliver the builder, both feature integrations, and regression tests in one reviewable slice.
- Build the solution, then run the focused `Contact` unit tests from AC9.
- Add a diary entry under `docs/diary/` when the work is complete.
