# Diary: Typo-tolerant contact search, wiring (iteration C)

The [PRD](../../tasks/2026-12-23-fuzzy-contact-matching/PRD.md) is split into slices. Iteration A added the shared, unwired matcher core. This iteration wires it into `Contact.IsMatch`, removes the regex, and adds the tests that cover the new behavior across the Domain, BusinessLogic, MVC, and WebApi layers.

## Step 1: Wire ContactMatcher into Contact.IsMatch

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets go implement
**Interpretation:** Implement the agreed plan for iteration C: wire the matcher, rewrite the domain tests, add handler tests, verify callers, and run the full suite once at the end.
**Inferred intent:** Replace the regex-based matching so the typo tolerance from the PRD reaches the contact search, without leaving the matcher core unused.

Follow-up prompt: "**Test churn in step 2**: accepted. **Build time**: accepted. Update the plan"

### What I did

I removed the regex and `System.Text.RegularExpressions` from [Contact.cs](/OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs). `MatchingName` now returns false when the query is null or the `Name` flag is disabled. It reads `Name.DisplayName` once and calls `ContactMatcher.IsNameMatch`. `MatchingMailAddress` and the phone methods call `ContactMatcher.IsEmailMatch` and `ContactMatcher.IsPhoneMatch`. The private `MatchingValue` helper was deleted.

I rewrote [IsMatchTests.cs](/OSDevGrp.OSIntranet.Domain.Tests/Contacts/Contact/IsMatchTests.cs). The old 514-line file was almost entirely regex-era: random AutoFixture strings and `Substring(1)` partial matches. Patching it would have been harder than replacing it. The new file uses explicit values and covers the null, empty, and whitespace guards, the DisplayName gating, name, mail, and phone cases, and null fields.

In [QueryAsyncTests.cs](/OSDevGrp.OSIntranet.BusinessLogic.Tests/Contacts/QueryHandlers/GetMatchingContactCollectionQueryHandler/QueryAsyncTests.cs), I added two tests with real `Contact` instances. One checks that a non-matching contact is excluded from the supplement call. The other checks that a typo'd name ("Andrs" against "Anders Jensen") is passed through.

### Why

`IsMatch` runs before supplements are applied in the query handler, so the wiring has to be correct at the domain level. Real `Contact` instances in the handler tests show the behavior end to end, rather than relying on mocks of the matcher.

### What worked

- The filtered `Contact.IsMatchTests` and `ContactMatcher` tests passed 70/70 after one fixture fix.
- The query handler tests passed 12/12.
- Caller regressions passed: MVC contact tests 403/403, and WebApi contact tests 90/90.
- The full solution build finished with 0 warnings and 0 errors.
- The full Domain unit suite passed 2676/2676 in about 10 minutes.

### What didn't work

- My first `mail` fixture used `anders@example.com`. It legitimately matches `Anders` under the MailAddress option, so the test failed for the wrong reason. I changed it to `ann@example.com`.
- The second run exposed a quirk: `Contact.HomePhone` is an alias for the `SecondaryPhone` storage, not a separate field. My separate home-phone fixture was wrong, so I removed it and tested the HomePhone flag against the shared storage.
- My first edit to `QueryAsyncTests.cs` omitted `path`, so the run used the unchanged file. I retried with the path, and then the tests passed.
- A single-project WebApi test run failed in the `postbuild` step with "No arguments matching (--solutionDir)". Building one project leaves `SolutionDir` undefined. Passing `-p:SolutionDir=<repo>/` fixed it. This is a build-invocation issue, not caused by the change.

### What I learned

- `Contact.MobilePhone` is an alias for `PrimaryPhone`, and `Contact.HomePhone` is an alias for `SecondaryPhone`. Tests cannot give these fields separate values.
- `Contact.IsMatch` reads `Name.DisplayName` once, which is what the existing `Times.Once` test expects.

### What was tricky

