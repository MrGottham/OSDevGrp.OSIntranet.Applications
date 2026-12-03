# Contacts user info: React state check

Closeout for `tasks/2026-12-01-contacts-user-info/PRD.md`.

## Result

Manual check of the Contacts display, one result per state:

| State | Expected | Result |
| --- | --- | --- |
| Access with a country code | Contacts entry in Permissions; card shows the country code on its own line | Passed |
| Access without a country code | Contacts card shows the label only, no value line | Passed |
| No Contacts access | No Contacts entry in Permissions and no Contacts card | Passed |

## Audit

- AC 7 test coverage: all new and changed tests use one assertion per method. The four multi-assert methods flagged in the audit (three `ThrowsInvalidOperationException*` tests and the token expiry cookie test) predate this task and were left unchanged.
- PRD out-of-scope sentence split so the BFF note no longer runs into the React tests item.
