# Implementing contacts into the React application

## General informations

We gona implement logic in the following projects:

* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways
* OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces
* OSDevGrp.OSIntranet.Bff.DomainServices
* OSDevGrp.OSIntranet.Bff.WebApi
* osdevgrp.osintranet.react

We gona create tests for functionality in the following projects:

* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests
* OSDevGrp.OSIntranet.Bff.DomainServices.Tests
* OSDevGrp.OSIntranet.Bff.WebApi.Tests

## Expose and usage of user information for access to contacts

### Business goal

In the Domain Service layer for Backend For Frontend application we need functionality to validate whether the user has access to contacts and which default values the user has in this area. The WebApi in the Backend For Frontend application should expose information about whether the user has access to contacts, which default country code the user gona use and static texts for contacts area.

From the user info component in the React application you are able to see whether the login user has permission to access contacts and which default values the user has in the contact area.

### Acceptance criterias

* StaticTextKey exposed the following enums:
  * Contacts
  * DefaultCountryCode
* StaticTextProvider exposes the following danish texts for the following new enums:
  * Contacts "Kontakter"
  * DefaultCountryCode "Primær landekode"
* Each new static text key at StaticTextKey are tested with a new TestCase for GetStaticTextAsync_WhenCalledWithSpecificStaticTextKey_ReturnsExpectedStaticText
* ClaimTypes defines the following claims:
  * ContactsClaimType: "urn:osdevgrp:osintranet:claims:contacts"
  * CountryCodeClaimType: "urn:osdevgrp:osintranet:claims:countrycode"
  * MicrosoftTokenClaimType: "urn:osdevgrp:osintranet:claims:tokens:external:microsoft"
* IPermissionChecker exposes the following logic:
  * HasContactsAccess which returns whether an user has the ContactsClaimType
  * HasMicrosoftToken which returns whether an user has the MicrosoftTokenClaimType whit an non nullable, non empty or non white space value
* IUserHelper exposes the following logic:
  * GetDefaultCountryCode which returns a nullable string containing the value from a users CountryCodeClaimType - if the user does not have the claim or the claim value is null, empty or a white space value null is returned
* IUserInfoModel exposes the folloing properties which are initialized by the contructor:
  * HasContactsAccess which indicates where the user has access to contacts
  * DefaultCountryCode (nullable string) which gives the default counting code the user gona use
* IUserInfoModel does not expose any information about where the user has the MicrosoftTokenClaimType
* GetUserInfoAsync at IUserInfoProvider initialize the new properties in IUserInfoModel by calling the following methods on IUserHelper:
  * HasContactsAccess which can done as IUserHelper inherits from IPermissionChecker
  * GetDefaultCountryCode
* The UserInfoResponse are unchanged as the new values are set and exposed on IUserInfoModel
* GetStaticTextSpecifications at UserInfoFeature are expanded with the following static text keys:
  * Contacts
  * DefaultCountryCode
* The public static class named ContactRuleSetSpecifications are created in the WebApi folder "Controllers/Contact/Dtos" with the following constants
  * CountryCodeMinLength with the value equal to 1
  * CountryCodeRegexPattern with the value equal to "[A-Z]{1,4}"
* UserInfoDto exposes the following properties which are mapped from IUserInfo:
  * HasContactsAccess as a requried bool decorated with the Required Attribute
  * DefaultCountryCode as a nonrequired nullable string decorated with the following attributes:
    * MinLength using a the CountryCodeMinLength constant
    * RegularExpression using a the CountryCodeRegexPattern constant
* StaticTextHelper exposes the following methods:
  * getContactsText which resolves the static text with the key Contacts
  * getDefaultCountryCodeText which resolves the static text with the key DefaultCountryCode
* AuthorizationHelper exposes the following method:
  * hasContactsAccess which uses the userInfo to resolve whether the user has access to contacts
* getPermissionsContent on the UserInfo component are updated with a getPermissionContent using the hasContactsAccess and the static text helper for contacts - this information should be placed between the permission text and the permission content for accountings
* getContactsContent are added to the UserInfo implemening the following logic:
  * if the user does not have access to contacts the do not show anything
  * if the user has acccess to contacts make a card using the static text for contacts as title, the static text for the default contry code as the first text line and the user default country code as a second text line (se how it's is done in getFinancialManagementContent)
* UserInfo calls the getContactsContent between getPermissionsContent and getFinancialManagementContent
* Test methods only test one thing
* Don't make automated tests for the React application as we test this manually
