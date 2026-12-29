# Diary: Close out contacts user info

This entry records the closeout of the [contacts user-info PRD](../../tasks/2026-12-01-contacts-user-info/PRD.md). The implementation and verification steps are in the diaries listed under Future work below.

## Step 1: Confirm every acceptance criterion has a recorded result

**Author:** main

### What I did

- Checked each acceptance criterion against its diary entry:
  - AC 1 (claims and sign-in allowlist), AC 2 (`HasContactsAccess` and `HasMicrosoftToken`), and AC 3 (`GetDefaultCountryCode` and the model): [2026-12-01-contacts-user-info.md](./2026-12-01-contacts-user-info.md).
  - AC 4 (DTO mapping and validation tests): [2026-12-03-webapi-dto-mapping-tests.md](./2026-12-03-webapi-dto-mapping-tests.md).
  - AC 5 and AC 6 (React display and manual check with access, no code, and no access): [2026-12-03-react-contacts-display.md](./2026-12-03-react-contacts-display.md) and [2026-12-03-contacts-react-verification.md](./2026-12-03-contacts-react-verification.md).
  - AC 7 (focused tests): [2026-12-03-contacts-react-state-check.md](./2026-12-03-contacts-react-state-check.md) and the missing-token tests in [2026-12-21-contacts-missing-microsoft-token-verification.md](./2026-12-21-contacts-missing-microsoft-token-verification.md).
- Checked the risks. The Microsoft token scope question is resolved: the ID token carries the claim, the access token reached Contacts with it, and the scope is unchanged ([2026-12-03-contacts-microsoft-token-risk.md](./2026-12-03-contacts-microsoft-token-risk.md)). The country-code value was verified with a fresh sign-in (`defaultCountryCode: "DK"`). The signature-less token read is an accepted decision ([2026-12-03-contacts-token-signature-decision.md](./2026-12-03-contacts-token-signature-decision.md)).
- Confirmed the working tree is clean and the solution builds with 0 errors.
- Ran the full unit suites with `Category=UnitTest`: `OSDevGrp.OSIntranet.Bff.DomainServices.Tests` 2363 of 2363 and `OSDevGrp.OSIntranet.Bff.WebApi.Tests` 880 of 880.

### Why

The PRD has no status field, so the diaries are the completion record. Recording each criterion against its evidence shows nothing is open before the task is closed.

### What worked

- Every criterion maps to committed code or a recorded manual or automated check. No code or PRD text needed to change.

### What didn't work

- Nothing failed.

### What warrants review

- The React Contacts display was verified manually, not with automated tests. This matches AC 7 and the PRD's out-of-scope list (automated React tests).

### Future work

- `TODO.md` may still describe the contacts 404 mapping as opt-in. That is outside this task and was left for a separate change, as recorded in [2026-12-21-expose-bff-contacts-closeout.md](./2026-12-21-expose-bff-contacts-closeout.md).
