# PRD: Show account summaries for the selected posting date

**Status:** Implemented. Closed out in [the closeout diary](../../docs/diary/2026-12-28-bff-account-summary-status-date-closeout.md).

## Problem

When a user changes the posting date or an account number in the posting journal, the balance preview can come from the previous day. React turns browser-local midnight into a UTC timestamp: December 28, 2026 becomes `2026-12-27T23:00:00.000Z` in Copenhagen and `2026-12-27T15:00:00.000Z` in Tokyo. The BFF uses the date written in the timestamp, so both requests select December 27. Converting to the BFF's time zone would fix the Copenhagen example but would still select December 27 for Tokyo when the BFF runs in Copenhagen.

## Goal

Show the balance for the calendar date selected in React on all three posting journal summary lookups, regardless of the browser or server time zone. Keep the BFF API signatures and upstream Web API behavior unchanged.

## Relevant Codebase

- [PostingJournal.jsx](../../osdevgrp.osintranet.react/src/components/PostingJournal.jsx#L90) uses [DateHelper](../../osdevgrp.osintranet.react/src/helpers/DateHelper.jsx) to send a UTC ISO timestamp for account, budget account, and contact account summary lookups. The same timestamp formatter is also used for journal writes.
- The [BFF accounting controller](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Accounting/AccountingController.cs#L129) binds the optional `statusDate` as `DateTimeOffset?`. Its [resolver](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Accounting/AccountingController.cs#L318) takes the supplied calendar date without a time-zone conversion and is shared by other actions.
- The [accounting gateway](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/AccountingGateway.cs#L52) passes the resolved date to the generated upstream client. The client currently writes the query date [without an offset](../../OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs#L980), so verify the calendar day at the upstream boundary, not just in the BFF controller.

## Proposed Behavior

React owns the selected calendar date and sends it as `statusDate` for these three lookups. Add `convertToIsoDateString(date)` to [DateHelper.jsx](../../osdevgrp.osintranet.react/src/helpers/DateHelper.jsx) to produce an ISO 8601 calendar date (`YYYY-MM-DD`, with no time or offset) from the selected date's local year, month, and day. Zero-pad the month and day. Do not truncate `toISOString()`: that would use the UTC date instead.

Use the new helper only for the three summary lookups in [PostingJournal.jsx](../../osdevgrp.osintranet.react/src/components/PostingJournal.jsx). [AccountingService.jsx](../../osdevgrp.osintranet.react/src/services/AccountingService.jsx) already passes the string through as `statusDate` and needs no change. Keep `convertToIsoString(date)` unchanged for journal writes. The BFF forwards the supplied calendar day without projecting it into a time zone.

Date-only input is already accepted by the BFF, so the expected fix is limited to React and regression tests. An omitted `statusDate` still uses the BFF's current local date. Existing timestamp callers retain the current behavior: the BFF uses the calendar date written in the supplied timestamp. In particular, the old `2026-12-27T23:00:00.000Z` request still selects December 27; the BFF cannot recover the browser's selected date from that value alone.

## Scope

- In scope: React's posting journal preview requests and regression tests for the three BFF `GET` routes under `/api/accounting/{accountingNumber}`: `/accounts/{accountNumber}/summary`, `/budgetaccounts/{accountNumber}/summary`, and `/contactaccounts/{accountNumber}/summary`.
- Out of scope: changing journal write payloads, the accounting overview and its summary, the shared BFF date resolver, upstream Web API or generated-client changes, and new time-zone settings.

## Acceptance Criteria

1. Selecting December 28, 2026 in either Copenhagen or Tokyo makes all three React lookups send `statusDate=2026-12-28`. Changing an account number refreshes its preview for the same selected date.
2. For that input, all three BFF routes send `statusDate=2026-12-28T00:00:00` upstream (decoded) and return the December 28 balance, not the December 27 balance. The BFF's time zone does not affect the supplied date.
3. Omitted values retain the existing local-date fallback, and accepted timestamps retain their existing calendar-day behavior. For an authorized caller, a malformed value still yields HTTP 400 without an upstream request.
4. Only the React summary query values change. The journal write payloads, other accounting requests, BFF routes and parameter names/types, authorization, and response shapes stay unchanged.

## Test Strategy

### What to verify at each layer

1. **Manual React verification:** Use a test accounting environment with valid account, budget account, and contact account numbers and known balances for adjacent dates. No automated React tests or new frontend test tooling are required.
   - Set the browser time zone to `Europe/Copenhagen`, reload the posting journal, and open the Network panel. Before the fix, reproduce the bug by selecting December 28, 2026 and observing `statusDate=2026-12-27T23:00:00.000Z` in a summary request.
   - After the fix, repeat in `Europe/Copenhagen` and `Asia/Tokyo`, reloading after each time-zone change. Select December 28, 2026 and verify all three summary requests send `statusDate=2026-12-28` and the previews show the balance for that day. Change an account number and verify the refreshed lookup keeps the selected date.
   - Spot-check a summer month boundary (July 1, 2026) and a single-digit month/day (January 5, 2026) for rollover and zero-padding. If those dates are outside the journal's allowed range, use equivalent valid dates. On a disposable journal line, inspect the add and edit request bodies and confirm `postingDate` still uses the existing UTC timestamp format.
2. **BFF HTTP contract tests:** Use the [existing test host](../../OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/WebApiHostFactory.cs) as a starting point. Keep the real query feature, gateway, and generated client; replace only the upstream transport with a recording handler, following the [client test helper](../../OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests/WebApiClient/WebApiClientTestHelper.cs). Use a test identity with the necessary accounting permissions and no live services.
   - Send `statusDate=2026-12-28` to each route. Assert HTTP 200, the matching upstream account path, the exact decoded upstream value `2026-12-28T00:00:00`, and the December 28 balance in the existing response field. Return distinct upstream balances for December 27 and 28, keyed by the date actually requested.
   - On one route, verify compatibility: the old UTC timestamp selects December 27, `2026-12-28T00:00:00%2B01:00` selects December 28, and an accepted offsetless timestamp such as `2026-12-28T12:34:56` selects December 28. With a fixed clock, verify an omitted value uses the BFF's local date. For malformed input and an identity missing viewer permission, verify rejection and zero upstream requests.
3. **Release gate:** Record the manual React results for both time zones, including the observed request dates and preview balances. The BFF contract tests should already pass against the unchanged backend; run them before relying on date-only input. If they reveal a difference, revisit the transport proposal rather than changing the shared resolver. Run the focused BFF `UnitTest` cases and frontend lint and build before release.
