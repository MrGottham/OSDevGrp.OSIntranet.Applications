# PRD: Expose contacts through the BFF

## Problem

The main Web API already serves contacts from Microsoft Graph, but the React application's backend-for-frontend (BFF) does not expose them. A future contacts view needs authenticated endpoints for browsing contacts, opening a single contact, and seeing upcoming birthdays with the age each person will turn.

## Relevant Codebase

- The [main Web API's contact controller](../../OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs#L119) already supports list, detail, and birthday reads. It requires a Microsoft token; detail returns 404 for an unknown identifier, and the birthday endpoint accepts 0–365 days. The [generated Web API client](../../OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs#L332) exposes those operations and supplies the existing [contact model](../../OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs#L5722).
- The upstream [Swashbuckle response filter](../../OSDevGrp.OSIntranet.WebApi/Filters/OperationResponseFilterDescriptor.cs#L38) adds 200, 400, and 500 but does not declare the detail action's existing 404. The [post-build pipeline](../../OSDevGrp.OSIntranet.WebApi.PostBuild/PostBuildExecutorContext.cs#L52) consumes upstream Swagger to generate the client, which currently treats the 404 as unexpected while preserving its status code. The BFF generates its [own OpenAPI document](../../OSDevGrp.OSIntranet.Bff.WebApi/Program.cs#L213).
- The [BFF accounting controller](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Accounting/AccountingController.cs#L49) establishes the request flow: obtain the security context, build a culture-aware page request, execute an injected query feature, and map the response to a JSON DTO. The [accounting policy](../../OSDevGrp.OSIntranet.Bff.WebApi/Program.cs#L170) is the precedent for the contacts policy.
- The [page-feature base](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/PageFeatureBase.cs#L23) resolves static texts using the request format provider. The [query permission verifier](../../OSDevGrp.OSIntranet.Bff.DomainServices/Cqs/PipelineExtensions/FeaturePermissionVerifier/QueryFeaturePermissionVerifier.cs#L27) invokes feature-level permission checks, and [UserHelper](../../OSDevGrp.OSIntranet.Bff.DomainServices/Security/UserHelper.cs#L119) already provides both contacts-access and Microsoft-token checks. The [static text provider](../../OSDevGrp.OSIntranet.Bff.DomainServices/Logic/StaticText/StaticTextProvider.cs#L135) already supplies `Contacts` as `Kontakter`; [IndexFeature](../../OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Home/Index/IndexFeature.cs#L68) adds navigation labels after checking authentication.
- The new contact features use a service gateway over the generated client. [AccountingGateway](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/AccountingGateway.cs#L19) is the precedent for API versioning, cancellation, and typed/untyped client errors. The [shared exception conversion](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/Extensions/WebApiClientExceptionExtensions.cs#L58) does not currently handle 404. The [client security handler](../../OSDevGrp.OSIntranet.Bff.ServiceGateways/Handlers/WebApiClientSecurityHandler.cs#L56) forwards the user's bearer token to accounting and common routes, but not contacts.
- The [upstream birthday query](../../OSDevGrp.OSIntranet.BusinessLogic/Contacts/QueryHandlers/GetContactWithBirthdayCollectionQueryHandler.cs#L26) applies stored contact supplements before filtering. The [domain birthday rule](../../OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs#L164) uses server-local today, an inclusive window, and `AddYears`. The endpoint currently returns contact records without the upcoming date and age. The new calculation belongs in `Contact` and is exposed through [IContact](../../OSDevGrp.OSIntranet.Domain.Interfaces/Contacts/IContact.cs#L8); the upstream query uses the result for filtering and the Web API maps it to its own DTO. The BFF only localizes the returned values.

## Goal

Make contact data and localized display information available through the BFF to authorized users. Keep birthday selection and calculation consistent by doing both upstream; leave React and the upstream contact list and detail contracts unchanged.

## User Stories

- As an authorized contacts user, I want to browse contacts and open one by external identifier so that I can find their name, phone numbers, and email address.
- As an authorized contacts user, I want to see whose birthday falls within a chosen number of days and how old each person will turn so that I can plan ahead.
- As a React developer, I want the BFF to supply localized labels, predictable response shapes, and meaningful error statuses so that the future UI can display the results without duplicating backend rules.

## Acceptance Criteria

1. `GET /api/contact` and `GET /api/contact/contacts` return the same JSON shape: `ContactsResponseDto` with a `contacts` collection of `ContactInfoDto` and `staticTexts`. `GET /api/contact/{externalIdentifier}` returns `ContactResponseDto`, inheriting `ContactDto`, with flat contact fields plus `staticTexts` and no `contact` property. `GET /api/contact/withbirthdays?withinDays=N` returns `UpcommingBirthdaysResponseDto` with an `upcommingBirthdays` collection and `staticTexts`. Each birthday entry includes the contact information, `dateOfBirth` mapped from `Birthday`, and `upcommingBirthday` and `upcommingAge` value displayers.
2. The BFF contact controller uses the `Contact` policy, matching the accounting policy except that it requires `ContactsClaimType` instead of `AccountingClaimType`. Each contact query feature implements `IPermissionVerifiable<TRequest>` and requires both `HasContactsAccess` for the request user and `HasMicrosoftToken` for the request access token. The gateway forwards the current user's bearer token to upstream contact routes.
3. The detail route requires an external identifier of 1–256 characters. For an unknown identifier, the shared [ProblemDetailsFactory](../../OSDevGrp.OSIntranet.Bff.WebApi/Filters/ErrorHandling/ProblemDetailsFactory.cs#L15) maps `ServiceGatewayNotFoundException` to `404 Not Found` ProblemDetails with a safe message that does not expose upstream error details. The BFF birthday route requires an explicitly supplied integer `withinDays` annotated with `[Range(0, 365)]`; missing, malformed, or out-of-range values return 400 ProblemDetails. The upstream route retains its existing `[Range(0, 365)]` attribute. Apply the accounting controller's ProblemDetails conventions to the remaining errors.
4. `IContactServiceGateway` exposes `GetContactsAsync(CancellationToken)`, `GetContactAsync(string externalIdentifier, CancellationToken)`, and `GetUpcommingBirthdays(int withinDays, CancellationToken)`, with optional cancellation tokens. List and detail use the existing `ContactModel`; the birthday operation uses the regenerated upstream response model so the calculated date and age reach the feature. Only contact detail opts in to translating upstream 404 into `ServiceGatewayNotFoundException`, modeled on `ServiceGatewayBadRequestException` and preserving the upstream exception as its inner exception. Callers that do not opt in, including accounting, retain the existing unsupported-status behavior for 404. Other status mappings remain unchanged. Tests cover both conversion paths and the resulting 404 ProblemDetails.
5. `ContactsFeature`, `ContactFeature`, and `UpcommingBirthdaysFeature` follow the existing page request, response, and query conventions and return the requested contact data and static texts. List and detail include `Contacts` and the name, phone, and email labels; birthdays additionally include `UpcommingBirthdays` and `DateOfBirth`. Authenticated index responses include `Contacts` alongside their existing navigation labels; anonymous responses do not.
6. `Contact` implements `IContact.GetUpcomingBirthday(DateOnly referenceDate)`, returning an immutable `IBirthday` with get-only `DateOnly Date` and `ushort Age`, matching the type of `IContact.Age`, or `null` if no birthday is recorded. The result's `Age` is the age the contact will turn on `Date`; `IContact.Age` continues to mean current age. The upstream query captures one server-local date per request and uses the same calculated result for selection and response mapping. It excludes contacts without a recorded birthday, includes both ends of the window, and preserves year rollover and the existing `AddYears` leap-day rule. The Web API maps each match to its own DTO with the existing contact fields, the upcoming calendar date (not a timestamp), and the `ushort` `Age` annotated with `[Range(0, ushort.MaxValue)]` to declare a minimum of 0 in OpenAPI; it does not serialize the domain interface directly.
7. The BFF birthday feature only maps entries with a recorded `Birthday`. If upstream returns an entry without one, the BFF skips it and logs an upstream contract violation without logging contact details or substituting a date. It preserves the relative order of the remaining entries and uses the returned date and age without recalculating them or consulting its own clock. It formats the date as a long date in the request culture without a time-zone conversion and the age using `AgeAndYears`, with `UpcommingBirthday` and `Age` as the respective display labels.
8. Contact DTOs expose and map the fields and validation metadata in the [source requirements](../../TODO.md): required external identifier and display name (1–256 characters); optional given, middle, surname and full names (0–256); optional phone numbers (0–32) and email (0–256) with the specified patterns; and required date of birth and displayers for birthday entries. Collection responses expose their required collection and static texts; the flat detail response exposes required static texts without adding a nested contact.
9. Upstream tests cover birthday window boundaries, year rollover, leap-day behavior, missing birth dates, and the calculated response fields. BFF tests cover skipping and logging malformed upstream entries without dropping valid ones, localization of upstream values and preservation of order, gateway calls and error translation, query dependencies and results, both feature permission checks, the authenticated index label, controller response shapes and validation, and each new static text key. Tests assert one behavior each and require no live Microsoft Graph token. The static text provider supplies the exact Danish values below.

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
   | `UpcommingBirthday` | Fødselsdag |
   | `UpcommingBirthdays` | Fødselsdage |
   | `Age` | Alder |
   | `AgeAndYears` | `{0} år` |

10. The upstream Swagger document declares `404` on the contact detail operation and describes its existing response without changing runtime behavior or adding 404 to unrelated operations. Regenerate the client through the existing post-build pipeline and verify that it still exposes status 404 to the gateway. The BFF OpenAPI document separately declares `404` with `ProblemDetails` and `application/problem+json` on its contact detail operation. Verify both documents.

## Scope

### In scope

- Read-only contact endpoints, authorization, DTOs, and validation in BFF Web API.
- The domain birthday calculation and `IBirthday` contract, upstream birthday selection and response mapping, and regeneration of the Web API client.
- OpenAPI metadata for the contact detail 404 in both APIs, without changing the existing upstream runtime response.
- The gateway and its contract, contact queries and models, localized static texts, and the authenticated index label in the BFF service gateway and domain-service projects and their interfaces.
- Contact fixtures in BFF ServiceGateways.TestData, automated coverage in BFF ServiceGateways.Tests, DomainServices.Tests, and WebApi.Tests, and upstream coverage in Domain.Tests, BusinessLogic.Tests, and WebApi.Tests.

### Out of scope

- React implementation and automated React tests.
- Live Microsoft Graph integration tests, contact writes, and runtime changes to the upstream contact list or detail responses or the existing `Birthday` field type.

## Risks

- Existing consumers of the upstream birthday endpoint need to keep receiving the existing contact fields. The generated client must match the updated birthday response contract.
- The generated `ContactModel.Birthday` stays nullable because it also represents companies and people without a recorded birthday. The upstream filter and the BFF's defensive check protect the required `dateOfBirth` on the birthday-only DTO.
- A global 404 translation would change existing gateway behavior. Limit the new translation to contact detail and retain regression coverage for callers that do not opt in.
