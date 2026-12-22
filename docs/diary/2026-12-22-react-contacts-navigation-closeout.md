# Diary: Close the React Contacts navigation PRD

This entry closes the [React Contacts navigation PRD](../../tasks/2026-12-21-react-contacts-navigation/PRD.md). The PRD has no status field, so this entry is the completion record, following [2026-12-22-bff-webapi-host-tests-closeout.md](./2026-12-22-bff-webapi-host-tests-closeout.md).

## Step 1: Record the PRD closeout

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets make a commit and close the PRD
**Interpretation:** Commit the finished React work and the iteration-3 diary, then write the PRD's completion record.
**Inferred intent:** Finish the PRD in the repository history so the next iteration starts from a clean state.

### What I did

- Re-ran `npm run lint` in [osdevgrp.osintranet.react/](../../osdevgrp.osintranet.react/) on the staged working tree. It passed with no output.
- Committed the React placeholders, the navigation, routing, and Home changes, and the iteration-3 diary together.
- Wrote this entry to map each acceptance criterion to its evidence.

### Why

The PRD's delivery rule asks for a diary entry when the work is complete. The React acceptance criteria were delivered in iteration 3, and the BFF criteria in iterations 1 and 2. This entry collects the evidence in one place.

### What worked

- Lint passed on the final state, and the earlier build passed after every change.
- The user confirmed the manual AC8 matrix (all three rows OK) and the birthdays-route heading.

| Acceptance criteria | Evidence |
| --- | --- |
| AC1 | [`UserInfoProvider`](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/UserInfo/UserInfoProvider.cs) and [iteration 1](./2026-12-21-react-contacts-navigation-iteration-1.md) |
| AC2 | [`UserInfoDto`](../../OSDevGrp.OSIntranet.Bff.WebApi/Shared/Dtos/UserInfoDto.cs) and [iteration 2](./2026-12-22-react-contacts-navigation-iteration-2.md) Step 1 |
| AC3 | [AuthorizationHelper.jsx](../../osdevgrp.osintranet.react/src/helpers/AuthorizationHelper.jsx) and [iteration 3](./2026-12-22-react-contacts-navigation-iteration-3.md) Step 1 |
| AC4 | [Main.jsx](../../osdevgrp.osintranet.react/src/components/Main.jsx) and [Contacts.jsx](../../osdevgrp.osintranet.react/src/components/Contacts.jsx), [Contact.jsx](../../osdevgrp.osintranet.react/src/components/Contact.jsx), [UpcomingBirthdays.jsx](../../osdevgrp.osintranet.react/src/components/UpcomingBirthdays.jsx) |
| AC5 | [Navigation.jsx](../../osdevgrp.osintranet.react/src/components/Navigation.jsx) and [iteration 3](./2026-12-22-react-contacts-navigation-iteration-3.md) Step 1 |
| AC6 | [Home.jsx](../../osdevgrp.osintranet.react/src/components/Home.jsx) and [iteration 3](./2026-12-22-react-contacts-navigation-iteration-3.md) Step 2 |
| AC7 | Unit tests from [iteration 1](./2026-12-21-react-contacts-navigation-iteration-1.md) and [iteration 2](./2026-12-22-react-contacts-navigation-iteration-2.md), and the route-level JSON tests in [UserInfoRouteTests.cs](../../OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/UserInfoRouteTests.cs) from the [host-test PRD](./2026-12-22-bff-webapi-host-tests-closeout.md) |
| AC8 | [iteration 3](./2026-12-22-react-contacts-navigation-iteration-3.md) Step 3, confirmed by the user |

### What didn't work

- Nothing failed in this step.

### What I learned

- The PRD has no status field. A closeout diary entry that maps each criterion to its evidence is the completion record here, as in the other closeouts.

### What was tricky

- AC8 needs a real session with an expired Microsoft token. That check was manual and is recorded only as the user's report, not as an automated test.

### What warrants review

- The hardcoded placeholder headings ("Contacts", "Contact", "Upcoming Birthdays") are English-only. The PRD's scope excludes localizing them.
- The routes are guarded in React only. The PRD's risk section requires server-side authorization before the placeholders fetch real contact data.

### Future work

- `Contact` reads `externalIdentifier` from `useParams` once it loads data. Real contact and birthday data needs server-side authorization.
- Localizing the placeholder headings needs a BFF static text key, which is outside this PRD's scope.
