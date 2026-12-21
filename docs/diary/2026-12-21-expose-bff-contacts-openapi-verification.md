# Diary: Verifying the expose-BFF-contacts OpenAPI contract

This iteration verifies acceptance criterion 10 of the [expose-BFF-contacts PRD](../../tasks/2026-12-11-expose-bff-contacts/PRD.md). It changes no application code; the only addition is this diary entry.

## Step 1: Verify the upstream and BFF OpenAPI documents

**Author:** main

### Prompt Context

**Verbatim prompt:** "Lets do 1"
**Interpretation:** Run the first proposed iteration: verify the OpenAPI contract for the contact detail 404, confirm the regenerated client exposes 404 to the gateway, and close out the PRD's verification item.
**Inferred intent:** Finish the acceptance criterion that has no recorded verification before starting the remaining test audit.

### What I did

- Built the solution with `dotnet build OSDevGrp.OSIntranet.Applications.sln`: 0 errors, 25 warnings.
- Started `OSDevGrp.OSIntranet.Bff.WebApi` in Development and fetched `/openapi/swagger.json`. The detail operation `GET /api/contact/{externalIdentifier}` declares `200, 400, 401, 404, 500`. Its 404 is `application/problem+json` with `ProblemDetails`, and its `externalIdentifier` path parameter has `minLength: 1` and `maxLength: 256`. The list, `withbirthdays`, and the accounting operation I sampled declare no 404.
- Checked the upstream source. The only `StatusCodes.Status404NotFound` declaration in `OSDevGrp.OSIntranet.WebApi/Controllers` is on the detail action (`ContactController.cs:140`).
- Checked the regenerated client. `WebApiClient.generated.cs` has a single `status_ == 404` branch, inside `ContactAsync` (line 4094), which throws `WebApiClientException<ProblemDetails>`. The generated file is unchanged, so the post-build pipeline reproduced the committed client.

### Why

AC10 requires both documents to declare the 404 on the detail operation only, and requires the regenerated client to expose the 404 to the gateway. Without this check, a gateway 404 translation could silently fail because the status is missing from the client.

### What worked

Every check matched the PRD. The BFF document was served without a Microsoft token or database, because the BFF starts in Development without calling upstream during startup.

### What didn't work

Nothing failed. The first attempt to stop the BFF used `kill` with `pgrep` and was rejected by the shell; the process was stopped through its shell session instead.

### What I learned

The upstream Swagger document is produced in-process by `ISwaggerProvider` during post-build, so the generated client is the practical evidence of what the upstream document declares. Fetching the upstream document separately was not necessary.

### What was tricky

The BFF's `withinDays` schema lists `type: ["integer", "string"]`. This comes from the OpenAPI generator and matches how the document represents query integers. It is not a 404 issue, so it was left unchanged.

### What warrants review

- The BFF document's `withinDays` schema also appears with `pattern` and `type: ["integer","string"]`. Confirm this is acceptable for the React client.
- The build reports nullable warnings (CS8604) in the new contact gateway tests, for example `GetContactAsyncTests.cs(78,146)`. They do not affect behavior and were not changed in this step.

### Future work

- Manual verification of the new endpoints is still undecided. The PRD says to decide after the automated checks pass.
- Route-level behavior (400 for a missing or out-of-range `withinDays`, the 404 ProblemDetails body, and the `withbirthdays` route) is not verified by a test host, because `ContactHttpTests` was removed earlier.
- The upstream birthday test audit (AC9) remains open.
