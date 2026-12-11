# Implementing contacts into the React application

## General informations

We gona implement logic in the following projects:

* OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces
* OSDevGrp.OSIntranet.Bff.ServiceGateways
* OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces
* OSDevGrp.OSIntranet.Bff.DomainServices
* OSDevGrp.OSIntranet.Bff.WebApi
* Upstream birthday operation: OSDevGrp.OSIntranet.Domain.Interfaces, OSDevGrp.OSIntranet.Domain, OSDevGrp.OSIntranet.BusinessLogic and its affected query contracts, OSDevGrp.OSIntranet.WebApi, and the regenerated OSDevGrp.OSIntranet.WebApi.ClientApi contract
* Upstream contact detail: document its existing 404 response in Swagger; do not change its runtime response.
* **OUT-OF-SCOPE**: osdevgrp.osintranet.react

We gona create tests for functionality in the following projects:

* OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData
* OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests
* OSDevGrp.OSIntranet.Bff.DomainServices.Tests
* OSDevGrp.OSIntranet.Bff.WebApi.Tests
* OSDevGrp.OSIntranet.Domain.Tests, OSDevGrp.OSIntranet.BusinessLogic.Tests, and OSDevGrp.OSIntranet.WebApi.Tests for the upstream calculation, filtering, and response contract

## Expose and usage of user information for access to contacts

### Business goal

The Backend for Frontend (BFF) Web API will expose three read operations for a future React contacts view. See the [approved PRD](tasks/2026-12-11-expose-bff-contacts/PRD.md) for the codebase map and scope.

* `GET /api/contact` (also `GET /api/contact/contacts`) returns all contacts.
* `GET /api/contact/{externalIdentifier}` returns the requested contact.
* `GET /api/contact/withbirthdays?withinDays=N` returns contacts with upcoming birthdays and the age each person will turn.

### Acceptance criterias

#### Upstream birthday operation

* Define `IUpcomingBirthday` in `OSDevGrp.OSIntranet.Domain.Interfaces/Contacts` with get-only `DateOnly Date` and `int Age` properties. Provide an immutable implementation in `OSDevGrp.OSIntranet.Domain`.
* `IContact` exposes `IUpcomingBirthday? GetUpcomingBirthday(DateOnly referenceDate)`, implemented by `Contact`. It returns `null` when no birthday is recorded. The result's `Age` is the age the contact will turn on `Date`; the existing `IContact.Age` still means current age.
* The upstream `GET /api/contact/withbirthdays` response includes each matching contact's upcoming birthday as a calendar date (not a timestamp) and the integer age the contact will turn on that date. Keep the existing contact fields, including `Birthday`, and leave the upstream list and detail contracts unchanged.
* Annotate the upstream birthday response DTO's integer `Age` with `[Range(0, int.MaxValue)]` to declare a minimum of 0. Keep `[Range(0, 365)]` on the upstream `withinDays` query parameter.
* The upstream query captures server-local today once per request and passes it to `GetUpcomingBirthday`. It uses the same result to filter and populate the response, excluding contacts with no recorded birthday. The Web API maps that result to its own DTO rather than serializing `IUpcomingBirthday` directly.
* Preserve upstream result order and the inclusive window: `withinDays=0` includes birthdays today, and birthdays exactly `withinDays` days away are included. Preserve the existing `AddYears` rule, including year rollover and February 29 falling on February 28 in non-leap years.
* The generated Web API client exposes the birthday response's calculated date and age. Regenerate it from the upstream contract rather than editing it by hand.
* Upstream tests cover birthdays today, the end of the window, year rollover, leap-day behavior, missing birth dates, and the calculated response fields without live Microsoft Graph calls.

#### BFF contacts

* The interface named IContactServiceGateway has been added to OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces
* The IContactServiceGateway exposes the following methods:
  * Task<IEnumerable<ContactModel>> GetContactsAsync(CancellationToken cancellationToken = default)
  * Task<ContactModel> GetContactAsync(string externalIdentifier, CancellationToken cancellationToken = default)
  * `GetUpcommingBirthdays(int withinDays, CancellationToken cancellationToken = default)` returns an asynchronous collection of the generated upstream birthday response model, retaining the contact data, upcoming calendar date, and age.
