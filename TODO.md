# Implementing contacts into the React application

## General informations

We gona implement logic in the following projects:

* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces
* OSDevGrp.OSIntranet.Bff.DomainServices
* OSDevGrp.OSIntranet.Bff.WebApi
* osdevgrp.osintranet.react

We gona create tests for functionality in the following projects:

* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests
* OSDevGrp.OSIntranet.Bff.DomainServices.Tests
* OSDevGrp.OSIntranet.Bff.WebApi.Tests

## Implementing navigation within the React application

### Business goal

The domain service layer and the service layer exposed whether the user has access to external contacts. This information are exposed the the user info endpoint.

The React application build up navigation to contacts based on whether the authenticated user has access to contacts and access to external contacts.

The React application gets three new components:

* `Contacts` which just have a header with the component name
* `Contact` which just have a header with the component name
* `UpcomingBirthdays` which just have a header with the component name

### Acceptance criterias

* `IUserInfoModel` exposes a get only property named `HasExternalContactsAccess` initialized by the constructor
* `GetUserInfoAsync` at `IUserInfoProvider` initializes the `HasExternalContactsAccess` on `IUserInfoModel` based on whether the user has access to contacts and a non expired microsoft token
* `UserInfoDto` exposed the requried get / init property named `HasExternalContactsAccess` initialized from the `HasExternalContactsAccess` at `IUserInfoModel`
* `AuthorizationHelper` exposed the method `hasExtneralContactsAccess` which returns whether the userInfo:
  * is an authenticated user
  * has contacts access
  * has external contact access by reading the json property `hasExternalContactsAccess` at userInfo
* `hasExtneralContactsAccess` at `AuthorizationHelper` follows the validation patterns from the existing functions
* The `Contacts` component is add exposing just a header with the component name
* The `Contact` component is add exposing just a header with the component name
* The `UpcomingBirthdays` component is add exposing just a header with the component name
* The `Main` component defines the route `contacts` which access the `Contacts` component when the user has access to external contacts; otherwise the `AccessDenied´ component are used
* The `Main` component defines the route `contacts/:externalIdentifier` which access the `Contact` component with the external identifier when the user has access to external contacts; otherwise the `AccessDenied´ component are used
* The `Main` component defines the route `contacts/upcomingbirthdays` which access the `UpcomingBirthdays` component  when the user has access to external contacts; otherwise the `AccessDenied´ component are used
* The `Navigation` component defines the function named `buildContactManagementNavigationContent`
* `buildContactManagementNavigationContent` returns empty (<></>) when the user in the layout context has no access to contacts
* `buildContactManagementNavigationContent` returns a navigation drop down with the static text for contacts
* `buildContactManagementNavigationContent` has a navigation drop down item with the static text for contacts going to the contacts route when the user in the layout context has access to external contacts
* `buildPrimaryNavigationContent` calls `buildContactManagementNavigationContent` just before `buildFinancialManagementNavigationContent`
* `getSecondaryContent` at the `Home` component returns returns empty (<></>) when the user in the layout context has no access to external contacts
* `getSecondaryContent` at the `Home` uses the `UpcomingBirthdays` when the user have access to external contacts
* Test methods only test one thing
* Don't make automated tests for the React application as we test this manually
