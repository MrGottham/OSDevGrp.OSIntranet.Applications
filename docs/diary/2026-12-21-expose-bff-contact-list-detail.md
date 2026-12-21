# Diary: Expose BFF contact list and detail

This iteration adds the list and detail HTTP endpoints described in the BFF contacts PRD, leaving the birthday-list endpoint for later.

## Step 1: Add the contact HTTP contract

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets implement the plan
**Interpretation:** Implement the agreed contact list and detail slice, including the specified DTO hierarchy, validation constants, and one shared birthday DTO.
**Inferred intent:** Expose the already implemented contact features to authorized BFF clients without duplicating birthday calculations.

### What I did

Added a contact authorization policy, list and detail controller actions, contact DTOs and shared validation constants. Both nullable birthday properties use the same `BirthdayDto`, mapped from the existing dynamic texts. Added `/OSDevGrp.OSIntranet.Bff.WebApi/Contact.http` with example requests.

### Why

The gateway and domain-service query features already exist; the missing HTTP layer is needed for clients to consume them. The DTO hierarchy follows `/TODO.md` while the birthday shape follows the approved nested PRD contract.

### What worked

The controller follows the existing accounting pattern and the current bearer-token forwarding already covers contact routes.

### What didn't work

The first focused compilation command completed successfully before tests existed and reported no matching tests. After adding HTTP tests, `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --no-restore --filter 'FullyQualifiedName~Controllers.Contact&Category=UnitTest'` failed with `CS9137: The 'interceptors' feature is not enabled in this namespace` in the OpenAPI source-generated file. The test project does not enable the application project's OpenAPI interceptor settings; the test host needs an alternative registration that does not require changing the project configuration.

### What I learned

The existing global schema validation filter also validates outgoing DTOs; this iteration does not introduce another validation pass or alter that existing behavior.

### What was tricky

The original TODO contains older birthday and 404 requirements, so the approved PRD and subsequent user decisions take precedence for those contracts.

### What warrants review

Review the two nullable birthday mappings and the contact policy, particularly the claim and the detail 404 metadata.

### Future work

The upcoming-birthdays endpoint is a separate slice.

## Step 2: Match existing policy registration

**Author:** main

### Prompt Context

**Verbatim prompt:** I don't like the #sym:ConfigureContact approach. Lets make the polity in program as we do with the other policies
**Interpretation:** Inline the contact authorization policy in `/OSDevGrp.OSIntranet.Bff.WebApi/Program.cs` rather than configuring it through a helper.
**Inferred intent:** Keep the new policy consistent with the existing accounting policies.

### What I did

Moved the contact policy registration into `Program.cs` and removed `Policies.ConfigureContact`. The isolated HTTP test host independently registers the same policy.

### Why

The other application policies are declared directly in `Program.cs`, making their required claims visible together.

### What worked

The focused command `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --no-restore --filter 'FullyQualifiedName~Controllers.Contact&Category=UnitTest'` passed all 50 cases after the policy was moved. The earlier `dotnet build OSDevGrp.OSIntranet.Applications.sln --no-restore` passed with 14 warnings and no errors.

### What didn't work

The initial test-host OpenAPI registration produced compiler error `CS9137` because the test project does not enable its source-generated interceptor. Sharing the production OpenAPI registration through `ProgramHelper.ConfigureOpenApi` removed the test-project generator error and lets the tests exercise the production OpenAPI configuration.

### What I learned

The HTTP test host uses the real MVC filters and a fake authentication handler, but must register its own copy of the contact policy because it does not start the production application.

### What was tricky

The test host policy is deliberately separate from production registration, so a change to the production claim requirements must be mirrored in the test host.

### What warrants review

Compare the contact policy in `Program.cs` with accounting and confirm the test host policy remains equivalent. Verify the route-level 404 and the generated BFF OpenAPI document.

### Future work

The service-independent solution test run was moved to the background before the policy change; its final result has not been observed. The upcoming-birthdays endpoint remains out of scope.

## Step 3: Align contact controller tests with accounting

**Author:** main

### Prompt Context

**Verbatim prompt:** The #sym:ContactControllerTests does not following our test pattern. Look at tests for the accounting controllere, where we make a test class for each method
**Interpretation:** Organize the contact controller tests into separate classes for the list and detail actions, as the accounting controller tests do.
**Inferred intent:** Make each controller action's tests easier to find and maintain, with focused checks for individual behaviors.

### What I did

Replaced `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactControllerTests.cs` with separate `ContactsAsyncTests` and `ContactAsyncTests` classes under `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactController/`. Split the combined request assertions into individual checks and retained cancellation coverage.

### Why

The accounting tests use one fixture per action and test each request property independently.

### What worked

The existing test dependencies and contact response factory can be reused without changing production behavior. The full contact test filter passed 62 cases after resolving the namespace collision.