* The gateway uses the existing generated `IWebApiClient`: `ContactAllAsync` (or its `ContactsAsync` alias), `ContactAsync`, and `WithbirthdaysAsync`.
* The existing `WebApiClientSecurityHandler` forwards the current user's bearer token to upstream contact routes, as it does for accounting and common routes.
* Add `ServiceGatewayNotFoundException` to `OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces/Exceptions`, following the `ServiceGatewayBadRequestException` pattern and preserving the original exception as the inner exception.
* `WebApiClientExceptionExtensions` translates upstream 404 to `ServiceGatewayNotFoundException` only when the caller opts in. Only contact detail opts in. Preserve the existing mappings for other statuses and the existing unsupported-status behavior for 404 when callers do not opt in, including accounting.
* Gateway tests follow the `AccountingGateway` pattern and cover client calls, error translation, and bearer-token forwarding without requiring a live Microsoft Graph token.
* The IStaticTextProvider at OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces exposes the following static text keys:
  * DisplayName
  * GivenName
  * MiddleName
  * Surname
  * FullName
  * PrimaryPhone
  * SecondaryPhone
  * HomePhone
  * MobilePhone
  * MailAddress
  * DateOfBirth
  * UpcommingBirthday
  * UpcommingBirthdays
  * Age
  * AgeAndYears
* The StaticTextProvider at OSDevGrp.OSIntranet.Bff.DomainServices provides the following danish texts for the added static text keys:
  * DisplayName: "Navn"
  * GivenName: "Fornavn"
  * MiddleName: "Mellemnavn(e)"
  * Surname: "Efternavn"
  * FullName: "Navn"
  * PrimaryPhone: "Primær telefonnummer"
  * SecondaryPhone: "Sekundær telefonnummer"
  * HomePhone: "Telefonnummer (hjem)"
  * MobilePhone: "Telefonnummer (mobil)"
  * MailAddress: "Mailadresse"
  * DateOfBirth: "Fødselsdato"
  * UpcommingBirthday: "Fødselsdag"
  * UpcommingBirthdays: "Fødselsdage"
  * Age: "Alder"
  * AgeAndYears: "{0} år"
* Each added static text key are tests with a test case for GetStaticTextAsync_WhenCalledWithSpecificStaticTextKey_ReturnsExpectedStaticText
* The public class named ContactsRequest are created in the folder named Features/Queries/Contact/Contacts at OSDevGrp.OSIntranet.Bff.DomainServices
* The ContactsRequest inherits from PageRequestBase without any more properties
* The public class named ContactsResponse are created in the folder named Features/Queries/Contact/Contacts at OSDevGrp.OSIntranet.Bff.DomainServices
* The class ContactsResponse inherits from PageResponseBase
* The class ContactsResponse exposes the get only propterty IReadOnlyCollection<ContactModel> Contacts initialized by the constructor
* The internal class named ContactsFeature are created in the folder named Features/Queries/Contact/Contacts at OSDevGrp.OSIntranet.Bff.DomainServices
* The ContactsFeature inherits from PageFeatureBase<ContactsRequest, ContactsResponse, object>
* The ContactsFeature uses the GetContactsAsync at IContactServiceGateway to get all contacts
* The ContactsFeature defines the following static text keys at GetStaticTextSpecifications
  * Contacts
  * DisplayName
  * GivenName
  * MiddleName
  * Surname
  * FullName
  * PrimaryPhone
  * SecondaryPhone
  * HomePhone
  * MobilePhone
  * MailAddress
* The public class named ContactRequest are created in the folder named Features/Queries/Contact/Contact at OSDevGrp.OSIntranet.Bff.DomainServices
* The ContactRequest inherits from PageRequestBase
* The ContactRequest exposed the get only property string ExternalIdentifier initializedc by the constructor
* The public class named ContactResponse are created in the folder named Features/Queries/Contact/Contact at OSDevGrp.OSIntranet.Bff.DomainServices
* The class ContactResponse inherits from PageResponseBase
* The class ContactResponse exposes the get only propterty ContactModel Contact initialized by the constructor
* The internal class named ContactFeature are created in the folder named Features/Queries/Contact/Contact at OSDevGrp.OSIntranet.Bff.DomainServices
* The ContactFeature inherits from PageFeatureBase<ContactRequest, ContactResponse, object>
* The ContactFeature uses the GetContactAsync at IContactServiceGateway to get the contact requested with external identifier in the request
* The ContactFeature defines the following static text keys at GetStaticTextSpecifications
  * Contacts
  * DisplayName
  * GivenName
  * MiddleName
  * Surname
  * FullName
  * PrimaryPhone
  * SecondaryPhone
  * HomePhone
  * MobilePhone
  * MailAddress
