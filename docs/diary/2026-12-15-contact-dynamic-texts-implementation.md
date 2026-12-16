# Diary: Build contact birthday texts on the shared dynamic-text builder

This session moved contact birthday display values onto a shared `IContactTextsBuilder` and exposed the results on the contact detail response.

## Step 1: Add the contact texts builder and integrate both features

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets make a plan for this

**Interpretation:** Implement the domain-service slice of [PRD.md](../../tasks/2026-12-14-contact-dynamic-texts/PRD.md) that the refinement diary defined.

**Inferred intent:** Let contact detail and upcoming birthdays share one formatting path without changing which contacts appear in the upcoming birthdays list.

### What I did

I added `IContactTexts` and `IContactTextsBuilder` in the Interfaces project, with `ContactTexts` and `ContactTextsBuilder` in the DomainServices project. The builder formats the birthday and upcoming birthday pairs independently, and it throws `ArgumentNullException` for a null model or format provider. `UpcomingBirthdayEntry` now takes `IContactTexts` and throws when any of its four displayers is missing. `UpcomingBirthdaysFeature` skips contacts without both birthday pairs before calling the builder. `ContactFeature` returns the texts on `ContactResponse.Texts` and adds the DateOfBirth, Age, and UpcomingBirthday labels to `StaticTexts`.

### Why

Formatting lives in one place, and the feature layer only decides eligibility. Throwing on missing displayers in `UpcomingBirthdayEntry` makes a malformed entry fail loudly instead of rendering partial text.

### What worked

Mocking the builder with a `ContactTextsBuilderMockExtensions.Setup` helper, following `AccountingTextsBuilderMockExtensions`, kept the feature tests short. The fixture helper `CreateContactModel` builds models through the public constructor because the birthday properties are get-only.

### What didn't work

The first build failed with eight `CS1061` errors on `DefaultArguments()`. The extension lives in `OSDevGrp.OSIntranet.Bff.DomainServices.Logic.StaticText`, and the new files lacked that `using`. Adding it fixed the build.

### What I learned

Moq returns null for interface properties by default. A feature test that hands `UpcomingBirthdayEntry` texts with null displayers now throws, so the builder mock must supply complete default texts.

### What was tricky

The test namespaces `ContactTextsBuilder` and `UpcomingBirthdayEntry` clash with the class names. The tests reference those classes fully qualified, as existing tests do.

### What warrants review

Confirm that `UpcomingBirthdaysFeature` still skips contacts with a missing birthday or upcoming birthday, and that `ContactResponse.Texts` is the name the HTTP slice will map.

### Future work

Map `ContactResponse.Texts` to the BFF HTTP contract in the BFF contacts PRD. Upcoming birthday HTTP mapping follows from the same displayers.

## Step 2: Test the builder, the entry, and both features

**Author:** main

### What I did

I added `BuildAsyncTests` for the builder, covering null arguments, presence combinations, labels, Danish date and age formatting, and the single-age `AgeAndYears` argument. I added `ConstructorTests` for `UpcomingBirthdayEntry`, covering null `contactTexts` and each missing displayer. I updated the upcoming birthdays feature tests to mock the builder and assert that skipped contacts never reach it, and I added builder-call and returned-texts tests to the contact feature tests.

### What worked

The full `OSDevGrp.OSIntranet.Applications.sln` build succeeded. The unit suite (`Category=UnitTest`) passed on all nine test projects: 2338 in DomainServices.Tests and 6533 in BusinessLogic.Tests, among others.

### What didn't work

An `edit` call failed because `old_str` did not match the file's trailing helper section exactly. Re-viewing the file and editing smaller blocks fixed it. A removed `CreateContactModel(Fixture, BirthdayModel?, BirthdayModel?)` overload was still referenced in one test, which the compiler caught.

### What warrants review

Check that `ContactFeature` tests cover the three added static text keys and that the Danish "D" dates in `BuildAsyncTests` match the formatting used by the upcoming birthdays list.

### Future work

Run the BFF HTTP slice from the contacts PRD on top of `ContactResponse.Texts`.

## Step 3: Enforce one assert per test and prove the feature results come from the builder

**Author:** main

### Prompt Context

**Verbatim prompt:** "The [BuildAsyncTests] does not following our test pattern letting one method test only one thing", "We still have muliple assert in some test methods", "We also have the problems in ConstructorTests", "I think we should test for that aswel make sure we have a simular test for this for the ContactFeature", "Should we change the Setup for _contactTextsBuilderMock to have fixture and the four texts as arguments?", and "A".

**Interpretation:** The team's test convention is one assert per method. The user also wanted proof that each feature response carries the builder's displayers, not freshly built ones. Finally, the mock setup should follow the accounting pattern without duplicated helpers.

