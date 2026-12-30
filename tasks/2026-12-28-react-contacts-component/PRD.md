# PRD: Contacts component in React

## Problem

The React `Contacts` route renders only a placeholder header. The Backend for Frontend application already exposes contacts at `GET /api/contact`, with an optional `filter`, but React has no service to call it and no component to show the contacts.

## Relevant Codebase

- [`ContactController.ContactsAsync`](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Contact/ContactController.cs#L50) serves `GET api/contact` with an optional `filter` query string. This endpoint is already implemented and is not changed by this PRD.
- The OpenAPI contract for `/api/contact` returns `ContactsResponseDto`, which has the required arrays `contacts` (of `ContactInfoDto`) and `staticTexts`. `ContactInfoDto` requires `displayName` and `externalIdentifier`; it also has nullable `mailAddress`, `mobilePhone`, `homePhone`, `primaryPhone`, and `secondaryPhone`.
- [`AccountingService`](../../osdevgrp.osintranet.react/src/services/AccountingService.jsx#L4) extends [`ServiceBase`](../../osdevgrp.osintranet.react/src/services/ServiceBase.jsx#L1), calls `resolveEndpoint`, returns JSON on success, and uses `throw await this.generateError(response)` otherwise.
- [`ServiceContext`](../../osdevgrp.osintranet.react/src/contexts/ServiceContext.js#L4) creates each service once and exposes it by name, for example `accountingService`.
- [`Accountings`](../../osdevgrp.osintranet.react/src/components/Accountings.jsx#L16) is the existing pattern: `useContext(ServiceContext)`, `useCallback` plus `useEffect` to load data, `showBoundary` from `useErrorBoundary` for errors, `Loading` until content exists, and `staticTextHelper` for the header.
- [`StaticTextHelper.getContactsText`](../../osdevgrp.osintranet.react/src/helpers/StaticTextHelper.jsx#L86) returns the localized header text for the `Contacts` key.
- [`Main`](../../osdevgrp.osintranet.react/src/components/Main.jsx#L41) already guards `contacts` with `hasExternalContactsAccess` and renders [`Contacts`](../../osdevgrp.osintranet.react/src/components/Contacts.jsx#L1), which currently renders only `<h1>Contacts</h1>`.
- [`Main`](../../osdevgrp.osintranet.react/src/components/Main.jsx#L43) currently maps `contacts/:externalIdentifier` to the [`Contact`](../../osdevgrp.osintranet.react/src/components/Contact.jsx#L1) placeholder. Move that frontend route to `contacts/details/:externalIdentifier` without changing the placeholder content or its access guard.

## Goal

Add a `ContactService` that retrieves contacts from the BFF, and render the `Contacts` component as a header, an operations toolbar, a filter section, and a card deck with one card per contact. Keep `/contacts` as the list route, add the guarded `/contacts/add` creation placeholder, and give contact details a separate route prefix so external identifiers cannot collide with static actions.

## User Stories

- As a user with external Contacts access, I want the Contacts page to list my contacts so I can find one quickly.
- As a user with external Contacts access, I want a Create contact entry point on the Contacts page, even though contact creation is not implemented yet.
- As a user, I want to start an email or phone call from a contact card without opening the detail page. The contact's name still opens their detail route.
- As a user, I want a loading indicator while contacts are fetched and the app's existing error view if the request fails.

## Acceptance Criteria

1. **Service and request.** `ContactService` extends `ServiceBase` and is exposed as `ServiceContext.contactService`. `getContacts(filter)` uses `resolveEndpoint` and sends a GET request with `credentials: 'include'`. An omitted, `undefined`, or `null` filter produces `/api/contact` with no query string. An explicitly supplied string produces `/api/contact?filter=<encoded value>` using `encodeURIComponent`, without trimming it (an empty string produces `?filter=`).
2. **Response and errors.** The service returns parsed JSON for a successful response and uses `throw await this.generateError(response)` for a non-OK response. React relies on the BFF response contract and does not add client-side schema validation. The page passes request failures, including a rejected fetch or invalid JSON, to the existing error boundary via `showBoundary`. A failure is not displayed as an empty list.
3. **Loading.** The `/contacts` route retains its external Contacts access guard. When the page mounts, it calls `getContacts()` with no filter, following the `useEffect`/`useCallback` pattern in `Accountings`. The page shows the existing `Loading` component while waiting for the initial result. If the page unmounts before that request completes, its eventual success or failure must neither update state nor invoke the error boundary.
4. **Successful response and layout.** Render these sections in order: one `h1` using `staticTextHelper.getContactsText(content.staticTexts)`, the operations toolbar, the filter section, then the card deck. The deck is a React Bootstrap `Row` with one card per `content.contacts` entry, in response order. Use three columns at `lg`, `xl`, and `xxl`; two at `md`; and one at `xs` and `sm`. An empty array still renders the heading, toolbar, filter section, and empty deck, with no cards or empty-state message.
5. **Card title and navigation.** The card title shows `displayName` as a React Router link to `/contacts/details/<externalIdentifier>`. Treat the external identifier as opaque and URL-encode it as one path segment. Replace the old frontend detail route `/contacts/:externalIdentifier` without a legacy alias; keep its existing external Contacts access guard and `Contact` placeholder. Old `/contacts/<externalIdentifier>` URLs match no route and render no page content, because the React app has no catch-all route. This is accepted; bookmarks to the old path are not preserved. For example, a contact with the identifier `add` links to `/contacts/details/add`, while `/contacts/add` opens the creation placeholder. The BFF routes and identifiers are unchanged.
6. **Card contact link.** The card shows at most one React Bootstrap `Card.Link` below the title. Try `mailAddress`, `mobilePhone`, `homePhone`, `primaryPhone`, and `secondaryPhone` in that order, using the first value that passes the checks below. Skip missing, `null`, empty, whitespace-only, and unsupported values. Display the selected value as returned, without a label or formatting. If no value qualifies, render no contact link.
   - **Email:** Trim the value, reject embedded line breaks, and apply the browser's single-address validation (`input[type="email"]` without `multiple`). Build a `mailto:` link that treats the address as a single recipient and escapes URI syntax within the address rather than adding query parameters.
   - **Phone:** Trim the value and remove spaces, hyphens, and parentheses from the link target. Build a `tel:` link only if what remains is one or more digits with an optional leading `+`. Do not infer a country code or silently discard extensions; skip unsupported formats and try the next field.
7. **Create contact entry point.** A `getOperationsContent` function in `Contacts` renders a full-width React Bootstrap `Row` and `Col` with a left-aligned `ButtonToolbar` below the heading and above the card deck, including when the list is empty. The toolbar contains a Create contact button with a plus icon linking to `/contacts/add`. `Main` renders `NotImplemented` at that route for users with external Contacts access and `AccessDenied` otherwise.
8. **Localized create contact label.** The button reads `CreateNewContact` from the contacts response's `staticTexts` via `StaticTextHelper`; React does not hardcode the label.
   - Add `CreateNewContact` to [`StaticTextKey`](../../OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/StaticText/StaticTextKey.cs) and map it to `Tilføj kontakt` in [`StaticTextProvider`](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/StaticText/StaticTextProvider.cs), with no format arguments.
   - Include the key in the `staticTexts` returned by [`ContactsFeature`](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/Contacts/ContactsFeature.cs), even when the contacts list is empty. Include it in [`IndexFeature`](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Home/Index/IndexFeature.cs) responses for authenticated users only.
   - Add a test case to [`GetStaticTextAsync_WhenCalledWithSpecificStaticTextKey_ReturnsExpectedStaticText`](../../OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Logic/StaticText/StaticTextProvider/GetStaticTextAsyncTests.cs#L170) verifying that `CreateNewContact` resolves to `Tilføj kontakt` with zero arguments.
9. **Contacts dropdown.** In [`buildContactManagementNavigationContent`](../../osdevgrp.osintranet.react/src/components/Navigation.jsx#L60), add a `NavDropdown.Divider` immediately after the existing `/contacts` item, followed by a `NavDropdown.Item` linking to `/contacts/add`. Resolve the item label through `StaticTextHelper` using `CreateNewContact` from `layoutContext.staticTexts`, the authenticated index response's static texts. Show the divider and new item only when the existing `/contacts` item is visible to a user with external Contacts access.
10. **Required automated BFF feature tests for static-text keys.** Extend the existing test cases to assert that:
    - [`ContactsFeature`](../../OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/Contacts/ContactsFeature/ExecuteAsyncTests.cs#L80) includes `CreateNewContact` in the response's `staticTexts`, including when the contacts list is empty.
    - [`IndexFeature`](../../OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Home/Index/IndexFeature/ExecuteAsyncTests.cs#L200) includes `CreateNewContact` in the response's `staticTexts` for authenticated users and omits it for anonymous users.
    - These feature tests must pass independently of the provider test, which verifies the Danish translation. React UI testing remains manual.
11. **Contacts-only filter static text.** Add `Filter` to `StaticTextKey` and map it to the Danish text `Filter` in `StaticTextProvider`, with no format arguments. Include it in `ContactsFeature` response `staticTexts`, even when the contacts list is empty. Do not expose it through `IndexFeature` or other features. Extend the existing provider test cases to verify the translation and the BFF feature test cases to verify that `ContactsFeature` includes the key. Do not add tests asserting that other features omit it.
12. **Filter section.** In `Contacts`, render a separate React Bootstrap `Row` between the operations toolbar and the card deck. Show a visible label on its own line using `StaticTextHelper` to resolve `Filter` from the contacts response's `staticTexts`. On the next line, show a single-line text input programmatically associated with that label. Set `maxLength={256}` on the input to match the BFF's filter limit for typing and pasting. The input is initially empty and remains available when the contacts list is empty. The service and BFF validation contract are unchanged.
13. **Filter request lifecycle.** Keep the heading, operations toolbar, and filter section visible throughout the debounce and request:
    - **Waiting for typing to stop:** Restart the 750 ms timer after each edit. Keep the input enabled and the current cards visible; do not show `Loading` or start a request during this wait.
    - **Request pending:** When the timer expires, start one request using the latest value. At that point, disable the input and replace the current cards with the existing `Loading` component in the card deck.
    - For a nonempty value, call `contactService.getContacts(value)` with the input as entered. When the input is cleared, use the same delay and loading behavior, but call `contactService.getContacts()` with no filter query string.
    - On success, re-enable the input without changing its value, remove `Loading`, and show only the cards from the new response. Follow the pending-field pattern in [`PostingJournal`](../../osdevgrp.osintranet.react/src/components/PostingJournal.jsx#L276): disable the field while the request is pending and re-enable it without programmatically moving focus. An empty result shows no cards and leaves the input enabled.
    - **Request failed:** Use the existing error boundary rather than treating the failure as an empty result.
    - **Leaving Contacts:** Cancel the debounce timer on unmount so it cannot start a request. If a request is already in flight, its eventual success or failure must neither update state nor invoke the error boundary after unmount.

## Scope

### In scope

- `osdevgrp.osintranet.react`: new `ContactService`, its registration in `ServiceContext`, the `Contacts` and contact card components, the Contacts dropdown entry, the guarded `/contacts/add` placeholder route, and the frontend detail route move.
- BFF DomainServices, its interfaces, and tests: the `CreateNewContact` and `Filter` static text keys and translations, their exposure in the specified responses, and the provider and feature test cases.

### Out of scope

- BFF Web API, service gateways, and BFF changes beyond the static text work described above. Existing endpoints and DTO shapes remain unchanged.
- Implementing the `Contact` detail page or changing its placeholder content. Only the frontend detail route and the links to it change. `UpcomingBirthdays` and changes to existing access rules are out of scope.
- Implementing a contact creation form or API calls that create contacts.
- Introducing a React test runner or adding automated React tests.

## Required Manual Testing

Before marking the feature complete, run the app and manually verify each scenario below. Record the results in the implementation handoff, including any cases that could not be exercised and why. No automated React tests are required.

- With external Contacts access, delay a successful response and verify the loading state, then verify the localized heading and one card per contact in response order. Use contacts with multiple values, a blank higher-priority value, and no usable values to check precedence and omission.
- With at least three contacts, check each Bootstrap breakpoint: one card per row at `xs` and `sm`, two at `md`, and three at `lg`, `xl`, and `xxl`. At each breakpoint, verify the order: heading, toolbar, filter section, card deck.
- Verify that the localized `Filter` label appears on its own line above the text input, that clicking the label focuses the input, and that the input accepts text even when the contacts list is empty.
- Paste 257 characters into an empty filter input. Verify that the input accepts at most 256 and the request never sends more than 256.
- In browser developer tools, type several characters less than 750 ms apart. Verify that the input stays enabled, the existing cards stay visible, and no spinner or request appears during the debounce. After 750 ms of inactivity, verify that one request uses the final value. Slow the response to verify that the input is disabled and the deck shows only `Loading`; then verify that the input is re-enabled and only the returned cards appear. Repeat with no matches, then clear the input and confirm the same loading sequence restores the unfiltered list without a query string. Verify that a failed filter request shows the existing error view.
- With a slow filter request pending, move keyboard focus to another control. Verify that the completed request re-enables the filter without moving focus back to it.
- Leave Contacts before the 750 ms delay expires and verify that no filter request starts. Then leave while a delayed filter request is in flight and verify that neither its response nor its error affects the destination page.
- Verify that `alex@example.com` links to `mailto:alex@example.com` and that `+45 12 34 56 78` links to `tel:+4512345678` without changing the displayed number. The browser hands these links off to the device's configured mail or phone app, if available.
- Verify that `alex?tag@example.com` is treated as one recipient (`mailto:alex%3Ftag@example.com`), not as a link with a query string. With `not-an-email` and a valid mobile number, verify that the mobile link is shown. With an unsupported mobile value such as `+45 12 34 56 78 ext. 9` and a valid home number, verify that the home link is shown. When every nonblank value is unusable, verify that only the name link remains.
- Use a valid response with `contacts: []` to verify the heading remains without cards or a message. Check both a non-OK response and a successful HTTP response with invalid JSON: the existing error view should replace loading instead of showing an empty list.
- Confirm that a card title navigates to `/contacts/details/<externalIdentifier>` with the selected contact's identifier encoded as one path segment. Check that a contact with identifier `add` navigates to `/contacts/details/add`, not the creation route. External identifiers are Base64 strings from `Contact.CalculateIdentifier` (`OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs`), so they contain only `A-Z`, `a-z`, `0-9`, `+`, `/`, and `=`. Spaces are removed before encoding, and `%` and `&` cannot occur. Real contacts with `/` or `+` are hard to find, so verify the encoding with a manually typed URL, for example `/contacts/details/ab%2Fcd`. Confirm that the `Contact` placeholder receives `ab/cd` from `useParams`, and that a card link for a real identifier containing `/` or `+` is encoded as `%2F` or `%2B`. Detail page content is out of scope.
- Confirm that direct navigation to `/contacts` without external Contacts access shows access denied without loading the list.
- Confirm that the `Tilføj kontakt` button is left-aligned below the heading, stays visible with an empty list, and opens `NotImplemented` at `/contacts/add` for a user with external Contacts access. Confirm that direct navigation to `/contacts/add` without that access shows `AccessDenied`.
- Check that the contacts and signed-in index responses contain `CreateNewContact` and that the signed-out index response does not.
- With external Contacts access, open the Contacts dropdown and verify that the Contacts item is followed by a divider and `Tilføj kontakt`, which opens `/contacts/add`. Without that access, verify that neither the new item nor its divider is shown.
- Use browser developer tools to verify that the initial request uses `/api/contact` without a query string and that entering `A&B + C` sends `filter=A%26B%20%2B%20C`. Invoke `getContacts('')` directly in a development session to verify that an explicitly empty service argument still sends `?filter=`; clearing the UI input instead omits the query string. Confirm that the requests use `credentials: 'include'`.

### Option 1 Results

Manual run on 2026-12-30 for the contact list foundation iteration. Checks for later iterations (toolbar, filter, debounce, card contact links, create-contact button and dropdown) are not yet applicable.

- **Passed:** loading state and response-order cards; breakpoint card counts; `contacts: []`; title links to `/contacts/details/<id>`; `/contacts/add` placeholder; old `/contacts/<id>` renders no content; access denied without Contacts access (checked in an earlier session); no query string and `credentials: 'include'` on the initial request; leaving during the initial load causes no error view; typed `/contacts/details/ab%2Fcd` gives `ab/cd` in `useParams` (checked with a temporary log, since removed); invalid JSON on a successful response shows the error view (`Unexpected end of JSON input`); a forced HTTP 500 from `/api/contact` shows the error view with no cards (temporary Playwright check, since removed).

### Build Checks

Run `npm run lint` and `npm run build` in the [React project](../../osdevgrp.osintranet.react/). These checks do not replace manual testing.

## Risks

- **A nonblank contact value may be unusable.** The card skips values that cannot produce a supported link and tries the next field. These checks cover link syntax only: a valid link does not confirm that an email address or phone number is reachable, and unsupported phone formats such as extensions are not linked in this release.
- **Link handoff depends on the device (accepted).** The React app is responsible for a valid `mailto:` or `tel:` target, not for launching an app. If no handler is configured, a valid link may not open anything; no in-app fallback is required. Manually verify the link target regardless of whether a handler is available, and check handoff where one is configured.
- **Large contact lists may be slow (accepted).** The initial load and clearing the filter both request contacts without a filter. The page renders a card for every entry returned. Manually check loading and scrolling with a representative large list and record any noticeable slowdown. No performance threshold or pagination is required for this release.
- **Mixed React and BFF versions may be incompatible (accepted).** The static-text helper throws if a required key is absent. The Contacts page needs `CreateNewContact` and `Filter` from the contacts response, and shared navigation needs `CreateNewContact` from the authenticated index response. Deploy the BFF first or release both together, then smoke-test the `Filter` label and both `Tilføj kontakt` entry points in the deployed environment.

## API Dependency

The BFF also exposes `/api/contact/contacts` as an alias. This feature uses only `/api/contact`; it does not fall back to the alias or change either server route.

The BFF's global [`SchemaValidationFilter`](../../OSDevGrp.OSIntranet.Bff.WebApi/Filters/SchemaValidation/SchemaValidationFilter.cs) checks request model state before the action and validates non-null response objects before serialization. The [`ContactsResponseDto`](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Contact/Dtos/ContactsResponseDto.cs) mapper supplies both `contacts` and `staticTexts` as arrays. React relies on that contract for this release; the BFF filter does not validate the JSON received by the browser.
