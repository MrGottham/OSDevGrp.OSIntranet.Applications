# Implementing contacts into the React application

## General informations

We gona implement logic in the following projects:

* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.WebApi
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.WebApi.ClientApi
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.DomainServices
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.WebApi
* osdevgrp.osintranet.react

We gona create tests for functionality in the following projects:

* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.WebApi.Tests
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.DomainServices.Tests
* **OUT-OF-SCOPE**: OSDevGrp.OSIntranet.Bff.WebApi.Tests

## Implementing the Contacts component within the React application

### Business goal

The Backend for Frontend application `OSDevGrp.OSIntranet.Bff.WebApi` now supports getting contacts both with and without a filter. The contacts can be retrived at the `GET /api/contact` endpoint.

At the React application we need to make a new service named `ContactService` which exposes a function named `getContacts` to get contacts. It should be possible to provide a filter to `getContacts`, so the Backend for Frontend application could be called with this filter.

The `Contacts` component shows the `Loading` component when no contacts (content) has been retried from the Backend for Frontend application. When contacts (content) has been retried the `Contacts` component shows a header card deck with contacts information.

### Acceptance criterias

* `ContactService` has been added to the service layer in the React application
* `ContactService` extends `ServiceBase`
* `ContactService` exposes a function named `getContacts`
* `getContacts` takes optional parameter named `filter`
* `getContacts` calls the endpoint to get contacts from Backend for Frontend application' with the provided filter if set; otherwise without any filter
* `getContacts` returns the json from the call when succeed
* `getContacts` implements the same error handling as functions at the `AccountingService`
* `ContactService` are exposed as a service in the `ServiceContext` simular to `AccountingService`
* The `Contacts` component shows the `Loading` component when no contacts (content) has not been retried from the Backend for Frontend application.
* The `Contacts` component shows the `Loading` component while retrieving contacts (content) from the Backend for Frontend application.
* The `Contacts` component uses the `ContactService` to get contacts (content) from Backend for Frontend application.
* The `Contacts` does not support filtering contacts in the scope
* The `Contacts` component uses effects to retrieve contacts
* The `Contacts` component  handles errors with retieving contacts with useErrorBoundary in `react-error-boundary` simular simular to `AccountingService`
* The `Contacts` component shows
  * one header (h1) containing the static text provide by `getContactsText` at `StaticTextHelper` using static texts from the response
  * one card desk based on the contacts in the response
* The `Contacts` make a card for each contact containing:
  * a card title with a card link to the route to the contacts `Contact` component using the external identifier
  * the card link shows the displayName for the contact as text
  * one card text showing the value of the first property (in the order below) that has a value; no label is shown and no card text is rendered when none has a value
    * mailAddress
    * mobilePhone
    * homePhone
    * primaryPhone
    * secondaryPhone
* The `Contacts` component shows only the header when the response contains no contacts (an empty card deck, no message)
* `getContacts` calls `GET /api/contact` (the `/api/contact/contacts` path is not used)

### OpenAPI specification for the Backend for Frontend application