**Inferred intent:** Make the new tests readable and focused, and make sure the feature layers cannot quietly bypass the shared builder.

### What I did

I split the multi-assert tests in `BuildAsyncTests` into one assert per method, which left 23 tests. In `ConstructorTests` for `UpcomingBirthdayEntry`, I rewrote the null-argument checks as one `Assert.That(() => ..., Throws...)` each, and split the success test into five methods. In `UpcomingBirthdaysFeature/ExecuteAsyncTests`, I added four single-assert tests that check each entry displayer is the same instance the builder returned. `CreateSut` now takes an optional `IContactTexts`. `ContactFeature` already had the equivalent check on `ContactResponse.Texts`, so I did not add tests there. I moved the four-displayer factory from a private method into `ContactTextsBuilderMockExtensions.CreateContactTexts` as `internal`, with optional arguments, and removed the duplicate from the upcoming birthdays test.

### Why

Single-assert tests name the behaviour that broke when they fail. The result-identity tests close the gap where a feature could ignore the builder and still pass. Sharing one factory keeps the mock shape in one place, as `AccountingTextsBuilderMockExtensions` does for accounting.

### What worked

`ConstructorTests` passed 11 of 11 on the first run after the rewrite. `BuildAsyncTests` passed 23 of 23 after the split. Every test method in the four contact-related test files has at most one assert, which I checked with a per-method count. The contact filter passed 208 of 208 after the factory move, and the upcoming birthdays feature suite passed 28 of 28 after the four new tests.

### What didn't work

No failures were recorded in this step. The full `Category=UnitTest` run for `Bff.DomainServices.Tests` passed 2351 of 2351 after the single-assert split, but I did not rerun it after adding the four builder-result tests and moving the factory. Only the contact-filtered and upcoming-birthdays-filtered runs cover those changes.

### What I learned

A result-identity test (`Is.SameAs`) on a mock-returned displayer is a stronger check than a value check. A feature that formats its own displayers would still produce the right text in a value check, so value checks alone do not prove the builder is used.

### What was tricky

The shared `Setup(contactTexts)` takes the built result only, not a fixture, which matches the accounting extension. The four-displayer factory needed to be reachable from the feature test without a second copy. Calls from the feature test must now be qualified with `ContactTextsBuilderMockExtensions.`.

### What warrants review

Read the four `ReturnsEntryWhere...IsFromContactTextsBuilder` tests in `UpcomingBirthdaysFeature/ExecuteAsyncTests.cs` and confirm each asserts one displayer. Check that `CreateContactTexts` in `ContactTextsBuilderMockExtensions.cs` gives each unspecified displayer its own mock, so `SameAs` assertions cannot match by accident.

### Future work

Run the full `Category=UnitTest` suite once more before the next PRD slice. The BFF HTTP mapping from the contacts PRD still needs to read `ContactResponse.Texts` and the upcoming birthday displayers.

## Step 4: Align contact naming with the accounting texts

**Author:** main

### Prompt Context

**Verbatim prompt:** "Lets rename [BirthdayAge](git:/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/DynamicText/IContactTexts.cs?%7B%22path%22%3A%22%2Fhome%2Fos%2Fosdevgrp%2FOSDevGrp.OSIntranet.Applications%2FOSDevGrp.OSIntranet.Bff.DomainServices.Interfaces%2FLogic%2FDynamicText%2FIContactTexts.cs%22%2C%22ref%22%3A%22%22%7D#L7) to Age and [UpcomingBirthdayAge](git:/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/DynamicText/IContactTexts.cs?%7B%22path%22%3A%22%2Fhome%2Fos%2Fosdevgrp%2FOSDevGrp.OSIntranet.Applications%2FOSDevGrp.OSIntranet.Bff.DomainServices.Interfaces%2FLogic%2FDynamicText%2FIContactTexts.cs%22%2C%22ref%22%3A%22%22%7D#L11) to UpcomingAge both in [IContactTexts](git:/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/DynamicText/IContactTexts.cs?%7B%22path%22%3A%22%2Fhome%2Fos%2Fosdevgrp%2FOSDevGrp.OSIntranet.Applications%2FOSDevGrp.OSIntranet.Bff.DomainServices.Interfaces%2FLogic%2FDynamicText%2FIContactTexts.cs%22%2C%22ref%22%3A%22%22%7D#L3) and [UpcomingBirthdayEntry](git:/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdayEntry.cs?%7B%22path%22%3A%22%2Fhome%2Fos%2Fosdevgrp%2FOSDevGrp.OSIntranet.Applications%2FOSDevGrp.OSIntranet.Bff.DomainServices%2FFeatures%2FQueries%2FContact%2FUpcomingBirthdays%2FUpcomingBirthdayEntry.cs%22%2C%22ref%22%3A%22%22%7D#L6)"
**Interpretation:** Rename the contact texts properties `BirthdayAge` and `UpcomingBirthdayAge` to `Age` and `UpcomingAge`, and align the contact response's builder output with the accounting `DynamicTexts` name.
**Inferred intent:** Make the contact dynamic-texts API read like the accounting one, so the naming is consistent across the BFF DomainServices layer.

