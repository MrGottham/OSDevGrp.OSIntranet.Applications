# Diary: React contacts component, contact list foundation

The React Contacts feature (PRD at `/tasks/2026-12-28-react-contacts-component/PRD.md`) had its BFF static-text slice merged earlier, while the React page was still a placeholder. This diary covers iteration 1 from `/suggest-next-iteration`: the contact list foundation. It loads contacts from the BFF, renders the heading and one card per contact, and moves the detail route to `/contacts/details/:externalIdentifier`. Create-contact entry points, card contact links, and the filter section are deliberately left for later iterations.

## Step 1: Plan and PRD risk review

**Author:** main

### Prompt Context

**Verbatim prompt:** `/suggest-next-iteration` followed by "Lets make a plan for option 1", "Any risks we missed?", and "Lets go implement the plan"
**Interpretation:** Choose the first proposed slice, review the plan for risks, and then implement it.
**Inferred intent:** Ship a reviewable React slice that moves the list acceptance criteria forward without waiting for the filter and card-link work.

### What I did

Read `ServiceBase.jsx`, `AccountingService.jsx`, `ServiceContext.js`, `Accountings.jsx`, `Main.jsx`, and `StaticTextHelper.jsx` before planning. Confirmed nothing else links to `contacts/:externalIdentifier`. The plan covered the service, registration, card, page, route move, and verification. Risks raised during review were handled in the PRD: old detail URLs match no route, identifier encoding, and unmount during the initial load. The user accepted the remaining risks.

### Why

Reading the existing service and page patterns first kept the new code in the same shape as `Accountings` and `AccountingService`. The risk review changed the PRD before code was written, so the acceptance criteria already covered the edge cases.

### What worked

Reusing the `Accountings` pattern (`useEffect`, `showBoundary`, `Loading`, Bootstrap `Row` breakpoints) kept the new page consistent with the rest of the app. Checking for other links to the old route before moving it found no stale links.

### What didn't work

Nothing failed during implementation. `npm run lint` and `npm run build` both passed. The build needs the .NET SDK because `vite.config.js` runs `dotnet dev-certs https` even during `npm run build`.

### What I learned

The React dev server serves HTTPS (`https://localhost:5003`), not HTTP. External identifiers come from `Contact.CalculateIdentifier` as Base64 (`/OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs`), so they only contain `A-Z`, `a-z`, `0-9`, `+`, `/`, and `=`. The `%` and `&` characters I first planned to test cannot occur.

### What was tricky

Real contacts whose identifiers contain `/` or `+` are hard to find, so the encoding check uses a manually typed URL. The PRD was updated to say that.

### What warrants review

- `/osdevgrp.osintranet.react/src/components/Contacts.jsx`: the `cancelled` flag, the error routing to `showBoundary`, and the `xl`/`xxl` breakpoint comment.
- `/osdevgrp.osintranet.react/src/services/ContactService.jsx`: the rule that `undefined` and `null` send no query string, and that `getContacts('')` sends `?filter=`.
- `/osdevgrp.osintranet.react/src/components/Main.jsx`: the detail route moved to `contacts/details/:externalIdentifier`, with no alias for the old path.

### Future work

Create-contact button and `/contacts/add` entry points, card contact links, the filter section with debounce, and the toolbar.

## Step 2: Manual verification of option 1

**Author:** main

### Prompt Context

**Verbatim prompt:** "Testet the React application OK. I unsure wheter % and & is a probelm and who to test, as I think our external identifier er tested with [CalculateIdentifier]" and later "Can we do it in my Ubuntu" and "Lets update the PRD"
**Interpretation:** The user tested option 1 manually, asked whether `%` and `&` needed testing, and asked for the remaining error-view checks to be automated where possible.
**Inferred intent:** Confirm that option 1 works in the browser and record what could and could not be tested.

### What I did

Updated the encoding check in `/tasks/2026-12-28-react-contacts-component/PRD.md` to match `CalculateIdentifier`. Added a temporary `console.log` to `/osdevgrp.osintranet.react/src/components/Contact.jsx`, checked that typing `/contacts/details/ab%2Fcd` gives `ab/cd`, and removed the log. Added an "Option 1 Results" section to the PRD. Wrote a temporary Playwright script that forces a 500 from `/api/contact`, then removed it and its browser profile.

### Why

The user could verify most scenarios by hand. The encoding check and the non-OK error path were the two that needed a specific setup, so each got a targeted check.

### What worked

- The temporary log showed `ab/cd` in the console, confirming that `useParams` decodes `%2F`.
- The invalid JSON case appeared in a screenshot: the error view showed `Unexpected end of JSON input`.
- The Playwright script reported `Error view visible: true`, `Cards rendered: 0`, and `RESULT: PASS` for the forced 500.

### What didn't work

- The Playwright window closed immediately. The cause was that the script navigated to `http://localhost:5003`, but the dev server serves HTTPS, and nothing was running. The script now prints `Cannot open https://localhost:5003/contacts. Start the React dev server (npm run dev) and the BFF first.` before exiting.
- Chrome's Network tab could not create local overrides. The overrides feature lives under Sources → Overrides, and Chrome's local override changes only the body, not the status code, so the non-OK case could not be forced that way.

### What I learned

- Chrome's local overrides cannot change an HTTP status, so a 500 needs a failing BFF or a scripted interceptor.
- Playwright can test a signed-in page without automating the Microsoft login: launch a headed browser, sign in manually, then add `page.route` before the forced reload. This was the approach that worked.
- The repository `.env` is excluded by the organization's content policy. Vite still loads it, but the agent must not read it.

### What was tricky

The Playwright script needs the BFF and React dev server running, and those depend on local configuration and Microsoft sign-in that the agent can't reach. The check could only run once the user started both servers.

### What warrants review

- `/tasks/2026-12-28-react-contacts-component/PRD.md`: the "Option 1 Results" section. Only the non-OK check was added after the first manual pass.
- `/osdevgrp.osintranet.react/src/components/Contact.jsx`: confirm the temporary `console.log` is gone. The file should match `main`.

### Future work

Option 2 (create-contact button and `/contacts/add` entry points), option 3 (card contact links), the filter section with debounce, and the toolbar. The diary and commit for this iteration are still pending the user's request.