```json
{
  "openapi": "3.2.0",
  "info": {
    "title": "OS Development Group Backend For Frontend API",
    "description": "Web API supporting frontend applications for OS Development Group.",
    "version": "v1"
  },
  "servers": [
    {
      "url": "https://localhost:5001"
    }
  ],
  "paths": {
    "/api/security/login": {
      "get": {
        "tags": [
          "Security"
        ],
        "parameters": [
          {
            "name": "returnUrl",
            "in": "query",
            "required": true,
            "schema": {
              "type": "string"
            }
          }
        ],
        "responses": {
          "302": {
            "description": "Found"
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/security/logout": {
      "get": {
        "tags": [
          "Security"
        ],
        "parameters": [
          {
            "name": "returnUrl",
            "in": "query",
            "required": true,
            "schema": {
              "type": "string"
            }
          }
        ],
        "responses": {
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/security/userinfo": {
      "get": {
        "tags": [
          "Security"
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/UserInfoResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/security/accessdenied": {
      "get": {
        "tags": [
          "Security"
        ],
        "responses": {
          "302": {
            "description": "Found"
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/security/accessdenied/content": {
      "get": {
        "tags": [
          "Security"
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/AccessDeniedContentResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/security/verification": {
      "post": {
        "tags": [
          "Security"
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/GenerateVerificationResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/security/verification/verify": {
      "post": {
        "tags": [
          "Security"
        ],
        "requestBody": {
          "content": {
            "application/json": {
              "schema": {
                "$ref": "#/components/schemas/VerificationRequestDto"
              }
            },
            "text/json": {
              "schema": {
                "$ref": "#/components/schemas/VerificationRequestDto"
              }
            },
            "application/*+json": {
              "schema": {
                "$ref": "#/components/schemas/VerificationRequestDto"
              }
            }
          },
          "required": true
        },
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/VerificationResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/security/antiforgery/token": {
      "get": {
        "tags": [
          "Security"
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/AntiforgeryTokenResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/home/index": {
      "get": {
        "tags": [
          "Home"
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/IndexResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/home/cookie-consent": {
      "get": {
        "tags": [
          "Home"
        ],
        "parameters": [
          {
            "name": "applicationName",
            "in": "query",
            "required": true,
            "schema": {
              "minLength": 1,
              "type": "string"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/CookieConsentResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/home/error": {
      "get": {
        "tags": [
          "Home"
        ],
        "parameters": [
          {
            "name": "errorMessage",
            "in": "query",
            "required": true,
            "schema": {
              "minLength": 1,
              "type": "string"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/ErrorResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/home/notimplemented": {
      "get": {
        "tags": [
          "Home"
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/NotImplementedResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/contact/contacts": {
      "get": {
        "tags": [
          "Contact"
        ],
        "parameters": [
          {
            "name": "filter",
            "in": "query",
            "schema": {
              "maxLength": 256,
              "minLength": 0,
              "type": "string"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/ContactsResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/contact": {
      "get": {
        "tags": [
          "Contact"
        ],
        "parameters": [
          {
            "name": "filter",
            "in": "query",
            "schema": {
              "maxLength": 256,
              "minLength": 0,
              "type": "string"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/ContactsResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/contact/withbirthdays": {
      "get": {
        "tags": [
          "Contact"
        ],
        "parameters": [
          {
            "name": "withinDays",
            "in": "query",
            "required": true,
            "schema": {
              "maximum": 365,
              "minimum": 0,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": [
                "integer",
                "string"
              ],
              "format": "int32"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/UpcomingBirthdaysResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/contact/{externalIdentifier}": {
      "get": {
        "tags": [
          "Contact"
        ],
        "parameters": [
          {
            "name": "externalIdentifier",
            "in": "path",
            "required": true,
            "schema": {
              "maxLength": 256,
              "minLength": 1,
              "type": "string"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/ContactResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/acccountings": {
      "get": {
        "tags": [
          "Accounting"
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/AccountingsResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting": {
      "get": {
        "tags": [
          "Accounting"
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/AccountingsResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/create": {
      "get": {
        "tags": [
          "Accounting"
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/AccountingPreCreationResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/{accountingNumber}": {
      "get": {
        "tags": [
          "Accounting"
        ],
        "parameters": [
          {
            "name": "accountingNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maximum": 99,
              "minimum": 1,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": "integer",
              "format": "int32"
            }
          },
          {
            "name": "statusDate",
            "in": "query",
            "schema": {
              "type": "string",
              "format": "date-time"
            }
          },
          {
            "name": "numberOfPostingLines",
            "in": "query",
            "schema": {
              "maximum": 512,
              "minimum": 0,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": [
                "integer",
                "string"
              ],
              "format": "int32",
              "default": 25
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/AccountingResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/{accountingNumber}/summary": {
      "get": {
        "tags": [
          "Accounting"
        ],
        "parameters": [
          {
            "name": "accountingNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maximum": 99,
              "minimum": 1,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": "integer",
              "format": "int32"
            }
          },
          {
            "name": "statusDate",
            "in": "query",
            "schema": {
              "type": "string",
              "format": "date-time"
            }
          },
          {
            "name": "numberOfPostingLines",
            "in": "query",
            "schema": {
              "maximum": 512,
              "minimum": 0,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": [
                "integer",
                "string"
              ],
              "format": "int32",
              "default": 5
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/AccountingSummaryResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/{accountingNumber}/accounts/{accountNumber}/summary": {
      "get": {
        "tags": [
          "Accounting"
        ],
        "parameters": [
          {
            "name": "accountingNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maximum": 99,
              "minimum": 1,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": "integer",
              "format": "int32"
            }
          },
          {
            "name": "accountNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maxLength": 16,
              "minLength": 1,
              "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
              "type": "string"
            }
          },
          {
            "name": "statusDate",
            "in": "query",
            "schema": {
              "type": "string",
              "format": "date-time"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/AccountSummaryResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/{accountingNumber}/budgetaccounts/{accountNumber}/summary": {
      "get": {
        "tags": [
          "Accounting"
        ],
        "parameters": [
          {
            "name": "accountingNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maximum": 99,
              "minimum": 1,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": "integer",
              "format": "int32"
            }
          },
          {
            "name": "accountNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maxLength": 16,
              "minLength": 1,
              "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
              "type": "string"
            }
          },
          {
            "name": "statusDate",
            "in": "query",
            "schema": {
              "type": "string",
              "format": "date-time"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/BudgetAccountSummaryResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/{accountingNumber}/contactaccounts/{accountNumber}/summary": {
      "get": {
        "tags": [
          "Accounting"
        ],
        "parameters": [
          {
            "name": "accountingNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maximum": 99,
              "minimum": 1,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": "integer",
              "format": "int32"
            }
          },
          {
            "name": "accountNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maxLength": 16,
              "minLength": 1,
              "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
              "type": "string"
            }
          },
          {
            "name": "statusDate",
            "in": "query",
            "schema": {
              "type": "string",
              "format": "date-time"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/ContactAccountSummaryResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/{accountingNumber}/postingjournal": {
      "get": {
        "tags": [
          "Accounting"
        ],
        "parameters": [
          {
            "name": "accountingNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maximum": 99,
              "minimum": 1,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": "integer",
              "format": "int32"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/PostingJournalResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/{accountingNumber}/postingjournal/postinglines": {
      "post": {
        "tags": [
          "Accounting"
        ],
        "parameters": [
          {
            "name": "accountingNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maximum": 99,
              "minimum": 1,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": "integer",
              "format": "int32"
            }
          }
        ],
        "requestBody": {
          "content": {
            "application/json": {
              "schema": {
                "$ref": "#/components/schemas/AppendPostingLineToPostingJournalDto"
              }
            },
            "text/json": {
              "schema": {
                "$ref": "#/components/schemas/AppendPostingLineToPostingJournalDto"
              }
            },
            "application/*+json": {
              "schema": {
                "$ref": "#/components/schemas/AppendPostingLineToPostingJournalDto"
              }
            }
          },
          "required": true
        },
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/PostingJournalResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/{accountingNumber}/postingjournal/apply": {
      "post": {
        "tags": [
          "Accounting"
        ],
        "parameters": [
          {
            "name": "accountingNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maximum": 99,
              "minimum": 1,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": "integer",
              "format": "int32"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/ApplyPostingJournalResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    },
    "/api/accounting/{accountingNumber}/postingjournal/postinglines/{identifier}": {
      "put": {
        "tags": [
          "Accounting"
        ],
        "parameters": [
          {
            "name": "accountingNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maximum": 99,
              "minimum": 1,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": "integer",
              "format": "int32"
            }
          },
          {
            "name": "identifier",
            "in": "path",
            "required": true,
            "schema": {
              "type": "string",
              "format": "uuid"
            }
          }
        ],
        "requestBody": {
          "content": {
            "application/json": {
              "schema": {
                "$ref": "#/components/schemas/ModifyPostingLineInPostingJournalDto"
              }
            },
            "text/json": {
              "schema": {
                "$ref": "#/components/schemas/ModifyPostingLineInPostingJournalDto"
              }
            },
            "application/*+json": {
              "schema": {
                "$ref": "#/components/schemas/ModifyPostingLineInPostingJournalDto"
              }
            }
          },
          "required": true
        },
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/PostingJournalResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      },
      "delete": {
        "tags": [
          "Accounting"
        ],
        "parameters": [
          {
            "name": "accountingNumber",
            "in": "path",
            "required": true,
            "schema": {
              "maximum": 99,
              "minimum": 1,
              "pattern": "^-?(?:0|[1-9]\\d*)$",
              "type": "integer",
              "format": "int32"
            }
          },
          {
            "name": "identifier",
            "in": "path",
            "required": true,
            "schema": {
              "type": "string",
              "format": "uuid"
            }
          },
          {
            "name": "X-Verification-Key",
            "in": "header",
            "required": true,
            "schema": {
              "type": "string"
            }
          },
          {
            "name": "X-Verification-Code",
            "in": "header",
            "required": true,
            "schema": {
              "type": "string"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/PostingJournalResponseDto"
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Unauthorized",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "403": {
            "description": "Forbidden",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "500": {
            "description": "Internal Server Error",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          }
        }
      }
    }
  },
  "components": {
    "schemas": {
      "AccessDeniedContentResponseDto": {
        "required": [
          "staticTexts"
        ],
        "type": "object",
        "properties": {
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          }
        }
      },
      "AccountingDto": {
        "required": [
          "letterHead",
          "balanceBelowZero",
          "backDating",
          "statusDate",
          "modifiable",
          "deletable",
          "name",
          "number"
        ],
        "type": "object",
        "properties": {
          "letterHead": {
            "$ref": "#/components/schemas/LetterHeadInfoDto"
          },
          "balanceBelowZero": {
            "$ref": "#/components/schemas/BalanceBelowZeroType"
          },
          "backDating": {
            "maximum": 365,
            "minimum": 0,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          },
          "statusDate": {
            "type": "string",
            "format": "date-time"
          },
          "modifiable": {
            "type": "boolean"
          },
          "deletable": {
            "type": "boolean"
          },
          "name": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "number": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          }
        }
      },
      "AccountingIdentificationDto": {
        "required": [
          "number"
        ],
        "type": "object",
        "properties": {
          "number": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          }
        }
      },
      "AccountingInfoDto": {
        "required": [
          "name",
          "number"
        ],
        "type": "object",
        "properties": {
          "name": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "number": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          }
        }
      },
      "AccountingPreCreationResponseDto": {
        "required": [
          "letterHeads",
          "staticTexts",
          "validationRuleSet"
        ],
        "type": "object",
        "properties": {
          "letterHeads": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/LetterHeadInfoDto"
            }
          },
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          },
          "validationRuleSet": {
            "$ref": "#/components/schemas/ValidationRuleSetDto"
          }
        }
      },
      "AccountingResponseDto": {
        "required": [
          "letterHeads",
          "dynamicTexts",
          "staticTexts",
          "validationRuleSet",
          "letterHead",
          "balanceBelowZero",
          "backDating",
          "statusDate",
          "modifiable",
          "deletable",
          "name",
          "number"
        ],
        "type": "object",
        "properties": {
          "letterHeads": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/LetterHeadInfoDto"
            }
          },
          "dynamicTexts": {
            "$ref": "#/components/schemas/AccountingTextsDto"
          },
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          },
          "validationRuleSet": {
            "$ref": "#/components/schemas/ValidationRuleSetDto"
          },
          "letterHead": {
            "$ref": "#/components/schemas/LetterHeadInfoDto"
          },
          "balanceBelowZero": {
            "$ref": "#/components/schemas/BalanceBelowZeroType"
          },
          "backDating": {
            "maximum": 365,
            "minimum": 0,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          },
          "statusDate": {
            "type": "string",
            "format": "date-time"
          },
          "modifiable": {
            "type": "boolean"
          },
          "deletable": {
            "type": "boolean"
          },
          "name": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "number": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          }
        }
      },
      "AccountingsResponseDto": {
        "required": [
          "creationAllowed",
          "accountings",
          "staticTexts"
        ],
        "type": "object",
        "properties": {
          "creationAllowed": {
            "type": "boolean"
          },
          "accountings": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/AccountingDto"
            }
          },
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          }
        }
      },
      "AccountingSummaryResponseDto": {
        "required": [
          "statusDate",
          "balanceSheetAtStatusDate",
          "budgetStatementForMonthOfStatusDate",
          "obligeePartiesAtStatusDate",
          "postingLineSummaryCollection",
          "name",
          "number"
        ],
        "type": "object",
        "properties": {
          "statusDate": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "balanceSheetAtStatusDate": {
            "$ref": "#/components/schemas/BalanceSheetDisplayerDto"
          },
          "budgetStatementForMonthOfStatusDate": {
            "$ref": "#/components/schemas/BudgetStatementDisplayerDto"
          },
          "obligeePartiesAtStatusDate": {
            "$ref": "#/components/schemas/ObligeePartiesDisplayerDto"
          },
          "postingLineSummaryCollection": {
            "$ref": "#/components/schemas/PostingLineSummaryCollectionDto"
          },
          "name": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "number": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          }
        }
      },
      "AccountingTextsDto": {
        "required": [
          "statusDate",
          "balanceBelowZero",
          "backDating",
          "balanceSheetAtStatusDate",
          "balanceSheetAtEndOfLastMonthFromStatusDate",
          "balanceSheetAtEndOfLastYearFromStatusDate",
          "budgetStatementForMonthOfStatusDate",
          "budgetStatementForLastMonthOfStatusDate",
          "budgetStatementForYearToDateOfStatusDate",
          "budgetStatementForLastYearOfStatusDate",
          "obligeePartiesAtStatusDate",
          "obligeePartiesAtEndOfLastMonthFromStatusDate",
          "obligeePartiesAtEndOfLastYearFromStatusDate",
          "incomeStatement",
          "balanceSheet",
          "chartOfAccounts",
          "chartOfBudgetAccounts",
          "chartOfContactAccounts",
          "postingLineCollection",
          "postingJournal"
        ],
        "type": "object",
        "properties": {
          "statusDate": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "balanceBelowZero": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "backDating": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "balanceSheetAtStatusDate": {
            "$ref": "#/components/schemas/BalanceSheetDisplayerDto"
          },
          "balanceSheetAtEndOfLastMonthFromStatusDate": {
            "$ref": "#/components/schemas/BalanceSheetDisplayerDto"
          },
          "balanceSheetAtEndOfLastYearFromStatusDate": {
            "$ref": "#/components/schemas/BalanceSheetDisplayerDto"
          },
          "budgetStatementForMonthOfStatusDate": {
            "$ref": "#/components/schemas/BudgetStatementDisplayerDto"
          },
          "budgetStatementForLastMonthOfStatusDate": {
            "$ref": "#/components/schemas/BudgetStatementDisplayerDto"
          },
          "budgetStatementForYearToDateOfStatusDate": {
            "$ref": "#/components/schemas/BudgetStatementDisplayerDto"
          },
          "budgetStatementForLastYearOfStatusDate": {
            "$ref": "#/components/schemas/BudgetStatementDisplayerDto"
          },
          "obligeePartiesAtStatusDate": {
            "$ref": "#/components/schemas/ObligeePartiesDisplayerDto"
          },
          "obligeePartiesAtEndOfLastMonthFromStatusDate": {
            "$ref": "#/components/schemas/ObligeePartiesDisplayerDto"
          },
          "obligeePartiesAtEndOfLastYearFromStatusDate": {
            "$ref": "#/components/schemas/ObligeePartiesDisplayerDto"
          },
          "incomeStatement": {
            "$ref": "#/components/schemas/IncomeStatementDisplayerDto"
          },
          "balanceSheet": {
            "$ref": "#/components/schemas/FullBalanceSheetDisplayerDto"
          },
          "chartOfAccounts": {
            "$ref": "#/components/schemas/ChartOfAccountsDisplayerDto"
          },
          "chartOfBudgetAccounts": {
            "$ref": "#/components/schemas/ChartOfBudgetAccountsDisplayerDto"
          },
          "chartOfContactAccounts": {
            "$ref": "#/components/schemas/ChartOfContactAccountsDisplayerDto"
          },
          "postingLineCollection": {
            "$ref": "#/components/schemas/PostingLineCollectionDto"
          },
          "postingJournal": {
            "$ref": "#/components/schemas/PostingJournalTextsDto"
          }
        }
      },
      "AccountSummaryResponseDto": {
        "required": [
          "statusDate",
          "valuesAtStatusDate",
          "valuesAtEndOfLastMonthFromStatusDate",
          "valuesAtEndOfLastYearFromStatusDate",
          "accountName",
          "accounting",
          "accountNumber"
        ],
        "type": "object",
        "properties": {
          "statusDate": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "valuesAtStatusDate": {
            "$ref": "#/components/schemas/AccountValuesDisplayerDto"
          },
          "valuesAtEndOfLastMonthFromStatusDate": {
            "$ref": "#/components/schemas/AccountValuesDisplayerDto"
          },
          "valuesAtEndOfLastYearFromStatusDate": {
            "$ref": "#/components/schemas/AccountValuesDisplayerDto"
          },
          "accountName": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "accounting": {
            "$ref": "#/components/schemas/AccountingIdentificationDto"
          },
          "accountNumber": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": "string"
          }
        }
      },
      "AccountValuesDisplayerDto": {
        "required": [
          "header",
          "credit",
          "balance",
          "available"
        ],
        "type": "object",
        "properties": {
          "header": {
            "minLength": 1,
            "type": "string"
          },
          "credit": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "balance": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "available": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          }
        }
      },
      "AntiforgeryTokenResponseDto": {
        "required": [
          "formFieldName",
          "headerName",
          "requestToken"
        ],
        "type": "object",
        "properties": {
          "formFieldName": {
            "minLength": 1,
            "type": "string"
          },
          "headerName": {
            "minLength": 1,
            "type": "string"
          },
          "requestToken": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "AppendPostingLineToPostingJournalDto": {
        "required": [
          "identifier",
          "postingDate",
          "account",
          "postingText"
        ],
        "type": "object",
        "properties": {
          "identifier": {
            "type": "string",
            "format": "uuid"
          },
          "postingDate": {
            "type": "string",
            "format": "date-time"
          },
          "postingReference": {
            "maxLength": 16,
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "account": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": "string"
          },
          "postingText": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "budgetAccount": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": [
              "null",
              "string"
            ]
          },
          "debit": {
            "maximum": 99999999,
            "minimum": 0,
            "pattern": "^-?(?:0|[1-9]\\d*)(?:\\.\\d+)?$",
            "type": [
              "null",
              "number",
              "string"
            ],
            "format": "double"
          },
          "credit": {
            "maximum": 99999999,
            "minimum": 0,
            "pattern": "^-?(?:0|[1-9]\\d*)(?:\\.\\d+)?$",
            "type": [
              "null",
              "number",
              "string"
            ],
            "format": "double"
          },
          "contactAccount": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "ApplyPostingJournalResponseDto": {
        "required": [
          "notifications",
          "number"
        ],
        "type": "object",
        "properties": {
          "notifications": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/NotificationDto"
            }
          },
          "number": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          }
        }
      },
      "BalanceBelowZeroType": {
        "type": "integer"
      },
      "BalanceSheetDisplayerDto": {
        "required": [
          "header",
          "assets",
          "liabilities"
        ],
        "type": "object",
        "properties": {
          "header": {
            "minLength": 1,
            "type": "string"
          },
          "assets": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "liabilities": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          }
        }
      },
      "BirthdayDto": {
        "required": [
          "birthday",
          "age"
        ],
        "type": "object",
        "properties": {
          "birthday": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "age": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          }
        }
      },
      "BudgetAccountSummaryResponseDto": {
        "required": [
          "statusDate",
          "valuesForMonthOfStatusDate",
          "valuesForLastMonthOfStatusDate",
          "valuesForYearToDateOfStatusDate",
          "valuesForLastYearOfStatusDate",
          "accountName",
          "accounting",
          "accountNumber"
        ],
        "type": "object",
        "properties": {
          "statusDate": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "valuesForMonthOfStatusDate": {
            "$ref": "#/components/schemas/BudgetAccountValuesDisplayerDto"
          },
          "valuesForLastMonthOfStatusDate": {
            "$ref": "#/components/schemas/BudgetAccountValuesDisplayerDto"
          },
          "valuesForYearToDateOfStatusDate": {
            "$ref": "#/components/schemas/BudgetAccountValuesDisplayerDto"
          },
          "valuesForLastYearOfStatusDate": {
            "$ref": "#/components/schemas/BudgetAccountValuesDisplayerDto"
          },
          "accountName": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "accounting": {
            "$ref": "#/components/schemas/AccountingIdentificationDto"
          },
          "accountNumber": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": "string"
          }
        }
      },
      "BudgetAccountValuesDisplayerDto": {
        "required": [
          "header",
          "budget",
          "posted",
          "available"
        ],
        "type": "object",
        "properties": {
          "header": {
            "minLength": 1,
            "type": "string"
          },
          "budget": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "posted": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "available": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          }
        }
      },
      "BudgetStatementDisplayerDto": {
        "required": [
          "header",
          "budget",
          "posted",
          "available"
        ],
        "type": "object",
        "properties": {
          "header": {
            "minLength": 1,
            "type": "string"
          },
          "budget": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "posted": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "available": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          }
        }
      },
      "ChartOfAccountsDisplayerDto": {
        "required": [
          "chartOfAccountsLabel",
          "accountNumberLabel",
          "accountNameLabel",
          "creditLabel",
          "balanceLabel",
          "availableLabel",
          "statusDate",
          "accountCreationPossible",
          "sections"
        ],
        "type": "object",
        "properties": {
          "chartOfAccountsLabel": {
            "minLength": 1,
            "type": "string"
          },
          "accountNumberLabel": {
            "minLength": 1,
            "type": "string"
          },
          "accountNameLabel": {
            "minLength": 1,
            "type": "string"
          },
          "creditLabel": {
            "minLength": 1,
            "type": "string"
          },
          "balanceLabel": {
            "minLength": 1,
            "type": "string"
          },
          "availableLabel": {
            "minLength": 1,
            "type": "string"
          },
          "statusDate": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "accountCreationPossible": {
            "type": "boolean"
          },
          "sections": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/ChartOfAccountsSectionDisplayerDto"
            }
          }
        }
      },
      "ChartOfAccountsLineDisplayerDto": {
        "required": [
          "accountNumber",
          "accountName",
          "modifiable",
          "deletable"
        ],
        "type": "object",
        "properties": {
          "accountNumber": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": "string"
          },
          "accountName": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "credit": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "balance": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "available": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "modifiable": {
            "type": "boolean"
          },
          "deletable": {
            "type": "boolean"
          }
        }
      },
      "ChartOfAccountsSectionDisplayerDto": {
        "required": [
          "identification",
          "description",
          "lines"
        ],
        "type": "object",
        "properties": {
          "identification": {
            "minLength": 1,
            "type": "string"
          },
          "description": {
            "minLength": 1,
            "type": "string"
          },
          "lines": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/ChartOfAccountsLineDisplayerDto"
            }
          }
        }
      },
      "ChartOfBudgetAccountsDisplayerDto": {
        "required": [
          "chartOfBudgetAccountsLabel",
          "accountNumberLabel",
          "accountNameLabel",
          "budgetLabel",
          "postedLabel",
          "availableLabel",
          "statusDate",
          "budgetAccountCreationPossible",
          "sections"
        ],
        "type": "object",
        "properties": {
          "chartOfBudgetAccountsLabel": {
            "minLength": 1,
            "type": "string"
          },
          "accountNumberLabel": {
            "minLength": 1,
            "type": "string"
          },
          "accountNameLabel": {
            "minLength": 1,
            "type": "string"
          },
          "budgetLabel": {
            "minLength": 1,
            "type": "string"
          },
          "postedLabel": {
            "minLength": 1,
            "type": "string"
          },
          "availableLabel": {
            "minLength": 1,
            "type": "string"
          },
          "statusDate": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "budgetAccountCreationPossible": {
            "type": "boolean"
          },
          "sections": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/ChartOfBudgetAccountsSectionDisplayerDto"
            }
          }
        }
      },
      "ChartOfBudgetAccountsLineDisplayerDto": {
        "required": [
          "accountNumber",
          "accountName",
          "modifiable",
          "deletable"
        ],
        "type": "object",
        "properties": {
          "accountNumber": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": "string"
          },
          "accountName": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "budget": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "posted": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "available": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "modifiable": {
            "type": "boolean"
          },
          "deletable": {
            "type": "boolean"
          }
        }
      },
      "ChartOfBudgetAccountsSectionDisplayerDto": {
        "required": [
          "identification",
          "description",
          "lines"
        ],
        "type": "object",
        "properties": {
          "identification": {
            "minLength": 1,
            "type": "string"
          },
          "description": {
            "minLength": 1,
            "type": "string"
          },
          "lines": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/ChartOfBudgetAccountsLineDisplayerDto"
            }
          }
        }
      },
      "ChartOfContactAccountsDisplayerDto": {
        "required": [
          "chartOfContactAccountsLabel",
          "accountNumberLabel",
          "accountNameLabel",
          "balanceLabel",
          "statusDate",
          "contactAccountCreationPossible",
          "lines"
        ],
        "type": "object",
        "properties": {
          "chartOfContactAccountsLabel": {
            "minLength": 1,
            "type": "string"
          },
          "accountNumberLabel": {
            "minLength": 1,
            "type": "string"
          },
          "accountNameLabel": {
            "minLength": 1,
            "type": "string"
          },
          "balanceLabel": {
            "minLength": 1,
            "type": "string"
          },
          "statusDate": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "contactAccountCreationPossible": {
            "type": "boolean"
          },
          "lines": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/ChartOfContactAccountsLineDisplayerDto"
            }
          }
        }
      },
      "ChartOfContactAccountsLineDisplayerDto": {
        "required": [
          "accountNumber",
          "accountName",
          "modifiable",
          "deletable"
        ],
        "type": "object",
        "properties": {
          "accountNumber": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": "string"
          },
          "accountName": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "balance": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "modifiable": {
            "type": "boolean"
          },
          "deletable": {
            "type": "boolean"
          }
        }
      },
      "ContactAccountSummaryResponseDto": {
        "required": [
          "statusDate",
          "valuesAtStatusDate",
          "valuesAtEndOfLastMonthFromStatusDate",
          "valuesAtEndOfLastYearFromStatusDate",
          "accountName",
          "accounting",
          "accountNumber"
        ],
        "type": "object",
        "properties": {
          "statusDate": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "valuesAtStatusDate": {
            "$ref": "#/components/schemas/ContactAccountValuesDisplayerDto"
          },
          "valuesAtEndOfLastMonthFromStatusDate": {
            "$ref": "#/components/schemas/ContactAccountValuesDisplayerDto"
          },
          "valuesAtEndOfLastYearFromStatusDate": {
            "$ref": "#/components/schemas/ContactAccountValuesDisplayerDto"
          },
          "accountName": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "accounting": {
            "$ref": "#/components/schemas/AccountingIdentificationDto"
          },
          "accountNumber": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": "string"
          }
        }
      },
      "ContactAccountValuesDisplayerDto": {
        "required": [
          "header",
          "balance"
        ],
        "type": "object",
        "properties": {
          "header": {
            "minLength": 1,
            "type": "string"
          },
          "balance": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          }
        }
      },
      "ContactInfoDto": {
        "required": [
          "displayName",
          "externalIdentifier"
        ],
        "type": "object",
        "properties": {
          "primaryPhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "secondaryPhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "homePhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "mobilePhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "mailAddress": {
            "maxLength": 256,
            "minLength": 0,
            "pattern": "^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
            "type": [
              "null",
              "string"
            ]
          },
          "displayName": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "givenName": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "middleName": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "surname": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "fullName": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "externalIdentifier": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "ContactResponseDto": {
        "required": [
          "staticTexts",
          "displayName",
          "externalIdentifier"
        ],
        "type": "object",
        "properties": {
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          },
          "birthday": {
            "oneOf": [
              {
                "type": "null"
              },
              {
                "$ref": "#/components/schemas/BirthdayDto"
              }
            ]
          },
          "upcomingBirthday": {
            "oneOf": [
              {
                "type": "null"
              },
              {
                "$ref": "#/components/schemas/BirthdayDto"
              }
            ]
          },
          "primaryPhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "secondaryPhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "homePhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "mobilePhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "mailAddress": {
            "maxLength": 256,
            "minLength": 0,
            "pattern": "^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
            "type": [
              "null",
              "string"
            ]
          },
          "displayName": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "givenName": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "middleName": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "surname": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "fullName": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "externalIdentifier": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "ContactsResponseDto": {
        "required": [
          "contacts",
          "staticTexts"
        ],
        "type": "object",
        "properties": {
          "contacts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/ContactInfoDto"
            }
          },
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          }
        }
      },
      "CookieConsentResponseDto": {
        "required": [
          "cookieName",
          "cookieValue",
          "daysUntilExpiry",
          "staticTexts"
        ],
        "type": "object",
        "properties": {
          "cookieName": {
            "minLength": 1,
            "type": "string"
          },
          "cookieValue": {
            "minLength": 1,
            "type": "string"
          },
          "daysUntilExpiry": {
            "maximum": 365,
            "minimum": 0,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          },
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          }
        }
      },
      "ErrorResponseDto": {
        "required": [
          "errorMessage",
          "staticTexts"
        ],
        "type": "object",
        "properties": {
          "errorMessage": {
            "minLength": 1,
            "type": "string"
          },
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          }
        }
      },
      "FullBalanceSheetDisplayerDto": {
        "required": [
          "balanceSheetLabel",
          "balanceSheetAtStatusDateLabel",
          "balanceSheetAtEndOfLastMonthFromStatusDateLabel",
          "balanceSheetAtEndOfLastYearFromStatusDateLabel",
          "assetsLabel",
          "liabilitiesLabel",
          "statusDate",
          "assetsLines",
          "liabilitiesLines"
        ],
        "type": "object",
        "properties": {
          "balanceSheetLabel": {
            "minLength": 1,
            "type": "string"
          },
          "balanceSheetAtStatusDateLabel": {
            "minLength": 1,
            "type": "string"
          },
          "balanceSheetAtEndOfLastMonthFromStatusDateLabel": {
            "minLength": 1,
            "type": "string"
          },
          "balanceSheetAtEndOfLastYearFromStatusDateLabel": {
            "minLength": 1,
            "type": "string"
          },
          "assetsLabel": {
            "minLength": 1,
            "type": "string"
          },
          "liabilitiesLabel": {
            "minLength": 1,
            "type": "string"
          },
          "statusDate": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "assetsLines": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/FullBalanceSheetLineDisplayerDto"
            }
          },
          "liabilitiesLines": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/FullBalanceSheetLineDisplayerDto"
            }
          }
        }
      },
      "FullBalanceSheetLineDisplayerDto": {
        "required": [
          "description"
        ],
        "type": "object",
        "properties": {
          "identification": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "description": {
            "minLength": 1,
            "type": "string"
          },
          "creditAtStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "balanceAtStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "availableAtStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "creditAtEndOfLastMonthFromStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "balanceAtEndOfLastMonthFromStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "availableAtEndOfLastMonthFromStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "creditAtEndOfLastYearFromStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "balanceAtEndOfLastYearFromStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "availableAtEndOfLastYearFromStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "GenerateVerificationResponseDto": {
        "required": [
          "verificationKey",
          "verificationImage",
          "expires"
        ],
        "type": "object",
        "properties": {
          "verificationKey": {
            "pattern": "^[a-z0-9]{128}$",
            "type": "string"
          },
          "verificationImage": {
            "minLength": 1,
            "pattern": "^([A-Za-z0-9+\\/]{4})*([A-Za-z0-9+\\/]{3}=|[A-Za-z0-9+\\/]{2}==)?$",
            "type": "string"
          },
          "expires": {
            "type": "string",
            "format": "date-time"
          }
        }
      },
      "IncomeStatementDisplayerDto": {
        "required": [
          "incomeStatementLabel",
          "monthOfStatusDateLabel",
          "lastMonthOfStatusDateLabel",
          "yearToDateOfStatusDateLabel",
          "lastYearOfStatusDateLabel",
          "budgetLabel",
          "postedLabel",
          "availableLabel",
          "statusDate",
          "lines"
        ],
        "type": "object",
        "properties": {
          "incomeStatementLabel": {
            "minLength": 1,
            "type": "string"
          },
          "monthOfStatusDateLabel": {
            "minLength": 1,
            "type": "string"
          },
          "lastMonthOfStatusDateLabel": {
            "minLength": 1,
            "type": "string"
          },
          "yearToDateOfStatusDateLabel": {
            "minLength": 1,
            "type": "string"
          },
          "lastYearOfStatusDateLabel": {
            "minLength": 1,
            "type": "string"
          },
          "budgetLabel": {
            "minLength": 1,
            "type": "string"
          },
          "postedLabel": {
            "minLength": 1,
            "type": "string"
          },
          "availableLabel": {
            "minLength": 1,
            "type": "string"
          },
          "statusDate": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "lines": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/IncomeStatementLineDisplayerDto"
            }
          }
        }
      },
      "IncomeStatementLineDisplayerDto": {
        "required": [
          "description"
        ],
        "type": "object",
        "properties": {
          "identification": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "description": {
            "minLength": 1,
            "type": "string"
          },
          "budgetAtMonthOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "postedAtMonthOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "availableAtMonthOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "budgetAtLastMonthOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "postedAtLastMonthOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "availableAtLastMonthOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "budgetAtYearToDateOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "postedAtYearToDateOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "availableAtYearToDateOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "budgetAtLastYearOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "postedAtLastYearOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "availableAtLastYearOfStatusDate": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "IndexResponseDto": {
        "required": [
          "title",
          "staticTexts"
        ],
        "type": "object",
        "properties": {
          "title": {
            "minLength": 1,
            "type": "string"
          },
          "userInfo": {
            "oneOf": [
              {
                "type": "null"
              },
              {
                "$ref": "#/components/schemas/UserInfoDto"
              }
            ]
          },
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          }
        }
      },
      "LetterHeadInfoDto": {
        "required": [
          "name",
          "number"
        ],
        "type": "object",
        "properties": {
          "name": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "number": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          }
        }
      },
      "MaxLengthRuleDto": {
        "required": [
          "value",
          "name",
          "validationError"
        ],
        "type": "object",
        "properties": {
          "value": {
            "minLength": 1,
            "type": "string"
          },
          "name": {
            "minLength": 1,
            "type": "string"
          },
          "validationError": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "MaxValueRuleDto": {
        "required": [
          "value",
          "name",
          "validationError"
        ],
        "type": "object",
        "properties": {
          "value": {
            "minLength": 1,
            "type": "string"
          },
          "name": {
            "minLength": 1,
            "type": "string"
          },
          "validationError": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "MinLengthRuleDto": {
        "required": [
          "value",
          "name",
          "validationError"
        ],
        "type": "object",
        "properties": {
          "value": {
            "minLength": 1,
            "type": "string"
          },
          "name": {
            "minLength": 1,
            "type": "string"
          },
          "validationError": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "MinValueRuleDto": {
        "required": [
          "value",
          "name",
          "validationError"
        ],
        "type": "object",
        "properties": {
          "value": {
            "minLength": 1,
            "type": "string"
          },
          "name": {
            "minLength": 1,
            "type": "string"
          },
          "validationError": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "ModifyPostingLineInPostingJournalDto": {
        "required": [
          "postingDate",
          "account",
          "postingText"
        ],
        "type": "object",
        "properties": {
          "postingDate": {
            "type": "string",
            "format": "date-time"
          },
          "postingReference": {
            "maxLength": 16,
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "account": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": "string"
          },
          "postingText": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "budgetAccount": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": [
              "null",
              "string"
            ]
          },
          "debit": {
            "maximum": 99999999,
            "minimum": 0,
            "pattern": "^-?(?:0|[1-9]\\d*)(?:\\.\\d+)?$",
            "type": [
              "null",
              "number",
              "string"
            ],
            "format": "double"
          },
          "credit": {
            "maximum": 99999999,
            "minimum": 0,
            "pattern": "^-?(?:0|[1-9]\\d*)(?:\\.\\d+)?$",
            "type": [
              "null",
              "number",
              "string"
            ],
            "format": "double"
          },
          "contactAccount": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "NotificationDto": {
        "required": [
          "identifier",
          "format",
          "type",
          "header",
          "content"
        ],
        "type": "object",
        "properties": {
          "identifier": {
            "type": "string",
            "format": "uuid"
          },
          "format": {
            "minLength": 1,
            "pattern": "^Markdown$",
            "type": "string"
          },
          "type": {
            "minLength": 1,
            "pattern": "^(Information|Warning|Error)$",
            "type": "string"
          },
          "header": {
            "minLength": 1,
            "type": "string"
          },
          "content": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "NotImplementedResponseDto": {
        "required": [
          "staticTexts"
        ],
        "type": "object",
        "properties": {
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          }
        }
      },
      "ObligeePartiesDisplayerDto": {
        "required": [
          "header",
          "debtors",
          "creditors"
        ],
        "type": "object",
        "properties": {
          "header": {
            "minLength": 1,
            "type": "string"
          },
          "debtors": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          },
          "creditors": {
            "$ref": "#/components/schemas/ValueDisplayerDto"
          }
        }
      },
      "OneOfRuleDto": {
        "required": [
          "values",
          "name",
          "validationError"
        ],
        "type": "object",
        "properties": {
          "values": {
            "type": "array",
            "items": {
              "type": "string"
            }
          },
          "name": {
            "minLength": 1,
            "type": "string"
          },
          "validationError": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "PatternRuleDto": {
        "required": [
          "value",
          "name",
          "validationError"
        ],
        "type": "object",
        "properties": {
          "value": {
            "minLength": 1,
            "type": "string"
          },
          "name": {
            "minLength": 1,
            "type": "string"
          },
          "validationError": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "PostingJournalLineDisplayerDto": {
        "required": [
          "identifier",
          "identifierAsText",
          "postingDate",
          "postingDateAsText",
          "account",
          "postingText"
        ],
        "type": "object",
        "properties": {
          "identifier": {
            "type": "string",
            "format": "uuid"
          },
          "identifierAsText": {
            "maxLength": 36,
            "minLength": 1,
            "pattern": "^([0-9A-Fa-f]{8}[-]?[0-9A-Fa-f]{4}[-]?[0-9A-Fa-f]{4}[-]?[0-9A-Fa-f]{4}[-]?[0-9A-Fa-f]{12})$",
            "type": "string"
          },
          "postingDate": {
            "type": "string",
            "format": "date-time"
          },
          "postingDateAsText": {
            "minLength": 1,
            "type": "string"
          },
          "postingReference": {
            "maxLength": 16,
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "account": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": "string"
          },
          "postingText": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "budgetAccount": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": [
              "null",
              "string"
            ]
          },
          "debit": {
            "maximum": 99999999,
            "minimum": 0,
            "pattern": "^-?(?:0|[1-9]\\d*)(?:\\.\\d+)?$",
            "type": [
              "null",
              "number",
              "string"
            ],
            "format": "double"
          },
          "debitAsText": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "credit": {
            "maximum": 99999999,
            "minimum": 0,
            "pattern": "^-?(?:0|[1-9]\\d*)(?:\\.\\d+)?$",
            "type": [
              "null",
              "number",
              "string"
            ],
            "format": "double"
          },
          "creditAsText": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "postingValueAsText": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "contactAccount": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "PostingJournalResponseDto": {
        "required": [
          "dynamicTexts",
          "staticTexts",
          "validationRuleSet",
          "number"
        ],
        "type": "object",
        "properties": {
          "dynamicTexts": {
            "$ref": "#/components/schemas/PostingJournalTextsDto"
          },
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          },
          "validationRuleSet": {
            "$ref": "#/components/schemas/ValidationRuleSetDto"
          },
          "number": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          }
        }
      },
      "PostingJournalTextsDto": {
        "required": [
          "postingJournalHeader",
          "postingDateHeader",
          "postingReferenceHeader",
          "accountHeader",
          "accountNameLabel",
          "accountCreditLabel",
          "accountBalanceLabel",
          "accountAvailableLabel",
          "postingTextHeader",
          "budgetAccountHeader",
          "budgetAccountNameLabel",
          "budgetAccountBudgetLabel",
          "budgetAccountPostedLabel",
          "budgetAccountAvailableLabel",
          "debitHeader",
          "creditHeader",
          "postingValueHeader",
          "contactAccountHeader",
          "contactAccountNameLabel",
          "contactAccountBalanceLabel",
          "accountingNumber",
          "postingJournalLines",
          "modifiable"
        ],
        "type": "object",
        "properties": {
          "postingJournalHeader": {
            "minLength": 1,
            "type": "string"
          },
          "postingDateHeader": {
            "minLength": 1,
            "type": "string"
          },
          "postingReferenceHeader": {
            "minLength": 1,
            "type": "string"
          },
          "accountHeader": {
            "minLength": 1,
            "type": "string"
          },
          "accountNameLabel": {
            "minLength": 1,
            "type": "string"
          },
          "accountCreditLabel": {
            "minLength": 1,
            "type": "string"
          },
          "accountBalanceLabel": {
            "minLength": 1,
            "type": "string"
          },
          "accountAvailableLabel": {
            "minLength": 1,
            "type": "string"
          },
          "postingTextHeader": {
            "minLength": 1,
            "type": "string"
          },
          "budgetAccountHeader": {
            "minLength": 1,
            "type": "string"
          },
          "budgetAccountNameLabel": {
            "minLength": 1,
            "type": "string"
          },
          "budgetAccountBudgetLabel": {
            "minLength": 1,
            "type": "string"
          },
          "budgetAccountPostedLabel": {
            "minLength": 1,
            "type": "string"
          },
          "budgetAccountAvailableLabel": {
            "minLength": 1,
            "type": "string"
          },
          "debitHeader": {
            "minLength": 1,
            "type": "string"
          },
          "creditHeader": {
            "minLength": 1,
            "type": "string"
          },
          "postingValueHeader": {
            "minLength": 1,
            "type": "string"
          },
          "contactAccountHeader": {
            "minLength": 1,
            "type": "string"
          },
          "contactAccountNameLabel": {
            "minLength": 1,
            "type": "string"
          },
          "contactAccountBalanceLabel": {
            "minLength": 1,
            "type": "string"
          },
          "accountingNumber": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "integer",
              "string"
            ],
            "format": "int32"
          },
          "postingJournalLines": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/PostingJournalLineDisplayerDto"
            }
          },
          "modifiable": {
            "type": "boolean"
          }
        }
      },
      "PostingLineCollectionDto": {
        "required": [
          "latestPostingsHeader",
          "postingDateHeader",
          "postingReferenceHeader",
          "accountHeader",
          "postingTextHeader",
          "budgetAccountHeader",
          "debitHeader",
          "creditHeader",
          "postingValueHeader",
          "contactAccountHeader",
          "postingLines"
        ],
        "type": "object",
        "properties": {
          "latestPostingsHeader": {
            "minLength": 1,
            "type": "string"
          },
          "postingDateHeader": {
            "minLength": 1,
            "type": "string"
          },
          "postingReferenceHeader": {
            "minLength": 1,
            "type": "string"
          },
          "accountHeader": {
            "minLength": 1,
            "type": "string"
          },
          "postingTextHeader": {
            "minLength": 1,
            "type": "string"
          },
          "budgetAccountHeader": {
            "minLength": 1,
            "type": "string"
          },
          "debitHeader": {
            "minLength": 1,
            "type": "string"
          },
          "creditHeader": {
            "minLength": 1,
            "type": "string"
          },
          "postingValueHeader": {
            "minLength": 1,
            "type": "string"
          },
          "contactAccountHeader": {
            "minLength": 1,
            "type": "string"
          },
          "postingLines": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/PostingLineDisplayerDto"
            }
          }
        }
      },
      "PostingLineDisplayerDto": {
        "required": [
          "postingDate",
          "account",
          "postingText",
          "identification"
        ],
        "type": "object",
        "properties": {
          "postingDate": {
            "minLength": 1,
            "type": "string"
          },
          "postingReference": {
            "maxLength": 16,
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "account": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": "string"
          },
          "postingText": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "budgetAccount": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": [
              "null",
              "string"
            ]
          },
          "debit": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "credit": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "contactAccount": {
            "maxLength": 16,
            "minLength": 1,
            "pattern": "^[0-9A-ZÆØÅ\\-+]{1,16}$",
            "type": [
              "null",
              "string"
            ]
          },
          "identification": {
            "maxLength": 36,
            "minLength": 1,
            "pattern": "^([0-9A-Fa-f]{8}[-]?[0-9A-Fa-f]{4}[-]?[0-9A-Fa-f]{4}[-]?[0-9A-Fa-f]{4}[-]?[0-9A-Fa-f]{12})$",
            "type": "string"
          },
          "postingValue": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "PostingLineSummaryCollectionDto": {
        "required": [
          "summaryHeader",
          "postingValueHeader",
          "postingLines"
        ],
        "type": "object",
        "properties": {
          "summaryHeader": {
            "minLength": 1,
            "type": "string"
          },
          "postingValueHeader": {
            "minLength": 1,
            "type": "string"
          },
          "postingLines": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/PostingLineSummaryDisplayerDto"
            }
          }
        }
      },
      "PostingLineSummaryDisplayerDto": {
        "required": [
          "summary",
          "identification"
        ],
        "type": "object",
        "properties": {
          "summary": {
            "minLength": 1,
            "type": "string"
          },
          "identification": {
            "maxLength": 36,
            "minLength": 1,
            "pattern": "^([0-9A-Fa-f]{8}[-]?[0-9A-Fa-f]{4}[-]?[0-9A-Fa-f]{4}[-]?[0-9A-Fa-f]{4}[-]?[0-9A-Fa-f]{12})$",
            "type": "string"
          },
          "postingValue": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "ProblemDetails": {
        "type": "object",
        "properties": {
          "type": {
            "type": [
              "null",
              "string"
            ]
          },
          "title": {
            "type": [
              "null",
              "string"
            ]
          },
          "status": {
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "null",
              "integer",
              "string"
            ],
            "format": "int32"
          },
          "detail": {
            "type": [
              "null",
              "string"
            ]
          },
          "instance": {
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "RequiredValueRuleDto": {
        "required": [
          "name",
          "validationError"
        ],
        "type": "object",
        "properties": {
          "name": {
            "minLength": 1,
            "type": "string"
          },
          "validationError": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "ShouldBeIntegerRuleDto": {
        "required": [
          "name",
          "validationError"
        ],
        "type": "object",
        "properties": {
          "name": {
            "minLength": 1,
            "type": "string"
          },
          "validationError": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "StaticTextDto": {
        "required": [
          "key",
          "text"
        ],
        "type": "object",
        "properties": {
          "key": {
            "minLength": 1,
            "type": "string"
          },
          "text": {
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "UpcomingBirthdayDto": {
        "required": [
          "birthday",
          "upcomingBirthday",
          "displayName",
          "externalIdentifier"
        ],
        "type": "object",
        "properties": {
          "birthday": {
            "$ref": "#/components/schemas/BirthdayDto"
          },
          "upcomingBirthday": {
            "$ref": "#/components/schemas/BirthdayDto"
          },
          "primaryPhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "secondaryPhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "homePhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "mobilePhone": {
            "maxLength": 32,
            "minLength": 0,
            "pattern": "^[\\+]?[0-9\\s]+$",
            "type": [
              "null",
              "string"
            ]
          },
          "mailAddress": {
            "maxLength": 256,
            "minLength": 0,
            "pattern": "^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
            "type": [
              "null",
              "string"
            ]
          },
          "displayName": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          },
          "givenName": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "middleName": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "surname": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "fullName": {
            "maxLength": 256,
            "minLength": 0,
            "type": [
              "null",
              "string"
            ]
          },
          "externalIdentifier": {
            "maxLength": 256,
            "minLength": 1,
            "type": "string"
          }
        }
      },
      "UpcomingBirthdaysResponseDto": {
        "required": [
          "upcomingBirthdays",
          "staticTexts"
        ],
        "type": "object",
        "properties": {
          "upcomingBirthdays": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/UpcomingBirthdayDto"
            }
          },
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          }
        }
      },
      "UserInfoDto": {
        "required": [
          "hasAccountingAccess",
          "accountings",
          "isAccountingAdministrator",
          "isAccountingCreator",
          "isAccountingModifier",
          "modifiableAccountings",
          "isAccountingViewer",
          "viewableAccountings",
          "hasCommonDataAccess",
          "hasContactsAccess",
          "hasExternalContactsAccess"
        ],
        "type": "object",
        "properties": {
          "nameIdentifier": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "name": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "mailAddress": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "hasAccountingAccess": {
            "type": "boolean"
          },
          "defaultAccountingNumber": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "null",
              "integer",
              "string"
            ],
            "format": "int32"
          },
          "accountings": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/AccountingInfoDto"
            }
          },
          "isAccountingAdministrator": {
            "type": "boolean"
          },
          "isAccountingCreator": {
            "type": "boolean"
          },
          "isAccountingModifier": {
            "type": "boolean"
          },
          "modifiableAccountings": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/AccountingInfoDto"
            }
          },
          "isAccountingViewer": {
            "type": "boolean"
          },
          "viewableAccountings": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/AccountingInfoDto"
            }
          },
          "hasCommonDataAccess": {
            "type": "boolean"
          },
          "hasContactsAccess": {
            "type": "boolean"
          },
          "hasExternalContactsAccess": {
            "type": "boolean"
          },
          "defaultCountryCode": {
            "minLength": 1,
            "pattern": "[A-Z]{1,4}",
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "UserInfoResponseDto": {
        "required": [
          "staticTexts",
          "hasAccountingAccess",
          "accountings",
          "isAccountingAdministrator",
          "isAccountingCreator",
          "isAccountingModifier",
          "modifiableAccountings",
          "isAccountingViewer",
          "viewableAccountings",
          "hasCommonDataAccess",
          "hasContactsAccess",
          "hasExternalContactsAccess"
        ],
        "type": "object",
        "properties": {
          "staticTexts": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/StaticTextDto"
            }
          },
          "nameIdentifier": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "name": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "mailAddress": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          },
          "hasAccountingAccess": {
            "type": "boolean"
          },
          "defaultAccountingNumber": {
            "maximum": 99,
            "minimum": 1,
            "pattern": "^-?(?:0|[1-9]\\d*)$",
            "type": [
              "null",
              "integer",
              "string"
            ],
            "format": "int32"
          },
          "accountings": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/AccountingInfoDto"
            }
          },
          "isAccountingAdministrator": {
            "type": "boolean"
          },
          "isAccountingCreator": {
            "type": "boolean"
          },
          "isAccountingModifier": {
            "type": "boolean"
          },
          "modifiableAccountings": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/AccountingInfoDto"
            }
          },
          "isAccountingViewer": {
            "type": "boolean"
          },
          "viewableAccountings": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/AccountingInfoDto"
            }
          },
          "hasCommonDataAccess": {
            "type": "boolean"
          },
          "hasContactsAccess": {
            "type": "boolean"
          },
          "hasExternalContactsAccess": {
            "type": "boolean"
          },
          "defaultCountryCode": {
            "minLength": 1,
            "pattern": "[A-Z]{1,4}",
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "ValidationRuleSetDto": {
        "required": [
          "requiredValueRules",
          "minLengthRules",
          "maxLengthRules",
          "shouldBeIntegerRules",
          "minValueRules",
          "maxValueRules",
          "patternRules",
          "oneOfRules"
        ],
        "type": "object",
        "properties": {
          "requiredValueRules": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/RequiredValueRuleDto"
            }
          },
          "minLengthRules": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/MinLengthRuleDto"
            }
          },
          "maxLengthRules": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/MaxLengthRuleDto"
            }
          },
          "shouldBeIntegerRules": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/ShouldBeIntegerRuleDto"
            }
          },
          "minValueRules": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/MinValueRuleDto"
            }
          },
          "maxValueRules": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/MaxValueRuleDto"
            }
          },
          "patternRules": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/PatternRuleDto"
            }
          },
          "oneOfRules": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/OneOfRuleDto"
            }
          }
        }
      },
      "ValueDisplayerDto": {
        "required": [
          "label"
        ],
        "type": "object",
        "properties": {
          "label": {
            "minLength": 1,
            "type": "string"
          },
          "value": {
            "minLength": 1,
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "VerificationRequestDto": {
        "required": [
          "verificationKey",
          "verificationCode"
        ],
        "type": "object",
        "properties": {
          "verificationKey": {
            "pattern": "^[a-z0-9]{128}$",
            "type": "string"
          },
          "verificationCode": {
            "pattern": "^[A-Za-z0-9]{6}$",
            "type": "string"
          }
        }
      },
      "VerificationResponseDto": {
        "required": [
          "verified"
        ],
        "type": "object",
        "properties": {
          "verified": {
            "type": "boolean"
          }
        }
      }
    }
  },
  "tags": [
    {
      "name": "Accounting"
    },
    {
      "name": "Contact"
    },
    {
      "name": "Home"
    },
    {
      "name": "Security"
    }
  ]
}
```
