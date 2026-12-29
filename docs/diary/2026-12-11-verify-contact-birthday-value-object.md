# Diary: Verify contact birthday value object

Follow-up verification for the contact birthday value object work in [2026-12-11-contact-birthday-value-object.md](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/docs/diary/2026-12-11-contact-birthday-value-object.md). This entry covers the full unit-test rerun and a check of the Web API birthday model, which is the contract the work had to preserve.

## Step 1: Rerun Mvc and BusinessLogic unit tests on a fresh build

**Author:** main

### Prompt Context

**Verbatim prompt:** Try run the Mvc.Tests and BusinessLogic tests once more
**Interpretation:** Rerun the two test projects that failed in the first full run (30 in Mvc, 22 in BusinessLogic) against current source, now that the focused reruns had passed.
**Inferred intent:** Find out whether those earlier failures are gone, or whether they are real and tied to this change.

### What I did

- Rebuilt the solution with `dotnet build OSDevGrp.OSIntranet.Applications.sln`. It succeeded with 0 errors.
- Ran the full unit suites with `--no-build --filter "Category=UnitTest"` for [OSDevGrp.OSIntranet.Mvc.Tests.csproj](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Mvc.Tests/OSDevGrp.OSIntranet.Mvc.Tests.csproj) and [OSDevGrp.OSIntranet.BusinessLogic.Tests.csproj](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.BusinessLogic.Tests/OSDevGrp.OSIntranet.BusinessLogic.Tests.csproj), run in the background.
- Read the `BirthdayModel` in [BirthdayModel.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi/Models/Contacts/BirthdayModel.cs) and traced its uses.

### Why

The first full run had 52 failures that were never investigated. Focused reruns had passed, but a full rerun was the only way to confirm the failures were gone. The `BirthdayModel` check ties back to the open question from the first entry: the JSON contract is supposed to be unchanged.

### What worked

- Mvc.Tests: 3121 passed, 0 failed (3 m 46 s).
- BusinessLogic.Tests: 6533 passed, 0 failed (17 m 55 s).
- The rebuild matched current source, so the earlier 30 and 22 failures were from a stale build, not from the change.
- `BirthdayModel.cs` is not in `git status`, and [WebApiClient.generated.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi.ClientApi/WebApiClient.generated.cs) shows no diff. The post-build regeneration left the client unchanged.

### What didn't work

- Nothing failed in this run. The first attempt was run with `read_bash` and a delay of 900 seconds, which the tool rejected (`Invalid delay: 900. Please supply a valid delay between 0 and 600 seconds.`). I used 600 seconds instead.

### What I learned

- The `BirthdayModel` in the Web API is `DateOnly Birthday` plus `ushort Age`, which I did not change. The generated client shows `BirthdayModel(int age, DateTimeOffset birthday)`. That is a difference that already exists in the committed code. It is not caused by this work.
- `ContactModel.Birthday` in the Web API is still `DateTime?`, mapped at midnight from `Birthday.Date`. Keeping that type is what keeps the JSON the same, apart from the Graph time-component question below.

### What was tricky

- The Mvc and BusinessLogic suites are slow. Mvc took about 4 minutes and BusinessLogic about 18. Running both with `--no-build` in one background command kept the wait manageable.

### What warrants review

- [BirthdayModel.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.WebApi/Models/Contacts/BirthdayModel.cs): unchanged. Its `DateOnly` shape is the Web API contract, so it should be reviewed against the client if the contract changes.
- The Graph read path still normalizes a birthday to midnight. The date is unchanged, but the time component can differ from before, and that has not been checked against a real Graph response.

### Future work

- Decide whether the Graph midnight normalization needs a test or an explicit note.
- Decide whether the generated client's `DateTimeOffset` birthday mismatch with the Web API's `DateOnly` should be addressed in Option 2 of the PRD.
