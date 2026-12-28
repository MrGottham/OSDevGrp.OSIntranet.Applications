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
- [`Main`](../../osdevgrp.osintranet.react/src/components/Main.jsx#L43) also maps `contacts/:externalIdentifier` to the existing [`Contact`](../../osdevgrp.osintranet.react/src/components/Contact.jsx#L1) placeholder. Card links use this route; this work does not make the detail page functional.

## Goal

Add a `ContactService` that retrieves contacts from the BFF, and render the `Contacts` component as a header plus a card deck with one card per contact. The component's routing and access guard stay as they are.

## User Stories

- As a user with external Contacts access, I want the Contacts page to list my contacts so I can find one quickly.
- As a user, I want to start an email or phone call from a contact card without opening the detail page. The contact's name still opens their detail route.
- As a user, I want a loading indicator while contacts are fetched and the app's existing error view if the request fails.

## Acceptance Criteria

1. **Service and request.** `ContactService` extends `ServiceBase` and is exposed as `ServiceContext.contactService`. `getContacts(filter)` uses `resolveEndpoint` and sends a GET request with `credentials: 'include'`. An omitted, `undefined`, or `null` filter produces `/api/contact` with no query string. An explicitly supplied string produces `/api/contact?filter=<encoded value>` using `encodeURIComponent`, without trimming it (an empty string produces `?filter=`).
2. **Response and errors.** The service returns parsed JSON for a successful response and uses `throw await this.generateError(response)` for a non-OK response. React relies on the BFF response contract and does not add client-side schema validation. The page passes request failures, including a rejected fetch or invalid JSON, to the existing error boundary via `showBoundary`. A failure is not displayed as an empty list.
3. **Loading.** The `/contacts` route retains its external Contacts access guard. When the page mounts, it calls `getContacts()` with no filter, following the `useEffect`/`useCallback` pattern in `Accountings`. The page shows the existing `Loading` component while waiting for the result. It adds no filter state, refresh control, or filter UI.
4. **Successful response.** The page renders one `h1` using `staticTextHelper.getContactsText(content.staticTexts)` and a responsive React Bootstrap `Row` with one card per `content.contacts` entry, in response order. An empty array still renders the localized heading and the empty row, with no cards or empty-state message.
5. **Card title and navigation.** The card title shows `displayName` as a React Router link to `/contacts/<externalIdentifier>`. Encode the identifier as one path segment. Navigation opens the existing guarded detail route; rendering contact details is not part of this work.
6. **Card contact link.** The card shows at most one React Bootstrap `Card.Link` below the title. Try `mailAddress`, `mobilePhone`, `homePhone`, `primaryPhone`, and `secondaryPhone` in that order, using the first value that passes the checks below. Skip missing, `null`, empty, whitespace-only, and unsupported values. Display the selected value as returned, without a label or formatting. If no value qualifies, render no contact link.
   - **Email:** Trim the value, reject embedded line breaks, and apply the browser's single-address validation (`input[type="email"]` without `multiple`). Build a `mailto:` link that treats the address as a single recipient and escapes URI syntax within the address rather than adding query parameters.
   - **Phone:** Trim the value and remove spaces, hyphens, and parentheses from the link target. Build a `tel:` link only if what remains is one or more digits with an optional leading `+`. Do not infer a country code or silently discard extensions; skip unsupported formats and try the next field.

## Scope

### In scope

- `osdevgrp.osintranet.react`: new `ContactService`, its registration in `ServiceContext`, and the `Contacts` and contact card components.

### Out of scope

- The BFF (`OSDevGrp.OSIntranet.Bff.WebApi`, `Bff.DomainServices`, `Bff.ServiceGateways`, and their interfaces and tests). The `/api/contact` endpoint already exists.
- Implementing the `Contact` detail page or changing its placeholder content. Only the card's link to the existing detail route is in scope. `UpcomingBirthdays` and route guard changes are also out of scope.
- Filtering in the UI. `getContacts` supports a filter, but `Contacts` does not use one.
- Introducing a React test runner or adding automated React tests.

## Required Manual Testing

Before marking the feature complete, run the app and manually verify each scenario below. Record the results in the implementation handoff, including any cases that could not be exercised and why. No automated React tests are required.

- With external Contacts access, delay a successful response and verify the loading state, then verify the localized heading and one card per contact in response order. Use contacts with multiple values, a blank higher-priority value, and no usable values to check precedence and omission.
- Verify that `alex@example.com` links to `mailto:alex@example.com` and that `+45 12 34 56 78` links to `tel:+4512345678` without changing the displayed number. The browser hands these links off to the device's configured mail or phone app, if available.
- Verify that `alex?tag@example.com` is treated as one recipient (`mailto:alex%3Ftag@example.com`), not as a link with a query string. With `not-an-email` and a valid mobile number, verify that the mobile link is shown. With an unsupported mobile value such as `+45 12 34 56 78 ext. 9` and a valid home number, verify that the home link is shown. When every nonblank value is unusable, verify that only the name link remains.
- Use a valid response with `contacts: []` to verify the heading remains without cards or a message. Check both a non-OK response and a successful HTTP response with invalid JSON: the existing error view should replace loading instead of showing an empty list.
- Confirm that a card title navigates to the existing detail route with the selected contact's identifier. Do not test what the detail page renders; its content is out of scope.
- Confirm that direct navigation to `/contacts` without external Contacts access shows access denied without loading the list.
- Use browser developer tools to verify that the page requests `/api/contact` without a query string. Invoke `getContacts` directly in a development session to verify that `A&B + C` sends `filter=A%26B%20%2B%20C` and an explicitly empty filter sends `?filter=`. Confirm that the requests use `credentials: 'include'`.

### Build Checks

Run `npm run lint` and `npm run build` in the [React project](../../osdevgrp.osintranet.react/). These checks do not replace manual testing.

## Risks

- **A nonblank contact value may be unusable.** The card skips values that cannot produce a supported link and tries the next field. These checks cover link syntax only: a valid link does not confirm that an email address or phone number is reachable, and unsupported phone formats such as extensions are not linked in this release.
- **Link handoff depends on the device (accepted).** The React app is responsible for a valid `mailto:` or `tel:` target, not for launching an app. If no handler is configured, a valid link may not open anything; no in-app fallback is required. Manually verify the link target regardless of whether a handler is available, and check handoff where one is configured.
- **Large contact lists may be slow (accepted).** The page requests contacts without a filter and renders a card for every entry returned. Manually check loading and scrolling with a representative large list and record any noticeable slowdown. No performance threshold or pagination is required for this release.

## API Dependency

The BFF also exposes `/api/contact/contacts` as an alias. This feature uses only `/api/contact`; it does not fall back to the alias or change either server route.

The BFF's global [`SchemaValidationFilter`](../../OSDevGrp.OSIntranet.Bff.WebApi/Filters/SchemaValidation/SchemaValidationFilter.cs) checks request model state before the action and validates non-null response objects before serialization. The [`ContactsResponseDto`](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Contact/Dtos/ContactsResponseDto.cs) mapper supplies both `contacts` and `staticTexts` as arrays. React relies on that contract for this release; the BFF filter does not validate the JSON received by the browser.
