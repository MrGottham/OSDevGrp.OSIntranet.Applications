# Diary: Verifying the missing-Microsoft-token regression tests

Verification pass for the contact-feature missing-token tests added earlier today. The earlier diary (`2026-12-21-contacts-missing-microsoft-token-test.md`) left a mutation check and a full unit run as future work. This entry records those runs.

## Step 1: Mutation check and full unit suite

**Author:** main

### Prompt Context

**Verbatim prompt:** The user explicitly invoked the "/diary" skill. Follow its instructions now.
**Interpretation:** Record the verification work done since the last diary entry in a diary file.
**Inferred intent:** Leave a traceable record that the missing-token regression tests were checked against a broken implementation and that the full unit suite passes. This follows the user's earlier "yes" to run those checks.

### What I did
Temporarily removed the Microsoft-token condition from `VerifyPermissionAsync` in `/OSDevGrp.OSIntranet.Bff.DomainServices/Features/Queries/Contact/ExternalContactProviderFeatureBase.cs`, so the return expression no longer calls `HasMicrosoftToken`. Ran the focused filter, then restored the original line. Git reports the file as identical to its committed state.

Mutation run:
`dotnet test OSDevGrp.OSIntranet.Bff.DomainServices.Tests/OSDevGrp.OSIntranet.Bff.DomainServices.Tests.csproj --filter "FullyQualifiedName~VerifyPermissionAsync&Category=UnitTest"`
Result: Failed 5, Passed 310, Total 315.

Failures:
- `VerifyPermissionAsync_WhenUserHasNoMicrosoftToken_ReturnsFalse`, one in each of the three new per-feature test files.
- `VerifyPermissionAsync_WhenCalled_AssertHasMicrosoftTokenWasCalledOnPermissionCheckerWithAccessTokenFromGivenSecurityContext` in the base-class tests.
- `VerifyPermissionAsync_WhenCalled_ReturnsExpectedValue(True,True,False,False)` in the base-class tests.

Full unit suite after restoring the source:
`dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"`
Result: all nine test projects passed with zero failures. Bff.DomainServices.Tests had 2,363 passing tests, Mvc.Tests 3,121, WebApi.Tests 1,382, Domain.Tests 2,643, BusinessLogic.Tests 6,533, Core.Tests 776, Repositories.Tests 334, ServiceGateways.Tests 293, and Bff.WebApi.Tests 852.

### Why
A regression test only counts if it fails when the behavior it guards is removed. The mutation run is the evidence for that. The full suite confirms the change doesn't break anything else in the solution.

### What worked
- The mutation hit exactly the three new per-feature tests plus the base-class tests for the same condition. No unrelated tests were affected.
- The restore was a single edit back to the original line. The file is clean against HEAD afterwards.
- The full suite ran to completion with no failures.

### What didn't work
Right after restoring the source file, `git status --short` still showed ` M` on `ExternalContactProviderFeatureBase.cs`. Running `git diff` on that file printed nothing, and `git diff --quiet` exited 0. A second `git status` showed the file clean. The earlier ` M` was a stale status from before the restore was reflected, not a real leftover edit. No command or error text was captured for it beyond that.

### What I learned
- `PermissionCheckerMockExtensions.Setup` defaults `hasMicrosoftToken` to a random bool when it isn't passed. The new tests pass it explicitly, so they don't depend on that random value.
- The `Mvc.Tests` project took about 4 minutes, `Domain.Tests` about 13.5 minutes, and `BusinessLogic.Tests` about 15.8 minutes. The full run needs a long wait, so use a background or long-wait command for it.

### What was tricky
- The mutation check edits a production file. It's easy to leave a stray edit, so the restore has to be confirmed against git afterwards, not assumed from the edit result.
- The `dotnet test` output for the full suite only shows per-project summary lines when the run finishes. The first long wait returned no output at all.

### What warrants review
- Confirm the mutation only ever touched the `return` expression in `ExternalContactProviderFeatureBase.cs`, and that `git diff` on that file is empty.
- Check that `Bff.DomainServices.Tests/Features/Queries/Contact/{Contact/ContactFeature,Contacts/ContactsFeature,UpcomingBirthdays/UpcomingBirthdaysFeature}/VerifyPermissionAsyncTests.cs` are the only new test files for this change.
- The earlier diary entry's "Future work" still lists the mutation check and full suite as not run. Those are now done, and this entry records them. The earlier entry was left unchanged.

### Future work
- Commit the staged changes: the three test files, the earlier closeout diary, and the missing-token diary. Nothing has been committed yet.
- `TODO.md` still describes the BFF contacts 404 mapping as opt-in, which is stale against the PRD. It is outside this change and was not touched.
