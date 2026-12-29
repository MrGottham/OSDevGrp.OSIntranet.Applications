# Diary: Expose BFF contacts, iteration 1, 404 contract closeout

This slice closes out the 404 contract for the BFF contacts PRD. Most of the 404 work already existed. The slice adds caller-level tests and corrects the PRD's outdated statements.

## Step 1: Verify the existing 404 contract

**Author:** main

### What I did

- Checked the generated client in `WebApiClient.generated.cs`. `ContactAsync` already has a `status_ == 404` branch.
- Checked `ContactController.cs`. The detail action has `[ProducesResponseType(StatusCodes.Status404NotFound)]`, which feeds the Swagger document.
- Checked `WebApiClientExceptionExtensions.ToServiceGatewayException`. It already maps 404 to `ServiceGatewayNotFoundException`.
- Checked `ProblemDetailsFactory`. It already maps `ServiceGatewayNotFoundException` to 404 ProblemDetails, and `CreateProblemDetailsTests` covers it.

### What worked

The upstream document and the generated client already expose 404, so no production code changed. The PRD's claim that the upstream document does not declare 404 was wrong.

## Step 2: Add caller-level 404 tests

**Author:** main

### What I did

- Added `GetContactAsync_WhenWebApiClientThrowsWebApiClientExceptionWithNotFound_ThrowsServiceGatewayNotFoundException` to `ContactGateway/GetContactAsyncTests.cs`.
- Added the matching accounting test to `AccountingGateway/GetAccountAsyncTests.cs`. It is the regression case for the global 404 translation, which used to throw `NotSupportedException`.
- Both tests assert that the upstream exception is preserved as the inner exception.

### Why

The PRD's AC4 asks for caller-level coverage for a contact caller and an accounting caller.

### What I did not add

- A new 404 ProblemDetails test in `Bff.WebApi.Tests`. The factory test already covers it, and a route-level test needs the BFF contact controller, which is a later iteration.

## Step 3: Refresh the BFF contacts PRD

**Author:** main

### What I did

- Updated the PRD notes on the upstream response filter, the generated client, and the shared exception conversion so they match the code.

## Verification

- `dotnet build OSDevGrp.OSIntranet.Applications.sln`: 0 errors.
- `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"`: all projects pass, 0 failures. This also covers the dynamic-texts slice, which had not been rerun since its last edits.