### What I did
In `IContactTexts.cs` and `ContactTexts.cs`, `BirthdayAge` became `Age` and `UpcomingBirthdayAge` became `UpcomingAge`. The same rename applied to `UpcomingBirthdayEntry.cs`, the contact texts builder mock helper, and the affected tests. `ContactResponse.Texts` became `DynamicTexts` in `ContactResponse.cs`, following `AccountingIdentificationResponseBase.cs:25`. Test method names were renamed to match the new property names: 12 in `BuildAsyncTests.cs`, `UpcomingBirthdaysFeature/ExecuteAsyncTests.cs` and `UpcomingBirthdayEntry/ConstructorTests.cs`. The `ContactFeature` test that checks the response now reads `ExecuteAsync_WhenCalled_ReturnsContactResponseWhereDynamicTextsIsFromContactTextsBuilder`.

### Why
The accounting texts already use `DynamicTexts` for builder output and short property names for the displayers. Matching them keeps the contact area predictable for readers and reviewers.

### What worked
The renames were mechanical, and the compiler caught every type-level mismatch. A grep for `BirthdayAge` over the test project returns no matches now. The contact-filtered `Category=UnitTest` run passed 208 of 208. The full `Category=UnitTest` run for `OSDevGrp.OSIntranet.Bff.DomainServices.Tests` passed 2355 of 2355.

### What didn't work
After renaming the helper parameters in `ConstructorTests.cs`, one `[TestCase]` method signature still used `hasBirthdayAge` and `hasUpcomingBirthdayAge`. The helper call and the method parameters disagreed, and the build failed until I renamed that signature. A grep for the old names found it before the test run.

### What I learned
The `edit` tool needs the exact current text. Test method names and parameter names are easy to miss in a rename, so grep the whole test project for the old identifier after each rename, not only the production code.

### What was tricky
`ContactResponse.DynamicTexts` is only referenced by `ContactFeature`, so the rename stayed local. The `Texts` name still appears in this file's Step 3 "Future work" note. That note predates this step and is left as written, since the diary records history. The current name is `DynamicTexts`.

### What warrants review
Check `UpcomingBirthdayEntry.cs` lines 16 and 18. The exception messages still say "birthday age texts are missing" and "upcoming birthday age texts are missing". They describe the content correctly but do not use the new property names. Also confirm `ContactTextsBuilderMockExtensions.cs` gives each unspecified displayer its own mock.

### Future work
The BFF HTTP mapping in the next PRD slice should read `ContactResponse.DynamicTexts`, not `ContactResponse.Texts`. Decide whether the exception messages should also use the new property names.

## Step 5: Close the acceptance-criteria gaps and verify the full solution

**Author:** main

### Prompt Context

**Verbatim prompt:** Did you finish up this iteration
**Interpretation:** Check the PRD's acceptance criteria against the code and tests, then report what is still missing.
**Inferred intent:** Confirm the contact dynamic-texts slice is complete and verified against its PRD before it is reviewed or committed.

### What I did
I compared the PRD acceptance criteria in `/tasks/2026-12-14-contact-dynamic-texts/PRD.md` with the current code. I ran `dotnet build OSDevGrp.OSIntranet.Applications.sln`, which succeeded with 0 errors and 22 warnings. I then checked the ContactFeature tests against AC8. That criterion requires the three birthday static-text keys in `StaticTexts` even when a contact has no birthday data. The existing key test used an AutoFixture contact, which always has birthdays, so nothing covered the missing-data case. I added `ExecuteAsync_WhenContactHasNoBirthdays_ReturnsContactResponseWhereStaticTextsContainsBirthdayStaticTextKey` with three `TestCase` rows for `DateOfBirth`, `Age`, and `UpcomingBirthday`. It is in `/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/Contact/ContactFeature/ExecuteAsyncTests.cs`. It builds the contact with `_fixture!.CreateContactModel()`, which leaves both birthdays null.

### Why
The user asked whether the iteration was finished. The earlier unit runs and renames did not cover AC8 or AC9, so I checked the PRD directly instead of assuming completion.

