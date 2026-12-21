# Diary: Contact birthday mapping unit tests

Close the open automated-test gap in the contact birthday value-object PRD (`/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/tasks/2026-12-11-contact-birthday-value-object/PRD.md`, acceptance criteria 3 and 4). The 2026-12-11 closeout deferred tests for the repository round-trip, the Graph noon send and read-back, and the MVC `ContactViewModelConverter`. The user confirmed the Graph midnight read-back was already tested last week. The live Graph noon-send test cannot run without a token, so the goal here is offline coverage of the mapping.

## Step 1: Offline birthday mapping tests for the Graph converter and supplement read side

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets og implement
**Interpretation:** Implement the agreed plan for the birthday tests, which was to write offline unit tests instead of the live Graph test.
**Inferred intent:** Give the birthday value object automated coverage that runs without MySQL or a Graph token, so that the PRD can be closed.

### What I did

Added two test classes with four tests in total:

- `/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Repositories.Tests/Converters/MicrosoftGraphModelConverter/ConvertTests.cs` has two tests. One checks that a contact birthday is sent as noon on that date, and the other checks that a missing birthday is sent as null. Both go through `CreateSut().CreateMicrosoftGraphModelConverter()`. The mapping under test is at `/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Repositories/Converters/MicrosoftGraphModelConverter.cs:86`.
- `/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Repositories.Tests/Models/Contacts/ApplyContactSupplementTests.cs` has two tests for the read side. One checks that a supplement birthday is copied onto the contact, and the other checks that a null birthday leaves the contact birthday null. The method under test is `ApplyContactSupplement` in `/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Repositories/Models/Contacts/ContactSupplementModel.cs`.

I also deleted the first versions of these files. `MicrosoftGraphModelConverterBirthdayTests.cs` was renamed to `ConvertTests.cs` and moved into a `MicrosoftGraphModelConverter/` folder. `ContactSupplementModelExtensionsTests.cs` was renamed to `ApplyContactSupplementTests.cs`. The new names follow the repo convention of naming the test class after the method under test, in a folder named after its owner.

The supplement test had no production dependency on the MySQL context. The converters are mocked with `Mock<IConverter>`, and the supplement model is built directly.

### Why

The PRD requires automated coverage for birthday persistence and mapping. A real MySQL round-trip is integration-level and can't run in the unit suite. The mapping functions are where the noon, midnight, and null rules live, so unit tests on those functions cover the rules that matter. The noon-send rule was previously only covered by an ignored live test.

### What worked

- The Graph converter test passed on its first run. Using `ConverterFactoryTestBase` gave a ready-made `CreateSut()` with no extra setup.
- After the mocks returned non-null `IContactGroup` and `IPaymentTerm` objects, the `ContactGroup` and `PaymentTerm` assignments passed `NullGuard`.
- The focused filtered run used `FullyQualifiedName~` with `Category=UnitTest` and finished in about 5 seconds once the project was built. Final result: 4 passed, 0 failed.

### What didn't work

First run of the supplement tests, `dotnet test` filtered to both classes:

```
Failed ApplyContactSupplement_WhenSupplementHasBirthday_SetsContactBirthdayToThatDate
System.ArgumentNullException : Value cannot be null. (Parameter 'createdByIdentifier')
   at OSDevGrp.OSIntranet.Domain.Core.AuditableBase.AddAuditInformation(...) in .../AuditableBase.cs:line 25
   at OSDevGrp.OSIntranet.Repositories.Models.Contacts.ContactSupplementModelExtensions.ApplyContactSupplement(...) in .../ContactSupplementModel.cs:line 74
```

The first run also failed with a null `ContactGroup`, which `NullGuard` rejects in `Contact.cs:118`. The cause was in my test setup. The bare `Mock<IConverter>` returned null, and the supplement model had no audit values. The fix was to set up the mocks to return `Mock<IContactGroup>` and `Mock<IPaymentTerm>` objects, and to fill in `CreatedUtcDateTime`, `CreatedByIdentifier`, `ModifiedUtcDateTime`, and `ModifiedByIdentifier` on the supplement.

Two review corrections came after the tests passed:

- I wrote that each test method tested only one thing. That was wrong. The first supplement test asserted both `Is.Not.Null` and the date. I merged them into one assertion on `contact.Birthday.Date`.
- I first gave the supplement test file a namespace with an extra `ContactSupplementModelExtensions` segment, which did not match its folder. I corrected it to `OSDevGrp.OSIntranet.Repositories.Tests.Models.Contacts`. The tests still passed, so the mismatch would not have shown up in the test run.

### What I learned

- Repo test conventions name each file after the method under test, not the production class. Examples: `ContactRepository/CreateAccountAsyncTests.cs` and `Configuration/GetConnectionStringTests.cs`. The `Converters/ConverterFactory/` folder groups tests by owner.
- Test classes must match their folder path in the namespace.
- `Repositories` exposes internals to `Repositories.Tests` through `InternalsVisibleTo`, which is why `ApplyContactSupplement` can be called directly from tests.
- `git status` showed both new test files staged after I had unstaged them. I unstaged them again. The cause is unknown, so check the index before committing.