* The public class named UpcommingBirthdayModel are created in the folder named Features/Queries/Contact/UpcommingBirthdays at OSDevGrp.OSIntranet.Bff.DomainServices
* The UpcommingBirthdayModel inhertis from ContactModel
* The UpcommingBirthdayModel exposes a get/init IValueDisplayer property named UpcommingBirthday
* The UpcommingBirthdayModel exposes a get/init IValueDisplayer property named UpcommingAge
* The public class named UpcommingBirthdaysRequest are created in the folder named Features/Queries/Contact/UpcommingBirthdays at OSDevGrp.OSIntranet.Bff.DomainServices
* The UpcommingBirthdaysRequest inherits from PageRequestBase
* The UpcommingBirthdaysRequest exposed the get only property int WithinDays initializedc by the constructor
* The public class named UpcommingBirthdaysResponse are created in the folder named Features/Queries/Contact/UpcommingBirthdays at OSDevGrp.OSIntranet.Bff.DomainServices
* The class UpcommingBirthdaysResponse inherits from PageResponseBase
* The class UpcommingBirthdaysResponse exposes the get only propterty IReadOnlyCollection<UpcommingBirthdayModel> Contacts initialized by the constructor
* The internal class named UpcommingBirthdaysFeature are created in the folder named Features/Queries/Contact/UpcommingBirthdays at OSDevGrp.OSIntranet.Bff.DomainServices
* The UpcommingBirthdaysFeature inherits from PageFeatureBase<UpcommingBirthdaysRequest, UpcommingBirthdaysResponse, object>
* The UpcommingBirthdaysFeature uses the GetUpcommingBirthdays at IContactServiceGateway to get the contacts with upcomming birthdays within the number of days requested by the property in request
* The feature preserves upstream order and uses the upstream calculated birthday date and age without recomputing them or consulting a local clock.
* Keep `ContactModel.Birthday` nullable for general contact responses, including companies and people without a recorded birthday. Before mapping a birthday result, `UpcommingBirthdaysFeature` checks that `Birthday` is present. If it is missing, skip the entry and log an upstream contract violation without logging contact details. Do not substitute a date; preserve the relative order of the remaining entries.
* The UpcommingBirthdaysFeature implement logic to make an IValueDisplayer for the UpcommingBirthday for each retrieved contact base on the following:
  * The Label are initialized using the static text provider to get the static text for the static text key UpcommingBirthday
  * Format the upstream upcoming birthday as a long date using the request culture, without a time-zone conversion.
* The UpcommingBirthdaysFeature implement logic to make an IValueDisplayer for the UpcommingAge for each retrieved contact base on the following:
  * The Label are initialized using the static text provider to get the static text for the static text key Age
  * Pass the upstream upcoming age to the static text provider as the argument for `AgeAndYears`.
* The UpcommingBirthdaysFeature defines the following static text keys at GetStaticTextSpecifications
  * Contacts
  * UpcommingBirthdays
  * DisplayName
  * GivenName
  * MiddleName
  * Surname
  * FullName
  * PrimaryPhone
  * SecondaryPhone
  * HomePhone
  * MobilePhone
  * MailAddress
  * DateOfBirth
* Both ContactsFeature, ContactFeature and UpcommingBirthdaysFeature implements the interface IPermissionVerifiable making sure that the security context from the request has the following permissions
  * Has access to contacts by calling HasContactsAccess at IPermissionChecker with the user from the security context
  * Has a Microsoft Token by calling HasMicrosoftToken at IPermissionChecker with the access token from the security context
