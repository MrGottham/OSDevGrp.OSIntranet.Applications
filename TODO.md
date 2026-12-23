# Implementing contacts into the React application

## General informations

We gona implement logic in the following projects:

* OSDevGrp.OSIntranet.WebApi
* OSDevGrp.OSIntranet.WebApi.ClientApi
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces
* OSDevGrp.OSIntranet.Bff.ServiceGateways
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.DomainServices
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.WebApi
* **OUT-OF-SCOPE**: osdevgrp.osintranet.react

We gona create tests for functionality in the following projects:

* OSDevGrp.OSIntranet.WebApi.Tests
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.DomainServices.Tests
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.WebApi.Tests

## Filtering contacts from the backend WebApi

### Business goal

The domain model `Contact` in `OSDevGrp.OSIntranet.Domain` supports filtering using the method `IsMatch`. The query handler `GetMatchingContactCollectionQueryHandler` at `OSDevGrp.OSIntranet.BusinessLogic` supports getting contacts and filtering them based on values in the `IGetMatchingContactCollectionQuery`.

At the backend WebApi `OSDevGrp.OSIntranet.WebApi` we want to take advance of this filtering possibilities. We want to have an optional query filter parameter on the endpoint which gets contacts `ContactsAsync`. When the optional query filter parameter is a null, empty or whitespace string we gona use the existing logic. When the optional query filter parameter is sets we gona use the `IGetMatchingContactCollectionQuery` with the filter and all search options set to true.

From the contact service gateway in the Backend for Frontend applicaiton for now we just gona send null as the filter.

[TBD]

### Acceptance criterias

* `ContactsAsync` has an optional query parameter named `filter`
* The optional query parameter has a min length equal to 0
* The optional query parameter has a max length equal to 256
* `ContactsAsync` uses the existing logic when the option query parameter is null, empty or whitespace
* `ContactsAsync` uses the `GetMatchingContactCollectionQueryHandler` when the optional query parameter is set
* `GetMatchingContactCollectionQueryHandler` is executed with as `IGetMatchingContactCollectionQuery` including the optional query parameter and all serach options set to true
