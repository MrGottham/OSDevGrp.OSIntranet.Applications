# Diary: Expose BFF contacts, query layer

This slice adds the BFF query layer for contacts. It covers the `IContactGateway` rename, the external-provider base feature, the `Contacts`, `Contact`, and `UpcomingBirthdays` features, static text coverage, and the `Contacts` label on the index page. The React and MVC wiring are not part of this slice.

## Step 1: Rename the gateway method and its tests

**Author:** main

### What I did

- Renamed `GetUpcomingBirthdays` to `GetUpcomingBirthdaysAsync` in `IContactGateway` and `ContactGateway`.
- Renamed `GetUpcomingBirthdaysTests.cs` and its class to `GetUpcomingBirthdaysAsyncTests`.

### Why

The user asked for the rename so the gateway methods follow the async naming used elsewhere.

## Step 2: Add the contact features on a shared external-provider base

**Author:** main

### What I did

- Renamed `ContactFeatureBase` to `ExternalContactProviderFeatureBase`. It holds the permission check and the 11 static text specifications shared by the contact features.
- Merged the two per-feature `VerifyPermissionAsyncTests` into one test class on `ExternalContactProviderFeatureBase`, using a nested `TestFeature`.
- Added `ContactsFeature` and `ContactFeature`, each with request and response types.
- Kept `ContactFeatureTestBase`. Its `CreateContactsRequest` and `CreateContactRequest` helpers are shared by both feature test classes.

### What worked

- Testing the permission check once on the base class removed duplicate tests from each feature.

## Step 3: Add the UpcomingBirthdays feature

**Author:** main

### What I did

- Added `UpcomingBirthdaysRequest`, `UpcomingBirthdaysResponse`, `UpcomingBirthdayEntry`, and `UpcomingBirthdaysFeature`.
- Added 15 `ExecuteAsync` test cases.

### What didn't work

- AutoFixture cannot create `DateOnly`. The tests register a `DateOnly` customization on the fixture.
- The generated `ContactModel` has only get-only properties, so the tests call its 16-argument constructor instead of AutoFixture `With(...)`.
- The namespace `...UpcomingBirthdaysFeature` collides with the class name, so `CreateSut` uses the fully qualified name.

## Step 4: Cover every static text key in ExecuteAsync

**Author:** main

### What I did

- `ContactsFeature`, `ContactFeature`, and `UpcomingBirthdaysFeature` tests now cover all 11 base keys from `ExternalContactProviderFeatureBase`. Before this, each covered only 4.
- `UpcomingBirthdaysFeature` also covers its own 4 keys, for 15 cases.

## Step 5: Add the Contacts label to the index page

**Author:** main

### What I did

- `IndexFeature.GetStaticTextSpecifications` adds `StaticTextKey.Contacts` only in the authenticated branch.
- Added a test that the key is present for authenticated users, and one that it is absent for anonymous users.

### Verification

- `dotnet test ... --filter "FullyQualifiedName~Features.Queries.Home.Index&Category=UnitTest"`: 36 passed.

## Step 6: Verify the query layer

**Author:** main

### Verification

- `dotnet build OSDevGrp.OSIntranet.Applications.sln`: 0 errors, 22 warnings. The NU1903 warning for `Microsoft.Bcl.Cryptography` 10.0.2 predates this change.
- `dotnet test --no-build --filter "Category=UnitTest"`:
  - `Bff.DomainServices.Tests`: 2317 passed.
  - `Bff.ServiceGateways.Tests`: 290 passed.
  - `Bff.WebApi.Tests`: 755 passed.

### Open items

- Acceptance criterion 7 of the expose-bff-contacts PRD asks for logging of skipped entries without contact details. The user chose `logSkipped=false`, so no logging was added. The conflict is still open.
- `ContactFeatureTestBase` inherits `PageFeatureTestBase` without using it. It could become a static helper. Not changed.
- The contact dynamic-texts PRD (`tasks/2026-12-14-contact-dynamic-texts/PRD.md`) is written but not implemented.

## Step 7: Remove logging from the expose-bff-contacts acceptance criteria

**Author:** main

### Prompt Context

**Verbatim prompt:** "Lets update the acceptance criteria as we do not need logging. We will refine the new PRD later. **`ContactFeatureTestBase`** inheriting is accepted"
**Interpretation:** Drop the logging requirement from the expose-bff-contacts PRD. Leave the contact dynamic-texts PRD for later refinement. Accept the `ContactFeatureTestBase` inheritance as it is, with no code change.
**Inferred intent:** Close the open AC7 conflict from Step 6 so the PRD matches the agreed `logSkipped=false` behavior.

### What I did

- In `/tasks/2026-12-11-expose-bff-contacts/PRD.md`, AC7 now says the BFF skips an entry without logging and without substituting a date or age. Before, it said the BFF logs an upstream contract violation.
- In the same file, AC9 now says "skipping malformed upstream entries". Before, it said "skipping and logging".
- A search of the file finds no remaining logging references.
- I made no change to `ContactFeatureTestBase`, which keeps its inheritance of `PageFeatureTestBase`.
- I did not change `/tasks/2026-12-14-contact-dynamic-texts/PRD.md`.