* All new feature ContactsFeature, ContactFeature and UpcommingBirthdaysFeature are tests by the samme pattern as AccountingFeature which includes:
  * Testing ExecuteAsync with expected call to dependencies
  * Testing ExecuteAsync to return the correct static texts (one test case to each static text key)
  * Testing ExecuteAsync to return the correct contacts
  * Testing that the upstream date and age are localized without recalculation and that upstream order is preserved.
  * Testing that an upstream entry without `Birthday` is omitted from the birthday response and logged as a contract violation while valid entries are still returned.
  * Testing VerifyPermissionAsync with expected call to dependencies
  * Testing VerifyPermissionAsync to return correctly
* `IndexFeature` includes the existing `Contacts` static text for authenticated users, alongside `Accountings`, but not for anonymous users.
* Tests verify when `IndexFeature` includes the `Contacts` label.
* The constant named Contact with the value "Contact" has been added to the existing class named Policies at OSDevGrp.OSIntranet.Bff.WebApi
* A new policy named by the Contact at Policies has been added in Program - this policy matches the Accounting but has the required claim named by the constant ContactsClaimType instead of the claim named by the constant AccountingClaimType
* The new Controller named ContactController has been added in the folder named Controllers/Contact in OSDevGrp.OSIntranet.Bff.WebApi
* The ContactController inherits from ControllerBase
* The ContactController is authorized by the Contact policy
* The ContactController is decorated with the ApiControllerAttribute
* The ContactController's route is: api/contact
* The following internal constants has been added to ValidationValues in OSDevGrp.OSIntranet.Bff.WebApi
  * ContactExternalIdentifierMinLength = 1
  * ContactExternalIdentifierMaxLength = 256
  * DisplayNameMinLength = 1
  * DisplayNameMaxLength = 256
  * GivenNameMinLength = 0
  * GivenNameMaxLength = 256
  * MiddleNameMinLength = 0
  * MiddleNameMaxLength = 256
  * SurnameMinLength = 0
  * SurnameMaxLength = 256
  * FullNameMinLength = 0
  * FullNameMaxLength = 256
  * PhoneNumberMinLength = 0
  * PhoneNumberMaxLength = 32
  * PhoneNumberRegexPattern = ^[\+]?[0-9\s]+$
  * ContactMailAddressMinLength = 0
  * ContactMailAddressMaxLength = 256
  * ContactMailAddressRegexPattern = ^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$
