# Diary: Refine the upstream 403 PRD

This session clarified how the BFF should preserve an upstream permission denial without exposing upstream error details.

## Step 1: Refine the PRD against the current checkout

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets refine [PRD.md](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/tasks/2026-12-14-handle-upstream-forbidden/PRD.md)

**Interpretation:** Refine the existing requirements against the current code without implementing the fix.

**Inferred intent:** Make the 403 behavior and its verification precise enough to implement independently of the BFF contact endpoints.

### What I did

I traced the shared gateway exception conversion, the BFF ProblemDetails factory and error filter, and the upstream contact routes and generated client. I updated `/tasks/2026-12-14-handle-upstream-forbidden/PRD.md` to name all three conversion overloads, specify the exact response and what it must not expose, and distinguish upstream contract verification from the BFF contact OpenAPI follow-up. No application code changed.

### Why

The generated client already preserves HTTP 403. The shared BFF gateway conversion is where the status is lost, so neither a new upstream contract nor a BFF contact controller is necessary to fix it.

### What worked

The existing 404 mapping gave the PRD a concrete precedent for the new exception and its response. `git --no-pager diff --check -- tasks/2026-12-14-handle-upstream-forbidden/PRD.md` passed. No runtime tests were run for this documentation-only change.

### What didn't work

The semantic search returned no results, so I used direct source reads and targeted searches. The diary filename check, `test ! -e docs/diary/2026-12-14-handle-upstream-forbidden.md`, exited with status 1 and no output because the original diary already exists. This session uses a distinct filename and leaves the original intact.

### What I learned

The generated client has separate operations for the two contact list routes, even though the contact gateway calls only one of them. Both routes still need upstream contract verification. The existing gateway tests explicitly treat 403 as unsupported, so those cases need to change while coverage for other unsupported statuses stays in place.

### What was tricky

An upstream authorization decision can return 403 before the action runs. A contact action that does run can instead return 401 for a missing or invalid Microsoft token. The BFF must translate the actual status it receives rather than infer the reason from token state.

### What warrants review

Check that the planned response uses the encoded BFF request URL as `instance` and exposes no upstream payload, and that the contact OpenAPI requirement does not block the shared mapping.

### Future work

Implement and test the shared 403 mapping. Verify the gateway-originated ProblemDetails response in the BFF OpenAPI document when the contact routes are delivered.
