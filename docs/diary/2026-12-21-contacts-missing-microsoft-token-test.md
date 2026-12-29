# Diary: Regression tests for a missing Microsoft token on contact features

Follow-up to the `expose-bff-contacts` closeout. The PRD (AC2) requires every contact query feature to require `HasContactsAccess` and `HasMicrosoftToken`. The shared check lived in `ExternalContactProviderFeatureBase` and was tested only through a stub subclass, so nothing proved that the three concrete features enforce it.

## Step 1: Add per-feature missing-token permission tests

**Author:** main

### Prompt Context

**Verbatim prompt:** Can me make an  automated regression test as we miss a microsoft token?
**Interpretation:** Add an automated test that fails if a contact feature stops rejecting requests when the user has no Microsoft token.
**Inferred intent:** Keep the AC2 Microsoft-token requirement from regressing in the three contact query features (`ContactFeature`, `ContactsFeature`, `UpcomingBirthdaysFeature`) without adding redundant tests.

### What I did
Investigated the permission path first. `ExternalContactProviderFeatureBase.VerifyPermissionAsync` in `/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/ExternalContactProviderFeatureBase.cs` returns `IsAuthenticated && HasContactsAccess && HasMicrosoftToken(...)`. None of the three concrete features override it. Existing tests already cover the base-class combinations (`ExternalContactProviderFeatureBase/VerifyPermissionAsyncTests.cs`) and the real token parsing (`Security/UserHelper/HasMicrosoftTokenTests.cs`).

Added one test file per concrete feature, each with a single test:

- `/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/Contact/ContactFeature/VerifyPermissionAsyncTests.cs`
- `/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/Contacts/ContactsFeature/VerifyPermissionAsyncTests.cs`
- `/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdaysFeature/VerifyPermissionAsyncTests.cs`

Each test sets the permission checker to authenticated and with contacts access, but without a Microsoft token, then asserts that `VerifyPermissionAsync` returns `false`. The setup follows the accounting feature's `VerifyPermissionAsyncTests.cs` and reuses `PermissionCheckerMockExtensions.Setup` and `ContactFeatureTestBase`.

Ran the focused suite:
`dotnet test OSDevGrp.OSIntranet.Bff.DomainServices.Tests/OSDevGrp.OSIntranet.Bff.DomainServices.Tests.csproj --filter "FullyQualifiedName~VerifyPermissionAsync&Category=UnitTest"`
Result: Passed 315, Failed 0.

### Why
The base-class test proves the shared logic. The per-feature tests prove each feature actually uses that logic, which is what the regression needs to catch. One test per feature avoids repeating the full truth table, since the table is already covered in the base class.

### What worked
- Copying the accounting feature's test shape made the files predictable and quick to write.
- `PermissionCheckerMockExtensions.Setup` already has a `hasMicrosoftToken` parameter, so no helper changes were needed.
- The focused filter ran the new tests alongside the existing `VerifyPermissionAsync` tests in one pass.

### What didn't work
First build failed with a missing type:

```
VerifyPermissionAsyncTests.cs(43,35): error CS0246: The type or namespace name 'UpcomingBirthdaysRequest' could not be found
```

`UpcomingBirthdaysRequest` lives in `Features.Queries.Contact.UpcomingBirthdays`, which I had not imported. Fixed by adding that using.

Second build failed on the security-context helper:

```
VerifyPermissionAsyncTests.cs(38,129): error CS1061: 'Fixture' does not contain a definition for 'CreateSecurityContext'
```

`CreateSecurityContext` is an extension in `OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData`, which I had not imported in any of the three files. Fixed by adding that using to all three.

### What I learned
- The `UpcomingBirthdaysRequest` type is in the feature's own namespace, not the `Contact` namespace. Its `ExecuteAsyncTests` file imports it explicitly.
- `CreateSecurityContext` is a `Fixture` extension from the `ServiceGateways.TestData` project, so any test using it needs that using.

### What was tricky
The three features have different constructor signatures. `ContactsFeature` takes no contact-texts builder, while the other two take one. Passing `new Mock<...>().Object` for unused dependencies keeps each test self-contained without making the base class more complex.

### What warrants review
- Confirm the three tests are intentionally small. They duplicate the setup but not the scenario, so they are not a copy of the base-class truth table.
- Validate by running `dotnet test ... --filter "FullyQualifiedName~VerifyPermissionAsync&Category=UnitTest"` on the Bff.DomainServices.Tests project.
- The three files are staged (`A`) in git, along with `docs/diary/2026-12-21-expose-bff-contacts-closeout.md`. No commit was made.

### Future work
- Mutation check: temporarily drop `HasMicrosoftToken` from `ExternalContactProviderFeatureBase.VerifyPermissionAsync` to confirm the three new tests fail. This was not run in this step.
- Run the full unit suite `dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"` before committing.