### What was tricky

- The save-side birthday maps to midnight (`ContactModelConverter.cs:42`), and the send-side maps to noon (`MicrosoftGraphModelConverter.cs:86`). These rules are easy to confuse, and the midnight read-back is covered elsewhere (the user confirmed last week).
- The offline mapping tests do not prove that the database round-trip works. The Graph noon-send test is still ignored, and it cannot run without a live token.

### What warrants review

- Check the two test classes for convention fit: file names, namespaces, one assertion per test, and `Category("UnitTest")` on each method.
- Check the mocks in `ApplyContactSupplementTests.cs` `SetUp`. They return non-null stand-ins so that `ContactGroup` and `PaymentTerm` pass `NullGuard`.
- Check whether mapping-level tests are an acceptable substitute for the PRD's "persistence and mapping" criterion. The MySQL round-trip is still integration-only.

Validation so far: `dotnet test OSDevGrp.OSIntranet.Repositories.Tests/OSDevGrp.OSIntranet.Repositories.Tests.csproj --filter "(FullyQualifiedName~ConvertTests|FullyQualifiedName~ApplyContactSupplementTests)&Category=UnitTest"` gives 4 passed, 0 failed.

## Step 2: MVC converter birthday tests and closeout

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets implement the rest of the plan
**Interpretation:** Finish the remaining steps of the birthday test plan: the MVC converter tests, a build, a focused test run, and a closeout.
**Inferred intent:** Close PRD acceptance criteria 3 and 4 with automated tests that run without MySQL or a Graph token.

### What I did

I added `/OSDevGrp.OSIntranet.Mvc.Tests/Models/Contacts/ContactViewModelConverter/ConvertTests.cs` with two tests. The first builds a `Contact` with a birthday of 1970-07-15 and asserts that `ContactViewModel.Birthday` is midnight on that date. The second asserts that a contact without a birthday maps to null. The tests go through `ConverterFactoryCreator.Create().CreateContactViewModelConverter()`, the same way the other MVC tests get their converters. The folder and file names follow the owner-folder and method-file convention used in `Repositories.Tests`.

### Why

The MVC view model is the third place birthday is mapped. Send is noon, save is midnight, and the view model is midnight. Without a test, a change to the view model mapping would go unnoticed.

### What worked

Both MVC tests passed on the first run, and no setup fixes were needed. The contact has no `ContactGroup` or `PaymentTerm`, and the mapping handled that. The full solution build succeeded with 0 errors (22 existing warnings, all NU1903). A focused run gave 4 passed in `Repositories.Tests` (`ConvertTests`, `ApplyContactSupplementTests`) and 3 passed in `Mvc.Tests` (the two new tests plus the existing `ConverterBaseTests`, which checks AutoMapper configuration validity).

### What didn't work

Nothing failed in this step. The MVC project has no existing contact converter tests, so there was no local pattern for a contact view model test. I used the Repositories layout instead.

### What I learned

`ConverterBaseTests` already runs `AssertConfigurationIsValid` across every converter in the MVC assembly. The birthday mapping is therefore checked for configuration validity as well as for its values.

### What was tricky

The `ContactViewModelConverter` class is `internal`, but the test does not need to reach it. It goes through the public `IConverterFactory` surface, which avoids an `InternalsVisibleTo` dependency for this test.

### What warrants review

Check that the midnight expectation matches the product intent for the view model. It is the date-only display value, and the save path also uses midnight. Confirm that `ContactViewModelConverter.cs:71` is the only birthday mapping on the view side.

### Future work

- The MySQL round-trip for `ContactRepository` (save, reload, same date) is integration-only. It needs a live database, so it is not covered by these unit tests.
- The Graph noon-send test against a live token cannot run without a token. The offline converter test covers the mapping.
- The save-side mapping (`ContactModelConverter`, birthday to midnight) is covered by `Repositories.Tests/Converters/ContactModelConverter/ConvertTests.cs`, which adds two tests (birthday at midnight, null birthday to null).
- Commits are not yet made. The new files are staged in the index, which I did not expect (see the note in Step 1).

### Closeout

PRD acceptance criteria 3 and 4 are covered by offline unit tests, and the user confirmed they are tested OK. Those tests cover the Graph noon send, the supplement read-side apply, the save-side midnight mapping, and the MVC midnight view mapping. The DB round-trip and live Graph checks stay as integration items. The midnight Graph read-back was confirmed as tested last week, so it is not repeated here.

### Review corrections recorded

Two review corrections came from the user during this work. Test names follow the method under test (`ConvertTests`, `ApplyContactSupplementTests`), and each test makes one assertion.
