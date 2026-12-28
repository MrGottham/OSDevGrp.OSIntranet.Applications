# Diary: Close the account summary status date PRD

This entry closes the [status date PRD](../../tasks/2026-12-28-bff-account-summary-status-date/PRD.md). The implementation landed in `111256d7` and `412531aa`. This step maps each acceptance criterion to its evidence and reruns the release gate.

## Step 1: Map acceptance criteria to evidence and run the release gate

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets go

**Interpretation:** Close out the PRD as chosen in the previous suggestion (option A).

**Inferred intent:** Mark the PRD implemented only after the evidence is recorded and the gate is rerun.

### Acceptance criteria

| AC | Evidence |
| --- | --- |
| AC1: Copenhagen and Tokyo send `statusDate=2026-12-28`; account number changes keep the date | Manual React checks in Steps 2 and 5 of the [status date diary](2026-12-28-bff-account-summary-status-date.md). `convertToIsoDateString` and the three summary calls in [PostingJournal.jsx](../../osdevgrp.osintranet.react/src/components/PostingJournal.jsx) use it. |
| AC2: All three BFF routes send `2026-12-28T00:00:00` upstream and return the December 28 balance | [AccountingRouteTests.cs](../../OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/AccountingRouteTests.cs) `GetAccountSummary_WhenStatusDateIsCalendarDate_ReturnsBalanceForThatDate` covers `accounts`, `budgetaccounts` (posted value), and `contactaccounts`. |
| AC3: Omitted values use the local fallback, timestamps keep their calendar day, malformed input returns 400 with no upstream request | Offset, offsetless, UTC, fixed-clock, malformed, and missing-viewer cases in `AccountingRouteTests.cs`. |
| AC4: Journal writes, other accounting requests, BFF signatures, authorization, and response shapes are unchanged | `convertToIsoString` and the write calls are untouched in `PostingJournal.jsx`. Manual check of journal write bodies is recorded in Step 2 of the status date diary. |

### Release gate

- `dotnet test` on `OSDevGrp.OSIntranet.Bff.WebApi.Tests` with `--filter "FullyQualifiedName~AccountingRouteTests"`: 18 of 18 passed.
- `dotnet test` on `OSDevGrp.OSIntranet.Bff.WebApi.Tests` with `--filter "Category=UnitTest"`: 886 of 886 passed.
- `npm run lint` in `osdevgrp.osintranet.react/`: clean.
- `npm run build` in `osdevgrp.osintranet.react/`: succeeded. The chunk-size warning is pre-existing and unrelated to this change.

### What warrants review

The budget route has no single balance. The test uses its status-month `posted` value as the balance. The negative case, where December 27 must not be returned, rests on the fixture's date keying and the assertion. No mutation check was run.

### Future work

- Add a BFF test with a non-UTC `LocalTimeZone` to cover the offset conversion directly.
- Add a React unit test for `convertToIsoDateString` once the frontend has a test runner. The PRD excludes adding one for this change.
