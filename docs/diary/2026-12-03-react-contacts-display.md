# Diary: React Contacts display for contacts user info (AC 6)

Iteration A from the contacts user-info task. It adds the Contacts permission entry and the Contacts card with the default country code to the React user-info page. It changes no BFF code. The task PRD is at `/tasks/2026-12-01-contacts-user-info/PRD.md`. The backend steps are in `/docs/diary/2026-12-01-contacts-user-info.md`, the DTO tests are in `/docs/diary/2026-12-03-webapi-dto-mapping-tests.md`, and the Microsoft token risk is in `/docs/diary/2026-12-03-contacts-microsoft-token-risk.md`.

## Step 1: Planning iteration A and confirming the plan

**Author:** main

### Prompt Context

**Verbatim prompt:** "Lets make a plan for iteration A"
**Interpretation:** Read the four React files the change touches, then write a plan for the three-file React change and its verification.
**Inferred intent:** Agree on the exact React change before editing, since the user had already chosen iteration A.

### What I did
- Read [UserInfo.jsx](/osdevgrp.osintranet.react/src/components/UserInfo.jsx), [AuthorizationHelper.jsx](/osdevgrp.osintranet.react/src/helpers/AuthorizationHelper.jsx), [StaticTextHelper.jsx](/osdevgrp.osintranet.react/src/helpers/StaticTextHelper.jsx), and [SecurityService.jsx](/osdevgrp.osintranet.react/src/services/SecurityService.jsx).
- Wrote a plan covering the helper methods, the two Contacts entries in `UserInfo.jsx`, and the verification steps.
- Asked for approval with a boolean form. The answer was `false`, so no edits were made.

**Verbatim prompt:** "Show me the plan"
**Interpretation:** Repeat the plan in the chat so the user can read it.
**Inferred intent:** Review the plan before deciding whether to build it.

- Showed the plan again. No edits were made.

**Verbatim prompt:** "Let implement the plan"
**Interpretation:** Go ahead with the plan as written.
**Inferred intent:** Make the three React edits and verify them.

### Why
The user had already picked iteration A, so the open question was the exact shape of the change. Reading the four files first kept the plan aligned with the existing `hasCommonDataAccess` pattern and the `getPermissionContent` and `getFinancialManagementContent` layout.

### What worked
- The existing helper methods gave a clear template for `hasContactsAccess`, and `getStaticTextByKey` covered both new text keys without new code.
- Reading the whole `UserInfo.jsx` before planning showed where the Contacts card fits, between the Permissions and Financial Management cards.

### What didn't work
- The first approval prompt used a boolean form with `default: true`. The user answered `false`, which declined the build. The prompt did not say what a `false` answer meant. The next turn had to ask what to change, so the planning round took one extra exchange. No edit was lost, because none had been made.

### What I learned
- The BFF response already carries `hasContactsAccess` and `defaultCountryCode`, so this iteration needs no API or DTO change.

### What was tricky
- The plan had to match the PRD's wording exactly: "Primær landekode" as a label, with the value on its own line, and a label-only card when no code is set.

### What warrants review
- [UserInfo.jsx](/osdevgrp.osintranet.react/src/components/UserInfo.jsx): where the Contacts entry and card are placed relative to the existing cards.

### Future work
- None from this step.

## Step 2: Implementing the React Contacts display

**Author:** main

### Prompt Context

**Verbatim prompt:** "Let implement the plan"
**Interpretation:** Make the three planned React edits, then run lint and build.
**Inferred intent:** Deliver AC 6 of the PRD for the React side, with no BFF changes.

### What I did
- [AuthorizationHelper.jsx](/osdevgrp.osintranet.react/src/helpers/AuthorizationHelper.jsx): added `hasContactsAccess(userInfo)`, which returns true only when `userInfo.hasContactsAccess === true`.
- [StaticTextHelper.jsx](/osdevgrp.osintranet.react/src/helpers/StaticTextHelper.jsx): added `getContactsText` (key `Contacts`) and `getDefaultCountryCodeText` (key `DefaultCountryCode`).
- [UserInfo.jsx](/osdevgrp.osintranet.react/src/components/UserInfo.jsx):
  - Added a "Kontakter" entry with a check icon, placed before the Financial Management entry in the Permissions card. It shows only with Contacts access.
  - Added `getContactsContent` as a card between the Permissions and Financial Management cards. It shows the label "Primær landekode", then the code on its own line in bold.
  - Added `getDefaultCountryCodeContent`, which renders nothing when the code is null, undefined, or empty.
- Ran `npm run lint` (passed) and `npm run build` (passed). The chunk-size warning was already there.
- `git status` showed only the three React files modified, with 48 added lines and no deletions.

### Why
AC 6 needs the React page to show the Contacts access and the configured country code. The BFF already sends both values, so the work is limited to the React side.

### What worked
- Reusing the `getPermissionContent` and `Card` pattern kept the new markup consistent with the existing cards.
- Lint and build passed on the first run, with no changes needed after the edits.

### What didn't work
- Nothing failed in the edits or in lint and build.

### What I learned
- The frontend has no tests (`package.json` has no test script), so lint and build are the only automated checks. The access-state behavior needs a manual check in a signed-in session.

### What was tricky
- The no-code case needs its own handling. The label card must still show when `defaultCountryCode` is null, so the value part is a separate helper that renders nothing rather than the whole card.

### What warrants review
- [UserInfo.jsx](/osdevgrp.osintranet.react/src/components/UserInfo.jsx): `getContactsContent` and `getDefaultCountryCodeContent`, and their placement in the Permissions column.
- [AuthorizationHelper.jsx](/osdevgrp.osintranet.react/src/helpers/AuthorizationHelper.jsx): `hasContactsAccess` must return false when `hasContactsAccess` is absent.
- Manual check still open, in a signed-in session:
  1. Access with a country code: "Kontakter" in Permissions, and the Contacts card with the code.
  2. Access without a country code: the Contacts card with the label only.
  3. No access: no Contacts entry and no Contacts card.

### Future work
- The manual check of the three states above is still open. It needs a fresh sign-in.
- Iteration A closes AC 6, the last open acceptance criterion in the PRD, once the manual check is done.