### Why

The user decided that logging is not needed. Keeping AC7 unchanged would have left the PRD saying something the code does not do.

### What worked

- Both logging references were in two ACs, so the edit stayed small.

### What didn't work

- My first check after the two edits still showed the old wording. The cause was a stale grep, not a failed edit. A second grep confirmed both edits had landed.

### What I learned

- The PRD's AC7 and AC9 are the only places that mention logging.

### What was tricky

- Dropping logging changes the contract. Skipped entries now leave no trace at all. Nothing in the PRD or in the code records them, so bad upstream data can go unnoticed.

### What warrants review

- `/tasks/2026-12-11-expose-bff-contacts/PRD.md`, AC7 and AC9. Confirm that skipping silently matches what you want.

### Future work

- The contact dynamic-texts PRD is still open. Its three questions are not answered.
- The expose-bff-contacts PRD still lists work beyond the query layer: controllers, DTOs, OpenAPI 404 metadata, and the React frontend.

## Step 8: Move the contact age limits into ContactRuleSetSpecifications

**Author:** main

### Prompt Context

**Verbatim prompt:** "In the accounting area we have [AccountingRuleSetSpecifications](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/Validation/AccountingRuleSetSpecifications.cs#L3) placed in the logic for validation. This is used for building rulesets and defines values used by Dtos exposing data. I think we should have a ContactRuleSetSpecifications where we put [MinimumAge](git:/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdaysFeature.cs?%7B%22path%22%3A%22%2Fhome%2Fos%2Fosdevgrp%2FOSDevGrp.OSIntranet.Applications%2FOSDevGrp.OSIntranet.Bff.DomainServices%2FFeatures%2FQueries%2FContact%2FUpcomingBirthdays%2FUpcomingBirthdaysFeature.cs%22%2C%22ref%22%3A%22%22%7D#L15) named AgeMinimumValue and [MaximumAge](git:/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdaysFeature.cs?%7B%22path%22%3A%22%2Fhome%2Fos%2Fosdevgrp%2FOSDevGrp.OSIntranet.Applications%2FOSDevGrp.OSIntranet.Bff.DomainServices%2FFeatures%2FQueries%2FContact%2FUpcomingBirthdays%2FUpcomingBirthdaysFeature.cs%22%2C%22ref%22%3A%22%22%7D#L16) named AgeMaximumValue as we gona have the same values put in on validation attributes in Dtos. The [UpcomingBirthdaysFeature.cs](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdaysFeature.cs) should use those values as well"
**Interpretation:** Move the feature's private age constants into a `ContactRuleSetSpecifications` class next to `AccountingRuleSetSpecifications`, named `AgeMinimumValue` and `AgeMaximumValue`, so future DTO validation attributes can use the same values.
**Inferred intent:** One source for the age limits, shared by the feature now and by the contact DTOs later.

### What I did

- Added [ContactRuleSetSpecifications.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/Validation/ContactRuleSetSpecifications.cs) in the `Interfaces` project with `AgeMinimumValue = 0` and `AgeMaximumValue = 999`.
- In [UpcomingBirthdaysFeature.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdaysFeature.cs), removed the private `MinimumAge` and `MaximumAge` constants and the `#region Constants` block. `IsValidAge` now uses the shared values. I added a `using` for the `Validation` namespace.
- Ran `dotnet test ... --filter "FullyQualifiedName~UpcomingBirthdays&Category=UnitTest"`: 26 passed, 0 failed. The filter run builds the projects, so the change compiles.

### Why

The accounting constants sit in the `Interfaces` project, so the WebApi DTOs can reference them. The contact DTOs will need the same 0 to 999 range in their `[Range]` attributes (PRD AC8). Defining the values once keeps the feature check and the DTO attribute from drifting apart.

### What worked

- The change was small. The existing tests covered the age boundaries, so they confirmed nothing changed.

### What didn't work

- Nothing failed in this step.

### What I learned

- `AccountingRuleSetSpecifications` is in `Interfaces`, while the feature that uses it lives in `DomainServices`. Putting the new class in `Interfaces` follows the same layout.

### What was tricky

- The DTO attributes are not written yet, so nothing outside the feature uses `ContactRuleSetSpecifications` at the moment. The class only becomes a shared source once the contact DTOs exist.

### What warrants review

- [ContactRuleSetSpecifications.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/Validation/ContactRuleSetSpecifications.cs): confirm the names and the 0 to 999 range match AC7 and AC8 of the expose-bff-contacts PRD.
- Run the upcoming-birthday tests to confirm the range boundaries (0, 999, 1000) still behave as before.

### Future work

- Use `ContactRuleSetSpecifications.AgeMinimumValue` and `AgeMaximumValue` in the contact DTO `[Range]` attributes when those DTOs are added.