### What didn't work

`dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --no-restore --filter 'FullyQualifiedName~Controllers.Contact.ContactController&Category=UnitTest'` initially failed with `CS0118: 'ContactController' is a namespace but is used like a type` in `ContactHttpTests.cs`. The new namespace shadowed the controller type; the HTTP test now uses its fully qualified name.

### What I learned

The controller test namespace shares its final segment with the production controller class, so sibling tests need an explicit type qualification where the names collide.

### What was tricky

The HTTP test fixture lives in the parent contact namespace and refers to the controller type when registering MVC application parts.

### What warrants review

Confirm each action fixture covers the same request and cancellation information as the original combined tests.

### Future work

The upcoming-birthdays endpoint remains out of scope.

## Step 4: Organize contact DTO mapping tests

**Author:** main

### Prompt Context

**Verbatim prompt:** #sym:ContactDtoTests looks like is tests the map method. Please following our test pattern and put tests for Map into one class named MapTests placed in the folder matching this pattern: Dtos/[DtoName]
**Interpretation:** Give each DTO's mapping tests a `MapTests` class beneath the corresponding DTO test folder.
**Inferred intent:** Match the existing controller DTO test layout and keep each mapping behavior easy to locate.

### What I did

Moved the mapping checks from `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactDtoTests.cs` into `MapTests` classes under the matching `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactController/Dtos/` folders. Split the name, phone, and birthday checks into individual assertions. Moved validation checks into separate `ValidationTests` classes for the relevant DTOs.

### Why

Existing DTO tests use a folder per DTO and a test class per method. Separating validation avoids placing non-mapping tests in `MapTests`.

### What worked

`dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --no-restore --filter 'FullyQualifiedName~Controllers.Contact&Category=UnitTest'` passed all 81 tests.

### What didn't work

Nothing failed during this step.

### What I learned

The existing contact test-data factory remains usable from the nested DTO test namespaces.

### What was tricky

The DTO test namespace ends in the same name as the production DTO, so the test classes use type aliases to disambiguate them.

### What warrants review

Confirm the per-DTO folders and separated mapping assertions match the established test organization.

### Future work

The upcoming-birthdays endpoint remains out of scope.

## Step 5: Place DTO tests directly under contact

**Author:** main

### Prompt Context

**Verbatim prompt:** The Dto folder containing tests should be placed directly under Contact and not the ContactController folder
**Interpretation:** Move the DTO test folders from `Contact/ContactController/Dtos` to `Contact/Dtos`.
**Inferred intent:** Keep DTO tests separate from controller-action tests.

### What I did

Moved the seven DTO test files under `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/Dtos/` and updated their namespaces.

### Why

The requested layout places controller tests and DTO tests beside each other.

### What worked

`dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --no-restore --filter 'FullyQualifiedName~Controllers.Contact&Category=UnitTest'` passed all 81 tests.

### What didn't work

Nothing failed during this step.

### What I learned

The existing test-data factory remains accessible from the new namespaces.

### What was tricky

The controller action test files remain in their existing folder; only DTO tests were moved.

### What warrants review

Confirm the DTO folders are directly under `Controllers/Contact/Dtos`.

### Future work

The upcoming-birthdays endpoint remains out of scope.

## Step 6: Use populated contact-list test data

**Author:** main

### Prompt Context

**Verbatim prompt:** Please take a look how we make test data for the AccountingController and see if we use the samme pattern. Make sure we did not return an empty array of contacts when testing the ContactsAsync method
**Interpretation:** Compare the contact controller fixtures with accounting and ensure the list-action tests exercise a populated contact response.
**Inferred intent:** Avoid tests passing when the controller drops contacts, and reuse the repository's existing fixture pattern.

### What I did

Updated `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactController/ContactsAsyncTests.cs` to create three contact models using the shared service-gateway fixture builder and static texts using the existing WebApi test helper. The mocked response is configured in `CreateSut`, following the accounting tests. Added separate tests for the returned count and ordered identifiers.

### Why

The previous list-action fixture returned an empty contact array, unlike the populated accounting fixture, so the controller tests could not detect dropped contacts.

### What worked

`dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --no-restore --filter 'FullyQualifiedName~Controllers.Contact.ContactController.ContactsAsyncTests&Category=UnitTest'` passed all 9 tests.

### What didn't work

Nothing failed during this step.

### What I learned

The shared fixture library already has a single-contact builder, while accounting additionally has a collection builder. The contact HTTP tests use a separate valid-data fixture because those tests exercise response validation as well as mapping.

### What was tricky

The fixture-built phone and email values are arbitrary strings, so they are suitable for direct controller unit tests but not for tests running the response-validation filter.

### What warrants review

Confirm that the three generated contacts are returned in order and that the list-action tests no longer configure an empty contact collection.

### Future work

