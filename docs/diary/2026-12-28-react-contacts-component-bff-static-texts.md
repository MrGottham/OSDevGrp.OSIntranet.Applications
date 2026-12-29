# Diary: React Contacts component, BFF static text keys

Iteration 1 of `tasks/2026-12-28-react-contacts-component/PRD.md`. The goal for this slice is the BFF side of the PRD: add the `CreateNewContact` and `Filter` static text keys, expose them in the responses the PRD names, and cover them with tests. The React work (service, page, filter lifecycle, dropdown) is deferred to later iterations, so this slice keeps `main` green without any frontend change.

## Step 1: Add CreateNewContact and Filter static text keys to BFF

**Author:** main

### Prompt Context

**Verbatim prompt:** Go implement
**Interpretation:** Implement the approved plan for the BFF static text slice (PRD acceptance criteria 8, 10 and 11), and split the already-agreed typo rename into its own commit.
**Inferred intent:** Get the BFF keys and tests merged in a reviewable state, with the unrelated `SecurityConext` rename kept out of the feature diff.

### What I did

I appended `CreateNewContact` and `Filter` to the end of `StaticTextKey` in `/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/StaticText/StaticTextKey.cs`. Appending keeps the existing integer values stable. In `/OSDevGrp.OSIntranet.Bff.DomainServices/Logic/StaticText/StaticTextProvider.cs` I added the Danish translation `Tilføj kontakt` for `CreateNewContact` and `Filter` for `Filter`, both without format arguments.

In `/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/Contacts/ContactsFeature.cs` I overrode `GetStaticTextSpecifications` so the contacts response includes both keys, including when the list is empty. `Filter` is added only here. In `/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Home/Index/IndexFeature.cs` I added `CreateNewContact` inside the authenticated branch, after the early return for anonymous users.

Tests: two new rows in `GetStaticTextAsync_WhenCalledWithSpecificStaticTextKey_ReturnsExpectedStaticText` in `/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Logic/StaticText/StaticTextProvider/GetStaticTextAsyncTests.cs`. In `/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Contact/Contacts/ContactsFeature/ExecuteAsyncTests.cs` the key test is parameterized by key and contact count (0 and 3), so each key is checked for an empty and a non-empty list. In `/OSDevGrp.OSIntranet.Bff.DomainServices.Tests/Features/Queries/Home/Index/IndexFeature/ExecuteAsyncTests.cs` I added `CreateNewContact` to the authenticated presence test and a test that it is absent for anonymous users.

Separately, I renamed the 13 `SecurityConext` test method names to `SecurityContext` across five test files. That is a typo fix with no behavior change, so it is its own commit.

### Why

The PRD makes the BFF responses the contract the React side will rely on, so each key has to be proven present where it is required and absent where it is not. Putting the typo fix in its own commit keeps the feature diff reviewable.

### What worked

Mirroring the existing `CreateNewAccounting` and `Contacts` entries meant the change followed established patterns with no new abstractions. Overriding `GetStaticTextSpecifications` in `ContactsFeature` only, rather than in the shared `ExternalContactProviderFeatureBase`, kept the key from leaking into `UpcomingBirthdays`.

The parameterized contacts test covers both the empty and non-empty list paths with one test method, so each test asserts one thing, which matches the repository's test pattern.

### What didn't work

My first version of the contacts test checked all keys in one method, and the user rejected it because it broke the one-thing-per-test pattern. I replaced it with the parameterized version.

My first edit also re-added a duplicate `CreateNewAccounting` row in the index test. The user caught it in review, and I removed it.

The rename and feature changes ended up in the same hunk of the index test file, so `git add -p` could not split them. I worked around this by building a rename-only blob with `git show HEAD:<path> | sed 's/SecurityConext/SecurityContext/g' | git hash-object -w --stdin` and staging it with `git update-index --cacheinfo 100644,<sha>,<path>`. The staged diff then showed only the 13 renames.

A mutation check on the index feature also surfaced a misleading result. When I briefly made `IndexFeature` add `CreateNewContact` for anonymous users, the new anonymous test failed as intended, but 22 tests failed in total. The cause was that the key was added a second time, which threw a duplicate-key error. I reverted the mutation before committing, and the index tests returned to 38/38.

### What I learned

`PageFeatureBase` looks up every key listed in `GetStaticTextSpecifications` regardless of list contents. That means an empty contacts list still needs the keys in its response, so testing only the non-empty case would miss a real regression. This is why the contacts test is parameterized over the count.

Because `Filter` is only meaningful on the Contacts page, the PRD's wording needed to be precise. Once the user confirmed that `IndexFeature` should not carry `Filter`, the PRD (AC 11) was updated to stop requiring an omission test for it.

### What was tricky

The rename and feature changes shared hunks in one test file, which made a clean split impossible with interactive staging. The blob-level staging workaround is correct, but it is easy to get wrong, so verifying the staged diff with `git diff --cached --stat` before committing was essential.

The `SecurityConext` rename touched five test files, so the grep to confirm no occurrences remained was an important check.

### What warrants review

Review the translations in `/OSDevGrp.OSIntranet.Bff.DomainServices/Logic/StaticText/StaticTextProvider.cs` (`Tilføj kontakt` and `Filter`) and the placement of the new keys at the end of the enum in `/OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces/Logic/StaticText/StaticTextKey.cs`.

Check that `IndexFeature.cs` adds `CreateNewContact` only after the anonymous early return, and that `ContactsFeature.cs` is the only place `Filter` is added.

To validate, run `dotnet test OSDevGrp.OSIntranet.Bff.DomainServices.Tests/OSDevGrp.OSIntranet.Bff.DomainServices.Tests.csproj --filter "Category=UnitTest"`. It passed with 2390 of 2390 tests on this state. The rename-only commit `f85d1fa2` was verified by its staged diff, not by a separate build.

### Future work

The React side is deferred to later iterations: `ContactService` and its registration, the `Contacts` page and its card deck, the create-contact toolbar and `/contacts/add` route, the Contacts dropdown entry, the filter section with its debounce lifecycle, and moving the detail route to `contacts/details/:externalIdentifier`. Those depend on these keys being present in the BFF responses.

The React verification steps (`npm run lint`, `npm run build`) and the manual test scenarios in the PRD still need to run once the frontend changes exist.

Whether to keep a test asserting `Filter` is absent from `UpcomingBirthdays` was decided: it is out of scope in the PRD, so no test is added.