* The public abstract Dto (class) named ContactIdentificationDtoBase are created in the folder named Controllers/Contact/Dtos at OSDevGrp.OSIntranet.Bff.WebApi
* The ContactIdentificationDtoBase exposes a get/init string property named ExternalIdentifier
* The ExternalIdentifier is required and decorated with the required validation attribute
* The ExternalIdentifier is decorated with a min length validation attribute with the value from ContactExternalIdentifierMinLength at ValidationValues
* The ExternalIdentifier is decorated with a max length validation attribute with the value from ContactExternalIdentifierMaxLength at ValidationValues
* The public Dto (class) named ContactNameDto are created in the folder named Controllers/Contact/Dtos at OSDevGrp.OSIntranet.Bff.WebApi
* The ContactNameDto inherits from ContactIdentificationDtoBase
* The ContactNameDto exposes a get/init string property named DisplayName
* The DisplayName is required and decorated with the required validation atttribute
* The DisplayName is decorated with a min length validation attribute with the value from DisplayNameMinLength at ValidationValues
* The DisplayName is decorated with a max length validation attribute with the value from DisplayNameMaxLength at ValidationValues
* The ContactNameDto exposes a get/init nullable string property named GivenName
* The GivenName is decorated with a min length validation attribute with the value from GivenNameMinLength at ValidationValues
* The GivenName is decorated with a max length validation attribute with the value from GivenNameMaxLength at ValidationValues
* The ContactNameDto exposes a get/init nullable string property named MiddleName
* The MiddleName is decorated with a min length validation attribute with the value from MiddleNameMinLength at ValidationValues
* The MiddleName is decorated with a max length validation attribute with the value from MiddleNameMaxLength at ValidationValues
* The ContactNameDto exposes a get/init nullable string property named Surname
* The Surname is decorated with a min length validation attribute with the value from SurnameMinLength at ValidationValues
* The Surname is decorated with a max length validation attribute with the value from SurnameMaxLength at ValidationValues
* The ContactNameDto exposes a get/init nullable string property named FullName
* The FullName is decorated with a min length validation attribute with the value from FullNameMinLength at ValidationValues
* The FullName is decorated with a max length validation attribute with the value from FullNameMaxLength at ValidationValues
* The ContactNameDto exposes an internal mapping function with can map an ContactModel to a ContactNameDto
* The public Dto (class) named ContactInfoDto are created in the folder named Controllers/Contact/Dtos at OSDevGrp.OSIntranet.Bff.WebApi
* The ContactInfoDto inherits from ContactNameDto
* The ContactInfoDto exposes a get/init nullable string property named PrimaryPhone
* The PrimaryPhone is decorated with a min length validation attribute with the value from PhoneNumberMinLength at ValidationValues
* The PrimaryPhone is decorated with a max length validation attribute with the value from PhoneNumberMaxLength at ValidationValues
* The PrimaryPhone is decorated with a regular expression validation attribute using the value from PhoneNumberRegexPattern at ValidationValues
* The ContactInfoDto exposes a get/init nullable string property named SecondaryPhone
* The SecondaryPhone is decorated with a min length validation attribute with the value from PhoneNumberMinLength at ValidationValues
* The SecondaryPhone is decorated with a max length validation attribute with the value from PhoneNumberMaxLength at ValidationValues
* The SecondaryPhone is decorated with a regular expression validation attribute using the value from PhoneNumberRegexPattern at ValidationValues
* The ContactInfoDto exposes a get/init nullable string property named HomePhone
* The HomePhone is decorated with a min length validation attribute with the value from PhoneNumberMinLength at ValidationValues
* The HomePhone is decorated with a max length validation attribute with the value from PhoneNumberMaxLength at ValidationValues
* The HomePhone is decorated with a regular expression validation attribute using the value from PhoneNumberRegexPattern at ValidationValues
* The ContactInfoDto exposes a get/init nullable string property named MobilePhone
* The MobilePhone is decorated with a min length validation attribute with the value from PhoneNumberMinLength at ValidationValues
* The MobilePhone is decorated with a max length validation attribute with the value from PhoneNumberMaxLength at ValidationValues
* The MobilePhone is decorated with a regular expression validation attribute using the value from PhoneNumberRegexPattern at ValidationValues
* The ContactInfoDto exposes a get/init nullable string property named MailAddress
* The MailAddress is decorated with a min length validation attribute with the value from ContactMailAddressMinLength at ValidationValues
* The MailAddress is decorated with a max length validation attribute with the value from ContactMailAddressMaxLength at ValidationValues
* The MailAddress is decorated with a regular expression validation attribute using the value from ContactMailAddressRegexPattern at ValidationValues
* The ContactInfoDto exposes an internal mapping function with can map an ContactModel to a ContactInfoDto
* The public Dto (class) named ContactDto are created in the folder named Controllers/Contact/Dtos at OSDevGrp.OSIntranet.Bff.WebApi
* The ContactDto inherits from ContactInfoDto
* The ContactDto exposes an internal mapping function with can map an ContactModel to a ContactDto
* The public Dto (class) named UpcommingBirthdayDto are created in the folder named Controllers/Contact/Dtos at OSDevGrp.OSIntranet.Bff.WebApi
* The UpcommingBirthdayDto inherits from ContactInfoDto
* The UpcommingBirthdayDto exposes a get/init date time offset property named DateOfBirth
* The DateOfBirth is required and decorated with the required validation atttribute
* The UpcommingBirthdayDto exposes a get/init ValueDisplayerDto property named UpcommingBirthday
* The UpcommingBirthday is required and decorated with the required validation atttribute
* The UpcommingBirthdayDto exposes a get/init ValueDisplayerDto property named UpcommingAge
* The UpcommingAge is required and decorated with the required validation atttribute
* The UpcommingBirthdayDto exposes an internal mapping function with can map an UpcommingBirthdayModel to a UpcommingBirthdayDto
* The DateOfBirth are mapped from Birthday at the UpcommingBirthdayModel
* The public Dto (class) named ContactsResponseDto are created in the folder named Controllers/Contact/Dtos at OSDevGrp.OSIntranet.Bff.WebApi
* The ContactsResponseDto exposes a get/init IReadOnlyCollection<ContactInfoDto> property named Contacts
* The Contacts is required and decorated with the required validation atttribute
* The ContactsResponseDto exposes a get/init IReadOnlyCollection<StaticTextDto> property named StaticTexts
* The StaticTexts is required and decorated with the required validation atttribute
* The ContactsResponseDto exposes an internal mapping function with can map an ContactsResponse to a ContactsResponseDto
* The public Dto (class) named ContactResponseDto are created in the folder named Controllers/Contact/Dtos at OSDevGrp.OSIntranet.Bff.WebApi
* `ContactResponseDto` inherits from `ContactDto`. The detail JSON contains flat contact fields plus `staticTexts`, with no nested `Contact` property.
* The ContactResponseDto exposes a get/init IReadOnlyCollection<StaticTextDto> property named StaticTexts
* The StaticTexts is required and decorated with the required validation atttribute
* The ContactResponseDto exposes an internal mapping function with can map an ContactResponse to a ContactResponseDto
* The public Dto (class) named UpcommingBirthdaysResponseDto are created in the folder named Controllers/Contact/Dtos at OSDevGrp.OSIntranet.Bff.WebApi
* The UpcommingBirthdaysResponseDto exposes a get/init IReadOnlyCollection<UpcommingBirthdayDto> property named UpcommingBirthdays
* The UpcommingBirthdays is required and decorated with the required validation atttribute
* The UpcommingBirthdaysResponseDto exposes a get/init IReadOnlyCollection<StaticTextDto> property named StaticTexts
* The StaticTexts is required and decorated with the required validation atttribute
* The UpcommingBirthdaysResponseDto exposes an internal mapping function with can map an UpcommingBirthdaysResponse to a UpcommingBirthdaysResponseDto
* The ContactController implements the method Task<IActionResult> ContactsAsync([FromServices] IQueryFeature<ContactsRequest, ContactsResponse> queryFeature, CancellationToken cancellationToken)
* The ContactsAsync uses the empty route as well as the "contacts" route
* The ContactsAsync produces a ContactsResponseDto with the MediaTypeNames.Application.Json on success
* The ContactsAsync produces the same ProblemDetails as methods within the AccountingController
* The ContactController implements the method Task<IActionResult> ContactAsync([FromServices] IQueryFeature<ContactRequest, ContactResponse> queryFeature, [FromRoute][Required][MinLength(ValidationValues.ContactExternalIdentifierMinLength)][MaxLength(ValidationValues.ContactExternalIdentifierMaxLength)]string externalIdentifier, CancellationToken cancellationToken)
* The ContactAsync uses the route "{externalIdentifier}"
* The ContactAsync produces a ContactResponseDto with the MediaTypeNames.Application.Json on success
* `ProblemDetailsFactory` maps `ServiceGatewayNotFoundException` to `404 Not Found` ProblemDetails with a safe message that does not expose upstream error details. The detail action uses this shared handling for unknown identifiers and follows `AccountingController` conventions for other errors.
* Declare `404` on the upstream contact detail action so Swashbuckle documents its existing response accurately. Do not add a blanket 404 in the shared response filter. Regenerate the Web API client through the existing post-build pipeline and verify that the generated client still exposes status 404 to the gateway.
* Declare `404` with `ProblemDetails` and `application/problem+json` on the BFF contact detail action. Verify that both OpenAPI documents describe the 404 response for their respective detail operations.
* The birthday action accepts an injected `IQueryFeature<UpcommingBirthdaysRequest, UpcommingBirthdaysResponse>` and a cancellation token, and uses the `withbirthdays` route.
* The `withinDays` query parameter must be explicitly supplied as an integer. Apply `[Range(0, 365)]` for the inclusive bounds. Missing, malformed, or out-of-range values return 400 ProblemDetails.
* The birthday action returns `UpcommingBirthdaysResponseDto` as `application/json` on success and follows `AccountingController` ProblemDetails conventions for other errors.
* BFF controller tests cover the response shapes, the unknown-contact 404, and birthday query validation.
* Error-handling tests verify opt-in 404 translation, unchanged default 404 behavior, and the factory's 404 ProblemDetails without upstream error details.
* Test methods only test one thing
* **OUT-OF-SCOPE**: Don't make automated tests for the React application as we test this manually