The upcoming-birthdays endpoint remains out of scope.

## Step 7: Consolidate contact test fixtures

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets make the fixes and remove [ContactTestData.cs](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactTestData.cs)
**Interpretation:** Use the shared contact model fixture instead of the duplicate contact constructor, retain a small helper for contact responses, and remove `ContactTestData.cs`.
**Inferred intent:** Keep contact test data consistent across projects while preserving valid data for the HTTP validation tests.

### What I did

Kept the original `CreateContactModel(Fixture, BirthdayModel?, BirthdayModel?)` entry point and added `CreateContactModelWithValidDetails` in `/OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData/FixtureExtensions.cs`. Both use one model-construction method; the new entry point supplies valid phone and email values. Replaced `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactTestData.cs` with a fixture extension that creates only the contact response and its displayers. Mapping tests now compare output to fixture-generated input, and the HTTP tests use the valid-details entry point.

### Why

The shared builder already constructs contact models, but the HTTP tests need data that passes the response-validation filter. Preserving the original signature avoids disrupting existing consumers.

### What worked

`dotnet build OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData/OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData.csproj --no-restore` passed without warnings or errors. The contact-filtered BFF WebApi tests passed 83 cases and the contact-filtered BFF DomainServices tests passed 211 cases; these exercise the new and existing fixture entry points respectively.

### What didn't work

Nothing failed during this step.

### What I learned

The generated contact model is immutable, so the valid-details variant must supply the valid values when constructing the model.

### What was tricky

The existing fixture method is public and used by other test projects, so its original signature and default data-generation behavior remain unchanged.

### What warrants review

Review the two fixture entry points and verify the HTTP test fixture still contains distinct current and upcoming ages.

### Future work

The upcoming-birthdays endpoint remains out of scope.

## Step 8: Align contact fixture organization

**Author:** main

### Prompt Context

**Verbatim prompt:** Is [ContactFixtureExtensions](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactFixtureExtensions.cs#L11) containing mathcing logic as [FixtureExtensions](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Accounting/Dtos/FixtureExtensions.cs#L9) ? Is so this should be placed under the Dtos folder
**Interpretation:** Compare the contact fixture helper with accounting and place it consistently when it serves a similar purpose.
**Inferred intent:** Follow the existing test organization and naming conventions.

### What I did

Moved the contact helper under `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/Dtos/`, updated its namespace and callers, and later renamed its file and class to `FixtureExtensions` as requested. Removed the empty DTO directories left under `ContactController`.

### Why

Both helpers provide fixture-backed dynamic-text data for DTO tests. The contact helper also constructs a complete response for controller tests.

### What worked

The contact-filtered BFF WebApi tests passed 83 cases after the move and after the rename.

### What didn't work

The empty directories were initially left behind and were removed after the user pointed them out.

### What I learned

The contact response fixture is shared by controller and DTO tests, even though its location follows the DTO fixture convention.

### What was tricky

Moving the helper required its callers outside the DTO namespace to import the new namespace.

### What warrants review

Check that `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/Dtos/FixtureExtensions.cs` remains consistent with the accounting test helper.

### Future work

The upcoming-birthdays endpoint remains out of scope.

## Step 9: Remove contact HTTP tests

**Author:** main

### Prompt Context

**Verbatim prompt:** I don't think we need the [ContactHttpTests.cs](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactHttpTests.cs) as we do not have simmulary tests for the other controllers
**Interpretation:** Remove the contact-specific HTTP test host and its test-only support code.
**Inferred intent:** Keep the contact tests consistent with the other controller tests.

### What I did

Deleted `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactHttpTests.cs`, removed the valid-contact-details fixture variant used only by those tests, and restored the OpenAPI registration to `/OSDevGrp.OSIntranet.Bff.WebApi/Program.cs`. The original shared contact-model fixture remains unchanged.

### Why

The other controllers do not have equivalent HTTP tests, and the supporting fixture and OpenAPI helper existed for that test host.

### What worked

`dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --no-restore --filter 'FullyQualifiedName~Controllers.Contact&Category=UnitTest'` passed all 71 remaining contact cases.

### What didn't work

Nothing failed during this step. The test command reported existing `NU1903` warnings for `Microsoft.Bcl.Cryptography` 10.0.2.

### What I learned

The removed HTTP tests were the only consumers of the valid-details fixture variant and the extracted OpenAPI registration helper.

### What was tricky

Removing the host also removes its HTTP-level coverage of authorization, routing, response validation, error responses, and OpenAPI output; the remaining tests exercise controller and DTO behavior directly.

### What warrants review

Review the remaining contact controller and DTO tests in `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/` and the restored OpenAPI registration in `/OSDevGrp.OSIntranet.Bff.WebApi/Program.cs`.

### Future work

The upcoming-birthdays endpoint remains out of scope.
