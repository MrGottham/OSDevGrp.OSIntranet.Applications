# Diary: Auditing BFF upcoming birthday tests for expose-BFF-contacts

This iteration audits the BFF half of acceptance criterion 9 of the [expose-BFF-contacts PRD](../../tasks/2026-12-11-expose-bff-contacts/PRD.md) against the upcoming birthday feature. It fills two gaps in the feature tests and changes no production code.

## Step 1: Audit the BFF upcoming birthday feature tests

**Author:** main

### Prompt Context

**Verbatim prompt:** "Anything we can do about AC9"
**Interpretation:** Find the BFF-side AC9 items that lack tests and fill them in the existing test files.
**Inferred intent:** Close the BFF half of AC9 so the upcoming birthday behavior is pinned at the feature level, not only upstream.

### What I did

- Compared the AC9 BFF items with [ExecuteAsyncTests.cs](../../OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdaysFeature/ExecuteAsyncTests.cs).
- Already covered: ages 0 and 999 kept; ages -1 and 10/1000 skipped; a missing birthday or upcoming birthday skipped; order preserved; texts built by `ContactTextsBuilder`.
- Added `TestCase(1000, 10)` to the current-age out-of-range test. The 1000 boundary was previously tested only on the upcoming-age side.
- Added `ExecuteAsync_WhenContactsContainMalformedEntries_ReturnsValidEntriesInOrder`. It mixes valid entries with a contact without a birthday and a contact with an out-of-range age, then checks that only the valid entries remain, in order. Earlier tests exercised malformed entries and ordering separately, but not together.
- Ran `dotnet test` on Bff.DomainServices.Tests with `FullyQualifiedName~UpcomingBirthdaysFeature&Category=UnitTest`: 30 passed.

### Why

AC9 requires the BFF to skip malformed entries and keep order without losing valid ones. A mixed-input test shows the filter removes only the bad entries, which the single-case tests do not show.

### What worked

The feature's `IsValid` filter already handled every case. The new tests pass without production changes.

### What I left alone

- Gateway error translation, localization and long-date formatting, the authenticated index label, and controller `withinDays` validation were not re-audited in this step. They belong to later iterations or need their own review.

### What warrants review

- The 1000 current-age case relies on `ContactRuleSetSpecifications.AgeMaximumValue` being 999 (`Bff.DomainServices.Interfaces/Logic/Validation/ContactRuleSetSpecifications.cs:5-6`). If that limit changes, both the valid and invalid age tests need updating.

### Future work

- Route-level checks for AC3 and AC4 are still open. They need a decision about reinstating an HTTP test host.
- The PRD's manual-verification decision is still open.
