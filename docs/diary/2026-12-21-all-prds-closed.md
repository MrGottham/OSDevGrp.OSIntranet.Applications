# Diary: Close all PRDs

This entry records that every PRD under `tasks/` is done and closed. The diaries are the completion record, because the PRDs have no status field. Each PRD links to the closeout or verification entries that show its acceptance criteria were met.

## Step 1: Record the closed state of each PRD

**Author:** main

### Prompt Context

**Verbatim prompt:** Then make sure we have a diary telling all PRD's are done and closed
**Interpretation:** Record one diary entry that states all six PRDs are done and closed, with the evidence for each.
**Inferred intent:** Leave one place a reader can check to confirm that no PRD is still open.

### What I did

Reviewed the closeout and verification diaries for each PRD and recorded the state below. No code, test, or PRD text changed.

| PRD | Closed by |
| --- | --- |
| [2026-11-27-simplify-accounting-letter-head-retrieval](../../tasks/2026-11-27-simplify-accounting-letter-head-retrieval/PRD.md) | [2026-12-21-simplify-accounting-letter-head-closeout.md](./2026-12-21-simplify-accounting-letter-head-closeout.md) |
| [2026-12-01-contacts-user-info](../../tasks/2026-12-01-contacts-user-info/PRD.md) | [2026-12-21-contacts-user-info-closeout.md](./2026-12-21-contacts-user-info-closeout.md) |
| [2026-12-11-contact-birthday-value-object](../../tasks/2026-12-11-contact-birthday-value-object/PRD.md) | [2026-12-11-contact-birthday-prd-closeout.md](./2026-12-11-contact-birthday-prd-closeout.md) and [2026-12-21-contact-birthday-mapping-tests.md](./2026-12-21-contact-birthday-mapping-tests.md) |
| [2026-12-11-expose-bff-contacts](../../tasks/2026-12-11-expose-bff-contacts/PRD.md) | [2026-12-21-expose-bff-contacts-closeout.md](./2026-12-21-expose-bff-contacts-closeout.md), [2026-12-21-openapi-error-declaration-closeout.md](./2026-12-21-openapi-error-declaration-closeout.md), and [2026-12-21-expose-bff-contacts-route-verification-decision.md](./2026-12-21-expose-bff-contacts-route-verification-decision.md) |
| [2026-12-14-contact-dynamic-texts](../../tasks/2026-12-14-contact-dynamic-texts/PRD.md) | [2026-12-21-contact-dynamic-texts-closeout.md](./2026-12-21-contact-dynamic-texts-closeout.md) |
| [2026-12-14-handle-upstream-forbidden](../../tasks/2026-12-14-handle-upstream-forbidden/PRD.md) | [2026-12-21-handle-upstream-forbidden-closeout.md](./2026-12-21-handle-upstream-forbidden-closeout.md) |

### Why

The PRDs have no status field, so a reader can only confirm completion from the diaries. One entry that lists every PRD and its closeout avoids checking six folders.

### What worked

- Each PRD has a closeout or verification entry that maps its acceptance criteria to committed code or a recorded check.
- The 2026-12-21 closeouts ran the full `Category=UnitTest` suite, and all nine test projects passed.

### What was tricky

- Some PRDs have closure split across several diaries. The birthday value-object PRD's first closeout deferred automated tests, and [2026-12-21-contact-birthday-mapping-tests.md](./2026-12-21-contact-birthday-mapping-tests.md) closed those gaps.

### Accepted gaps (closed by decision, not by code)

These are not open work in any PRD. Each was a deliberate decision recorded in a diary:

- **Route-level and host-level tests for the contact endpoints.** Manual verification was accepted, and no automated HTTP test host is planned ([route-verification decision](./2026-12-21-expose-bff-contacts-route-verification-decision.md)).
- **Upstream contact 404 OpenAPI regression test.** The upstream gap was accepted, and no test was added ([openapi-error-declaration-closeout](./2026-12-21-openapi-error-declaration-closeout.md)).
- **Live Microsoft Graph and MySQL round-trip tests.** These are integration-only and were replaced by offline mapping tests plus manual verification ([contact-birthday PRD closeout](./2026-12-11-contact-birthday-prd-closeout.md)).

### What warrants review

- [TODO.md](../../TODO.md) still describes the contacts 404 mapping as opt-in. That wording is stale. It was left for a separate change in [2026-12-21-handle-upstream-forbidden-closeout.md](./2026-12-21-handle-upstream-forbidden-closeout.md), and it does not reopen any PRD.
- The React contacts view has no PRD. It is out of scope for every PRD listed here. Start it with `/clarify-prd` when it is needed.

### Future work

- Fix the stale TODO.md wording in a separate change.
- Write a new PRD for the React contacts view when it is prioritized.