- The old tests asserted on regex behavior such as partial substring matches with random input. The new tests assert the matcher rules instead, so each expected value is explicit and easy to review.

### What warrants review

- [Contact.cs](/OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs): `IsMatch` and the `MatchingName` through `MatchingMobilePhone` methods. Check the null and disabled-flag guards, and that the single `DisplayName` read is kept.
- [IsMatchTests.cs](/OSDevGrp.OSIntranet.Domain.Tests/Contacts/Contact/IsMatchTests.cs): this is a full rewrite, so review the cases rather than the diff.

### Future work

- Iteration C leaves the git index staged and nothing committed. A commit is pending confirmation.

## Step 2: Wrap-up and accepted risks

**Author:** main

### Prompt Context

**Verbatim prompt:** 2, accepted, 3. accepted
**Interpretation:** The user accepted the two open items from the review: integration tests not run, and the generated WebApi client assumption. Both were confirmed as accepted.
**Inferred intent:** Close out the iteration without further verification work.

### What I did

I listed the todos and git state to find any open items. All five todos are done. I asked whether to commit the staged changes, and the answer was no. I left the source files and the diary staged and uncommitted. I then recorded the wrap-up in this diary.

### Why

The user asked for open items before closing the iteration. Recording the accepted risks and the commit decision keeps the next iteration from reopening them.

### What worked

- The todo table and `git status` together gave a complete picture with no extra test runs.
- The `ask_user` form captured the commit decision explicitly.

### What didn't work

Nothing failed in this step.

### What I learned

- The repository's `WebApiClient.generated.cs` is unchanged by the solution build, so the post-build regeneration did not need a manual check.

### What was tricky

- The diary file was earlier described as untracked, but git reports it as staged (`A`). The wrap-up does not change the staging state.

### What warrants review

- The accepted risks are integration tests that need MySQL and external services, which were not run, and the generated WebApi client check, which showed no diff.
- The commit decision: the changes remain staged and uncommitted.

### Future work

- Commit the staged changes when the user asks for it. Include the Co-authored-by trailer.

## Step 3: Full solution test run

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets run all tests just to make sure
**Interpretation:** Run the entire solution test suite without the `Category=UnitTest` filter, including integration tests, to confirm nothing regressed before closing the iteration.
**Inferred intent:** Get a final green signal across every test project, not only the unit subset used during implementation.

### What I did

I ran `dotnet test OSDevGrp.OSIntranet.Applications.sln --no-build` without a filter, in the background, and captured the output in a temporary log. The run used the build from the earlier solution build. No code had changed since then. I read the per-project summaries and then deleted the log.

### Why

The earlier verification used the unit filter and the MVC/WebApi caller subsets. Running everything confirms that integration tests, which need MySQL and external services, still pass or are skipped as expected.

### What worked

- All nine test projects passed with 0 failures: 18,515 passed and 21 skipped in total.
- The Domain suite (2676/2676) and the BusinessLogic suite (6577/6577) were both green in the full run.
- Running in async mode let me check progress without blocking the shell.

### What didn't work

Nothing failed. My first attempt to poll with `read_bash` used a 900-second delay, which is over the 600-second maximum. The tool rejected it, and I retried with 600.

### What I learned

- Unfiltered runs take about 30 minutes across the solution, so the integration projects are the long tail. The Domain and BusinessLogic suites account for most of that time.
- The 21 skipped tests come from existing skips in Mvc, Repositories, and Bff.ServiceGateways. They are not related to this change.

### What was tricky

- The integration tests did not need MySQL or the external services on this machine, so the run passed without extra setup. A machine without those services would see different results, and this run does not cover that case.

### What warrants review

- The per-project counts in the summary above. Skips are the only non-pass results and are pre-existing.
- The `--no-build` flag: the run relies on the earlier build. A clean CI build would confirm the same result.

### Future work

- Run the same unfiltered suite in CI with MySQL and the external services available, so the integration paths are exercised against real infrastructure.
