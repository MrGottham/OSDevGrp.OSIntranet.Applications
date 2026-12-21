# PRD: Expose contacts through the BFF

## Problem

The main Web API already serves contacts from Microsoft Graph, but the React application's backend-for-frontend (BFF) does not expose them. A future contacts view needs authenticated endpoints for browsing contacts, opening a single contact, and seeing upcoming birthdays with the age each person will turn.

## Relevant Codebase

- The [main Web API's contact controller](../../OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs#L119) already supports list, detail, and birthday reads. It requires a Microsoft token; detail returns 404 for an unknown identifier, and the birthday endpoint accepts 0–365 days. The [generated Web API client](../../OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs#L332) exposes those operations and supplies the existing [contact model](../../OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs#L5722).
- The upstream [Swashbuckle response filter](../../OSDevGrp.OSIntranet.WebApi/Filters/OperationResponseFilterDescriptor.cs#L38) adds 200, 400, and 500; the detail action's existing `[ProducesResponseType]` supplies the 404. The [post-build pipeline](../../OSDevGrp.OSIntranet.WebApi.PostBuild/PostBuildExecutorContext.cs#L52) consumes upstream Swagger to generate the client, which already generates a 404 branch for the detail operation. The BFF generates its [own OpenAPI document](../../OSDevGrp.OSIntranet.Bff.WebApi/Program.cs#L213).
- The [BFF accounting controller](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Accounting/AccountingController.cs#L49) establishes the request flow: obtain the security context, build a culture-aware page request, execute an injected query feature, and map the response to a JSON DTO. The [accounting policy](../../OSDevGrp.OSIntranet.Bff.WebApi/Program.cs#L170) is the precedent for the contacts policy.
- The [page-feature base](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/PageFeatureBase.cs#L23) resolves static texts using the request format provider. The [query permission verifier](../../OSDevGrp.OSIntranet.Bff.DomainServices/Cqs/PipelineExtensions/FeaturePermissionVerifier/QueryFeaturePermissionVerifier.cs#L27) invokes feature-level permission checks, and [UserHelper](../../OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs#L119) already provides both contacts-access and Microsoft-token checks. The [static text provider](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/StaticText/StaticTextProvider.cs#L135) already supplies `Contacts` as `Kontakter`; [IndexFeature](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Home/Index/IndexFeature.cs#L68) adds navigation labels after checking authentication.
- The new contact features use a service gateway over the generated client. [AccountingGateway](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/AccountingGateway.cs#L19) is the precedent for API versioning, cancellation, and typed/untyped client errors. The [shared exception conversion](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/Extensions/WebApiClientExceptionExtensions.cs#L58) handles 404 as `ServiceGatewayNotFoundException`. The [client security handler](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/Handlers/WebApiClientSecurityHandler.cs#L56) forwards the user's bearer token to accounting and common routes, but not contacts.
- The [upstream birthday query](../../OSDevGrp.OSIntranet.BusinessLogic/Contacts/QueryHandlers/GetContactWithBirthdayCollectionQueryHandler.cs#L26) applies stored contact supplements before filtering. It uses a server-local date, an inclusive window, and the [domain birthday rule](../../OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs#L166). The Web API already returns the upcoming date and age. The [Contact Birthday Value Object PRD](../2026-12-11-contact-birthday-value-object/PRD.md) owns the follow-up change to the date-of-birth field. Build the BFF contact features against the regenerated client from that change.

## Dependencies

- The [Contact Birthday Value Object PRD](../2026-12-11-contact-birthday-value-object/PRD.md) is complete. The nested `BirthdayModel` contract is in place and the client is regenerated, so this work is not blocked.

## Goal

Make contact data and localized display information available through the BFF to authorized users. Keep birthday selection and calculation upstream. Consume the revised upstream contact contract and mirror its nested `BirthdayModel` shape in the BFF response, so each birthday entry carries `birthday` and `upcomingBirthday` objects like the Web API. Leave React unchanged.

## User Stories

- As an authorized contacts user, I want to browse contacts and open one by external identifier so that I can find their name, phone numbers, and email address.
- As an authorized contacts user, I want to see whose birthday falls within a chosen number of days and how old each person will turn so that I can plan ahead.
- As a React developer, I want the BFF to supply localized labels, predictable response shapes, and meaningful error statuses so that the future UI can display the results without duplicating backend rules.

## Acceptance Criteria

1. `GET /api/contact` and `GET /api/contact/contacts` return the same JSON shape: `ContactsResponseDto` with a `contacts` collection of `ContactInfoDto` and `staticTexts`. List items do not include birthday displayers. `GET /api/contact/{externalIdentifier}` returns `ContactResponseDto`, inheriting `ContactDto`, with flat contact fields plus `staticTexts` and no `contact` property. `ContactDto` exposes `birthday` and `upcomingBirthday` as independently nullable objects; each is `null` when the corresponding upstream birthday model is absent. `GET /api/contact/withbirthdays?withinDays=N` returns `UpcomingBirthdaysResponseDto` with an `upcomingBirthdays` collection and `staticTexts`; each entry includes contact information and requires both objects. Both endpoints use the same nested shape: `birthday` contains a `birthday` displayer for the date of birth (label `DateOfBirth`) and an `age` displayer for the current age (label `Age`); `upcomingBirthday` contains a `birthday` displayer for the next birthday date (label `UpcomingBirthday`) and an `age` displayer for the age the contact will turn (label `Age`).
2. The BFF contact controller uses the `Contact` policy, matching the accounting policy except that it requires `ContactsClaimType` instead of `AccountingClaimType`. Each contact query feature implements `IPermissionVerifiable<TRequest>` and requires both `HasContactsAccess` for the request user and `HasMicrosoftToken` for the request access token. The gateway forwards the current user's bearer token to upstream contact routes.
3. The detail route requires an external identifier of 1–256 characters. For an unknown identifier, the shared [ProblemDetailsFactory](../../OSDevGrp.OSIntranet.Bff.WebApi/Filters/ErrorHandling/ProblemDetailsFactory.cs#L15) maps `ServiceGatewayNotFoundException` to `404 Not Found` ProblemDetails with a safe message that does not expose upstream error details. The BFF birthday route requires an explicitly supplied integer `withinDays` annotated with `[Range(0, 365)]`; missing, malformed, or out-of-range values return 400 ProblemDetails. The upstream route retains its existing `[Range(0, 365)]` attribute. Apply the accounting controller's ProblemDetails conventions to the remaining errors. Route constraints and parameter attributes produce the 400 responses; DTO annotations document the response contract and do not add a second validation pass.
4. `IContactGateway` exposes `GetContactsAsync(CancellationToken)`, `GetContactAsync(string externalIdentifier, CancellationToken)`, and `GetUpcomingBirthdays(int withinDays, CancellationToken)`, with optional cancellation tokens. All three operations use the regenerated upstream `ContactModel`. The shared `ToServiceGatewayException` conversion translates every upstream 404 into `ServiceGatewayNotFoundException` for all gateways, modeled on `ServiceGatewayBadRequestException` and preserving the upstream exception as its inner exception. This replaces the previous unsupported-status behavior for 404 in accounting, common, and security calls. Other status mappings remain unchanged. Tests cover the 404 conversion for a contact caller and an accounting caller. The resulting 404 ProblemDetails is covered by the existing ProblemDetails factory test; the route-level 404 response is verified manually for the BFF contact detail endpoint.
5. `ContactsFeature`, `ContactFeature`, and `UpcomingBirthdaysFeature` follow the existing page request, response, and query conventions and return the requested contact data and static texts. List and detail include `Contacts` and the name, phone, and email labels. Detail also includes `DateOfBirth`, `Age`, and `UpcomingBirthday`, even when no birthday data is present. The upcoming birthdays response retains those three labels and `UpcomingBirthdays`. Authenticated index responses include `Contacts` alongside their existing navigation labels; anonymous responses do not.
6. The upstream contact response uses nullable `BirthdayModel` objects for `birthday` and `upcomingBirthday`. Each object contains a date-only `birthday` and an `age`, with no top-level `age`. The upstream `age` is a `ushort` annotated `[Range(0, 999)]`, and the generated client exposes it as `int`. `birthday.age` is current age; `upcomingBirthday.age` is the age the contact will turn. The BFF reads the upcoming entry only from `upcomingBirthday`, never from `birthday`. The [Contact Birthday Value Object PRD](../2026-12-11-contact-birthday-value-object/PRD.md) owns this contract change. Birthday selection remains upstream, excludes contacts without a recorded birth date, includes both ends of the window, and preserves year rollover and the existing `AddYears` leap-day rule.
7. The BFF upcoming birthdays feature only maps entries with both `Birthday` and `UpcomingBirthday` present and both ages between 0 and 999 inclusive. Otherwise, it skips the entry without logging or substituting a date or age. It preserves the relative order of the remaining entries. The displayers use the upstream dates and ages without recalculation, clock access, or time-zone conversion: dates use the request culture's long date format, and ages use `AgeAndYears` with each age as its argument.
8. Contact DTOs expose and map the fields and validation metadata in the [source requirements](../../TODO.md): required external identifier and display name (1–256 characters); optional given, middle, surname and full names (0–256); and optional phone numbers (0–32) and email (0–256) with the specified patterns. A non-null BFF `BirthdayDto` contains both required value displayers (`birthday` and `age`), not raw date or age fields. Map them from the domain-service results defined in the [Contact Dynamic Texts PRD](../2026-12-14-contact-dynamic-texts/PRD.md), without formatting them again in the HTTP layer. The AC7 range check is an eligibility rule for upcoming birthday entries only; missing birthday data never excludes a contact from the detail response. Collection responses expose their required collection and static texts; the flat detail response exposes required static texts without adding a nested contact.
9. Upstream tests cover birthday window boundaries, year rollover, leap-day behavior, missing birth dates, and the calculated response fields. BFF tests cover skipping malformed upstream entries without dropping valid ones, including ages of 0, 999, and 1000 at the range boundary, localization of upstream values and preservation of order, gateway calls and error translation, query dependencies and results, both feature permission checks, the authenticated index label, controller response shapes and validation, and each new static text key. Detail response tests cover both birthday objects present, either object missing, and both absent, with all three birthday labels still in `staticTexts`. List response tests verify that birthday objects are not added to list items. Tests assert one behavior each and require no live Microsoft Graph token. The static text provider supplies the exact Danish values below.

   | Key | Danish text |
   | --- | --- |
   | `DisplayName` | Navn |
   | `GivenName` | Fornavn |
   | `MiddleName` | Mellemnavn(e) |
   | `Surname` | Efternavn |
   | `FullName` | Navn |
   | `PrimaryPhone` | Primær telefonnummer |
   | `SecondaryPhone` | Sekundær telefonnummer |
   | `HomePhone` | Telefonnummer (hjem) |
   | `MobilePhone` | Telefonnummer (mobil) |
   | `MailAddress` | Mailadresse |
   | `DateOfBirth` | Fødselsdato |
   | `UpcomingBirthday` | Fødselsdag |
   | `UpcomingBirthdays` | Fødselsdage |
   | `Age` | Alder |
   | `AgeAndYears` | `{0} år` |

10. The upstream Swagger document declares `404` on the contact detail operation and describes its existing response without changing runtime behavior or adding 404 to unrelated operations. Regenerate the client through the existing post-build pipeline and verify that it still exposes status 404 to the gateway. The generated client's `ApiException` carries the HTTP status code, which `WebApiClientExceptionExtensions` inspects to translate 404 for contact detail. The BFF OpenAPI document separately declares `404` with `ProblemDetails` and `application/problem+json` on its contact detail operation. Verify both documents.

## Scope

### In scope

- Read-only contact endpoints, authorization, DTOs, and validation in BFF Web API.
- The upstream upcoming-birthday calculation and response delivered in Iteration 1, and BFF consumption of the regenerated client after the birthday value-object change.
- OpenAPI metadata for the contact detail 404 in both APIs, without changing the existing upstream runtime response.
- The gateway and its contract, contact queries and models, localized static texts, and the authenticated index label in the BFF service gateway and domain-service projects and their interfaces.
- Contact fixtures in BFF ServiceGateways.TestData, automated coverage in BFF ServiceGateways.Tests, DomainServices.Tests, and WebApi.Tests, and upstream coverage in Domain.Tests, BusinessLogic.Tests, and WebApi.Tests.

### Out of scope

- React implementation and automated React tests.
- Live Microsoft Graph integration tests and contact writes.
- The breaking upstream date-of-birth response change, which is owned by the [Contact Birthday Value Object PRD](../2026-12-11-contact-birthday-value-object/PRD.md).

## Risks

- The BFF contact gateway and upstream Web API must agree on the nested birthday contract. Deploy against the matching upstream response and use fixtures with different current and upcoming ages to catch accidental swaps.
- The generated birthday models stay nullable. Detail maps missing models to null objects, while the upstream filter and the BFF's defensive check ensure both objects are present on upcoming birthday entries.
- Upstream `Age` is `ushort` in the Web API but `int` in the generated client. The upstream `[Range(0, 999)]` attribute does not constrain outbound values, so the upcoming birthdays feature checks the range before mapping the displayers. AC9 covers the boundary values 0, 999, and 1000.
- The global 404 translation changes existing gateway behavior: accounting, common, and security calls that previously threw `NotSupportedException` for 404 now throw `ServiceGatewayNotFoundException`. Cover those callers with regression tests and confirm that no caller depends on the old exception.

## Delivery

- Automated coverage follows AC9 in the BFF and upstream test projects, with no live Microsoft Graph token.
- Verify the upstream and BFF OpenAPI documents as described in AC10, and confirm the regenerated client still exposes 404 to the gateway.
- Build the solution with `dotnet build OSDevGrp.OSIntranet.Applications.sln` and run `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"`.
- Manual verification is complete for the three BFF contact endpoints (contacts, contact detail, and upcoming birthdays). This covers the route-level behavior in AC3 and AC4 (400 for `withinDays`, 404 ProblemDetails for detail). No automated HTTP test host is planned, since the other controllers have none.

## Open Questions

None.

