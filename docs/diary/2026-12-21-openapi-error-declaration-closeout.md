# Diary: Close out the OpenAPI 403/404 declaration regression test

This entry closes Iteration 2 from the [expose-BFF-contacts closeout](./2026-12-21-expose-bff-contacts-closeout.md). That iteration proposed an automated check that the 403 and 404 declarations match the actions that can return them. The earlier entry was left unchanged.

## Step 1: Record what the BFF half delivered

**Author:** main

### Prompt Context

**Verbatim prompt:** I think we should close Iteration 2 aswell
**Interpretation:** Record Iteration 2 as done, and accept the remaining upstream gap without adding a test for it.
**Inferred intent:** Stop carrying the OpenAPI regression test as open work in the diaries.

### What I did

- Confirmed commit `be8fa1b2` adds [OpenApiErrorResponseDeclarationTests.cs](../../OSDevGrp.OSIntranet.Bff.WebApi.Tests/Controllers/OpenApiErrorResponseDeclarationTests.cs). The test has an expected 403/404 matrix per BFF controller action and a discovery test that fails when a public action has no matrix entry.
- Confirmed the entry in [2026-12-21-openapi-error-declaration-tests.md](./2026-12-21-openapi-error-declaration-tests.md) records a mutation check and a full run of 880 passing tests in `Bff.WebApi.Tests`.

### Why

The closeout's future-work item asked for a regression guard on the BFF declarations, and that guard now exists and has been mutation-checked.

### What I left alone

- The upstream Web API declaration for the contact detail 404 has no automated regression test. Its OpenAPI output was verified manually in [2026-12-21-expose-bff-contacts-openapi-verification.md](./2026-12-21-expose-bff-contacts-openapi-verification.md). The user decided to accept this gap, so no upstream test was added.

### What warrants review

- The matrix records what the attributes declare, not what the code can return. The mutation check and the declaration-versus-reachability review in the earlier diary cover that gap for the BFF only.

### Future work

- None for the BFF. An upstream regression test would be a new iteration if the team wants one.
