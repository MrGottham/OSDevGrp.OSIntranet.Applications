# Diary: Route-level verification decision for expose-BFF-contacts

This step records how the expose-BFF-contacts PRD closes the route-level parts of acceptance criteria 3 and 4, and what the manual verification covers. It changes only the PRD Delivery section and adds no code or tests.

## Step 1: Record manual verification and the route-level decision

**Author:** main

### Prompt Context

**Verbatim prompt:** "I did manually test all 3 methods", "How do we handle AC3 og AC4?", "Manuelly testet ok"
**Interpretation:** The user manually tested the three BFF contact endpoints (contacts, contact detail, and upcoming birthdays). They then asked how to handle the route-level checks for AC3 and AC4, and chose to accept manual testing as their coverage. Their last message confirmed the manual tests passed.
**Inferred intent:** Close the PRD's open manual-verification decision and stop the route-level work without reinstating an HTTP test host.

### What I did

- Asked which three methods were tested and how to record them. The user confirmed the three BFF contact endpoints and chose to record manual verification as complete. I recorded this in the Delivery section of [PRD.md](/tasks/2026-12-11-expose-bff-contacts/PRD.md). The first draft named the endpoints as contacts, contact detail, and upcoming birthdays; those names come from the gateway's three operations and were not confirmed by the user.
- Reviewed AC3 and AC4 against the removed HTTP test host. The host was deleted in Step 9 of [2026-12-21-expose-bff-contact-list-detail.md](/docs/diary/2026-12-21-expose-bff-contact-list-detail.md) because no other controller had equivalent tests. Its build also failed with `CS9137: The 'interceptors' feature is not enabled in this namespace`.
- Asked how to handle the route-level gap and offered three options: accept manual testing, reinstate the host and fix the build, or add narrow contact-only tests. The user chose manual acceptance.
- Updated the Delivery section of [PRD.md](/tasks/2026-12-11-expose-bff-contacts/PRD.md). Manual verification now covers the route-level behavior in AC3 and AC4: the 400 response for `withinDays`, the 404 ProblemDetails on the detail route, and the `withbirthdays` route. The PRD also states that no automated HTTP test host is planned.

### Why

The PRD's Delivery section left the manual-verification decision open until the automated checks passed. The route-level tests in AC3 and AC4 depended on a test host that had already been removed. Recording the manual result and the decision closes both gaps without adding test infrastructure.

### What worked

The user's answers resolved the open questions in a single form each, so no further design work was needed. The Delivery section now states exactly what is verified and how.

### What didn't work

Nothing failed in this step. The earlier attempt to reinstate the HTTP host was not repeated, because it was already known to fail with CS9137.

### What I learned

Route-level behavior such as the 400 responses for `withinDays` comes from route and parameter attributes. Calling the controller directly does not exercise those responses, so a unit-level test cannot replace a route-level test for them.

### What was tricky

The AC4 text still says "a route-level test waits for the BFF contact controller", and the earlier birthday audit diary still lists AC3 and AC4 as open. The PRD's acceptance criteria were left unchanged in this step, so the AC4 wording is now stale. The new Delivery bullet is the current record.

### What warrants review

- Confirm that the three endpoint names in [PRD.md](/tasks/2026-12-11-expose-bff-contacts/PRD.md) match what was manually tested. They were inferred from the gateway's operations.
- Decide whether the stale AC4 sentence should be reworded.
- Note that the manual tests cover route behavior only at the time of testing. No automated regression protection exists for the `withinDays` 400 responses or the 404 ProblemDetails body.

### Future work

- Reword the stale AC4 sentence if the user wants the PRD to match the decision.
- If automated route coverage becomes a requirement, fix the `CS9137` interceptor issue in the test project and reinstate a contact-only HTTP test host.
- Resolve the 25 nullable warnings (CS8604) in the new `ServiceGateways.Tests/ContactGateway` test files.
