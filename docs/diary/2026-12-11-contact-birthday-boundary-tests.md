# Diary: Contact birthday boundary tests

Follow-on to the contact birthday value object task (`/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/tasks/2026-12-11-contact-birthday-value-object/PRD.md`). The earlier diaries cover the domain and nested Web API contract. This entry covers the next slice, the boundary mapping tests for Repositories persistence, the Microsoft Graph converter, and MVC, which the PRD's acceptance criteria 3 and 4 still need.

## Step 1: Verify the "Implemented" claim for the boundary mapping tests

**Author:** main

### Prompt Context

**Verbatim prompt:** Implemented
**Interpretation:** The user believes the Option 1 boundary mapping tests (Repositories persistence and Graph, plus MVC converter) are already implemented, and wants that recorded.
**Inferred intent:** Confirm the state of the work before it is logged or closed out, so the diary does not claim tests that do not exist.

### What I did

- Ran `git status --short` and `git diff --stat HEAD` in `/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications`. Both were empty. There were no staged, unstaged, or untracked changes.
- Ran `git log` on branch `contacts-into-react`. HEAD is `b78d10e0 Nest contact birthday in Web API contract`, with no commits after it. The three birthday commits are `38ffdf95`, `f7b7d9f0`, and `b78d10e0`.
- Searched `OSDevGrp.OSIntranet.Repositories.Tests` and `OSDevGrp.OSIntranet.Mvc.Tests` for `Birthday`. The only hits were `UpdateContactAsyncTests.cs` in Repositories and the upcoming-birthday tests in Mvc (`HomeController/UpcomingBirthdaysTests.cs`, `HomeController/IndexTests.cs`). None of them is a new persistence, Graph, or `ContactViewModelConverter` birthday test.
- Did not build or run any tests, and did not edit any production or test code.

### Why

Logging a step as implemented without checking the tree would have recorded work that is not in the repository. The check was cheap and decided what to write.

### What worked

- The git checks were conclusive. They showed a clean tree and no commits after the last birthday commit, so there is nothing to review or validate in this checkout.

### What didn't work

- Nothing failed mechanically. The claim did not match the repository. The Option 1 tests are not present in this checkout. Nothing was found on the branch, in the working tree, or in the test folders. The evidence checked was `git status`, `git log`, and the grep results above.

### What I learned

- The PRD's acceptance criteria 3 and 4 for the boundary mappings remain open. The earlier diary's "Future work" lists the same gap: no Repositories DB or Graph conversion tests, and no MVC `Birthday` map tests.
- `Repositories.Tests/Converters` exists, but no test there covers the birthday mapping.

### What was tricky

- The user's "Implemented" is ambiguous. It could mean the work is done on another machine or branch, or that it refers to a different step. The repository alone cannot settle it, so this entry records the observed state only.

### What warrants review

- Whether the Option 1 changes exist anywhere other than this checkout. If they do, they need to be reviewed and run against the focused suites before any step is recorded as done.
- The Graph read path still normalizes a birthday to midnight with `DateOnly.FromDateTime`, as the earlier diary noted. A boundary test would pin the current behavior.

### Future work

- Implement the Option 1 boundary mapping tests once the user confirms, or review them if they exist on another branch:
  - `ContactSupplementModel.ApplyContactSupplement` keeps the same date and nulls (Repositories).
  - `MicrosoftGraphModelConverter` sends the birthday at noon, and the inbound `ContactModel` keeps the calendar date and null on round-trip (Repositories).
  - `ContactViewModelConverter` maps a recorded and a missing birth date in both directions (MVC).
- Resolve the settable-birthday wording. The PRD says `IContact.Birthday` is "settable `IBirthday? Birthday`", but the code has a get-only `Birthday` plus `SetBirthday(DateTime?)`.
