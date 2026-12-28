# Implementing contacts into the React application

## General informations

We gona implement logic in the following projects:

* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.WebApi
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.WebApi.ClientApi
* OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces
* OSDevGrp.OSIntranet.Bff.ServiceGateways
* OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces
* OSDevGrp.OSIntranet.Bff.DomainServices
* OSDevGrp.OSIntranet.Bff.WebApi
* **OUT-OF-SCOPE**: osdevgrp.osintranet.react

We gona create tests for functionality in the following projects:

* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.WebApi.Tests
* OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData
* OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests
* OSDevGrp.OSIntranet.Bff.DomainServices.Tests
* OSDevGrp.OSIntranet.Bff.WebApi.Tests

## Filtering contacts from the backend WebApi

Status: closed. See [2026-12-28-bff-filter-contacts-closeout.md](./docs/diary/2026-12-28-bff-filter-contacts-closeout.md).

### Business goal

The backend WebApi `OSDevGrp.OSIntranet.WebApi` now supports filtering contacts at the `GET api/Contact/contacts` endpoint with the optional query parameter `filter`.

At the Backend for Frontend application we want support for filtering contacts when getting them. This includes an optional query parameter named `filter` at the endpoints `GET api/contact` and `GET api/contact/contacts` so the filter can be provided fra the React application.

### Acceptance criterias

* `GetContactsAsync` at `IContactGateway` has a nullable string named `filter` to provide the filter
* `GetContactsAsync` at `ContactGateway` calls the `ContactsAsync` at `IWebApiClient` with the provided filter even when it is null, empty or whitespace
* `ContactsRequest` in `OSDevGrp.OSIntranet.Bff.DomainServices` has a nullable string property named `Filter` initialized by the constructor
* `ContactsFeature` in `OSDevGrp.OSIntranet.Bff.DomainServices` calls `GetContactsAsync` at `IContactGateway` with the filter provided by `ContactsRequest` even when it is null, empty or whitespace
* `ContactsAsync` at `ContactController` has a nullable string named `filter` which has the default value null; the filter has a minimum length of 0 and a maximum length of 256
* `ContactsAsync` at `ContactController` initializes the `ContactsRequest` with the provided filter even when it is null, empty or whitespace
