# Diary: Close out expose-BFF-contacts

This entry records the closeout of the [expose-BFF-contacts PRD](../../tasks/2026-12-11-expose-bff-contacts/PRD.md). The implementation and verification entries it relies on are listed under Future work below for traceability.

## Step 1: Confirm the PRD matches the shipped state

**Author:** main

### Prompt Context

**Verbatim prompt:** Read the diaries to figure out what to do as next iteration
**Interpretation:** Pick the next iteration from the diaries. Proposed options were A (closeout), B (OpenAPI regression test), and C (new React contacts PRD). The user chose A.
**Inferred intent:** Confirm that nothing in the PRD is still open, then record the closeout.

### What I did

- Checked the PRD's route-level wording. AC4 and the Delivery section already say that route-level 404 and 400 behavior is verified manually, and that no automated HTTP test host is planned. The stale sentence noted in [2026-12-21-expose-bff-contacts-route-verification-decision.md](./2026-12-21-expose-bff-contacts-route-verification-decision.md) is no longer in the PRD, so no PRD edit was needed.
- Confirmed the working tree is clean. The contact work is committed, from `957ca01d Add BFF contact list and detail endpoints` through `1d1a7e13 Close out BFF contact birthday verification`, `c0b29146 Declare gateway 403 and 404 responses in BFF OpenAPI`, and `8036a2e3 Close out upstream 403 handling tests`.
- Confirmed the AC9 BFF feature tests exist for `ContactFeature` and `ContactsFeature`, and for the upcoming-birthdays feature and controller. Contact controller tests are in `OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/Contact/ContactController/`.

### Why

The PRD has no status field. The diaries are the record of completion, so the closeout is a diary entry that states what was verified and what was left out on purpose.

### What worked

- Every acceptance criterion maps to committed code or a recorded verification. The PRD's Open Questions section is "None".

### What didn't work

- Nothing failed. No code or PRD text needed to change.

### What warrants review

- Route-level checks for AC3 and AC4 are not automated. This is a deliberate decision, recorded in the route-verification diary, because the other controllers have no HTTP test host.
- TODO.md still describes the 404 mapping as opt-in for contact detail only. That wording is stale. It is left for a separate change, as noted in [2026-12-21-handle-upstream-forbidden-closeout.md](./2026-12-21-handle-upstream-forbidden-closeout.md).

### Future work

- Automated OpenAPI regression test that the 403 and 404 declarations match the actions that can return them. It was suggested in [2026-12-21-gateway-forbidden-openapi-declarations.md](./2026-12-21-gateway-forbidden-openapi-declarations.md) and is not started.
- React contacts view. It is out of scope for this PRD and needs its own PRD, through `/clarify-prd`.