### What worked
The new test was added beside the existing key test with the same structure, so it needed no new helper. The contact-filtered run `dotnet test OSDevGrp.OSIntranet.Bff.DomainServices.Tests/OSDevGrp.OSIntranet.Bff.DomainServices.Tests.csproj --filter "FullyQualifiedName~Contact&Category=UnitTest"` passed 211 of 211, which is 208 plus the three new cases.

### What didn't work
Nothing failed in this step. The gap was a missing test, not a broken behavior: the code already added the three keys for contacts without birthdays, and the original test simply never exercised that path.

### What I learned
A `Fixture.Create<ContactModel>()` call populates the optional birthdays, so a parameterized key test using it does not prove a missing-data path. Missing-data cases need an explicit null-birthday model, such as `CreateContactModel()` with no arguments.

### What was tricky
The PRD still uses the old names `BirthdayAge` and `UpcomingBirthdayAge` in AC1. The code and the user's rename use `Age` and `UpcomingAge`. The PRD is now out of date for that wording. The exception messages in `UpcomingBirthdayEntry.cs` also still say "birthday age texts".

### What warrants review
Check the new ContactFeature test in `ExecuteAsyncTests.cs` for the null-birthday path. Confirm the PRD wording for `Age` and `UpcomingAge` matches the implementation. Run `dotnet build OSDevGrp.OSIntranet.Applications.sln` and the contact-filtered test command from AC9 again.

### Future work
Update AC1 in the PRD to use `Age` and `UpcomingAge`, if the user agrees. Decide whether the `UpcomingBirthdayEntry` exception messages should use the new property names. Run the full `Category=UnitTest` suite before committing.

## Step 6: Closing PRD naming and real age template

**Author:** main

### Prompt Context

**Verbatim prompt:** 1. Lets rename, 2. accepted
**Interpretation:** Rename the two `UpcomingBirthdayEntry` exception messages that still said "birthday age texts", and add a test against the real Danish `AgeAndYears` template, as the earlier open question offered.
**Inferred intent:** Finish the last open items of the contact dynamic-texts slice so the PRD's AC8 and the naming are fully met before review.

### What I did
In `/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/UpcomingBirthdays/UpcomingBirthdayEntry.cs`, the messages for `Age` and `UpcomingAge` now read "The age texts are missing." and "The upcoming age texts are missing.". The birthday-specific messages stay as they were. In `/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Logic/DynamicText/ContactTextsBuilder/BuildAsyncTests.cs`, the `AgeAndYears` branch of the `SetUp` mock no longer hardcodes `"{0} år"`. It delegates to a real `DomainServices.Logic.StaticText.StaticTextProvider`, so the existing `"42 år"` and `"43 år"` assertions check the template in `/OSDevGrp.OSIntranet.Bff.DomainServices/Logic/StaticText/StaticTextProvider.cs`. I rebuilt the solution and reran the contact-filtered tests.

### Why
AC8 asks the builder tests to exercise the parameterized Danish `AgeAndYears` template so that missing or swapped arguments fail. The hardcoded mock string only tested the test's own copy of the template. The exception messages were the last place still using the old "birthday age" naming.

### What worked
The real provider is reachable from the builder tests without new plumbing, because the existing `DomainServices.Logic` namespace is already used there. The solution build reported 0 errors, and the contact-filtered run passed 211 of 211.

### What didn't work
Nothing failed in this step. The build and the contact-filtered tests passed on the first run after the edits.

### What I learned
`StaticTextProvider` is internal and stateless, so a test can construct it directly. Its `GetStaticTextAsync` applies `string.Format` with the supplied arguments, so a missing argument throws `FormatException` at the real call site.

### What was tricky
The test file already has a namespace called `...Tests.Logic.StaticText.StaticTextProvider`, which clashes with the class name. I used the fully qualified `DomainServices.Logic.StaticText.StaticTextProvider`, the same way the file already refers to `DomainServices.Logic.DynamicText.ContactTextsBuilder`.

### What warrants review
Check the `SetUp` in `BuildAsyncTests.cs` so the real provider is used only for `AgeAndYears`, and the other labels still return their key names. Check the two messages in `UpcomingBirthdayEntry.cs`. Rerun `dotnet test ... --filter "FullyQualifiedName~Contact&Category=UnitTest"` on `Bff.DomainServices.Tests`.

### Future work
Run the full `Category=UnitTest` suite before committing. The last full run was before these two edits. The PRD at `/tasks/2026-12-14-contact-dynamic-texts/PRD.md` is already aligned with the code, so no PRD change is needed. The next PRD in `/tasks/2026-12-11-expose-bff-contacts/PRD.md` has not been started.
