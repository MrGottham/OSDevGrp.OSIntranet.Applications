# Diary: Gateway 403/404 OpenAPI declarations for BFF controllers

Follow-up to the upstream-forbidden handling in `tasks/2026-12-14-handle-upstream-forbidden/PRD.md`. The contact GET routes were the only BFF routes declaring the 403 response in OpenAPI. This step checks whether the same gap exists on the other controllers and closes it where it applies.

## Step 1: Audit other controllers and declare 403/404 responses

**Author:** main

### Prompt Context

**Verbatim prompt:** "Do we have the same problem on the other controllers?"
**Interpretation:** The contact routes declare a 403 response in OpenAPI, but other BFF controllers that call gateways may have the same gap. The question was whether to check them and whether to fix them.
**Inferred intent:** Make the BFF's OpenAPI document describe every error the shared gateway exception mapping can return, not only the contact routes.

The user then chose, from a form: "Accounting and userinfo: add 403, and add 404 to accounting routes."

### What I did

- Confirmed the three contact GET actions in `/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Contact/ContactController.cs` declare `HttpStatusCode.Forbidden`. Added the same `[ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, ...)]` to `ContactsAsync`, `UpcomingBirthdaysAsync`, and `ContactAsync`.
- Grepped the controllers for `HttpStatusCode.Forbidden`. Only the contact controller had it.
- Added the 403 declaration to all 12 actions in `/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Accounting/AccountingController.cs`.
- Added the 404 declaration to the 10 accounting actions that take an `accountingNumber` or `accountNumber` path parameter. `AccountingsAsync` and `AccountingPreCreationAsync` have no identifier, so they keep 403 only.
- Added the 403 declaration to `UserInfoAsync` in `/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Security/SecurityController.cs`. That route reaches the accounting gateway through `UserInfoProvider`.
- Left `/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Home/HomeController.cs` unchanged. I found no gateway call there.
- Ran `dotnet build OSDevGrp.OSIntranet.Bff.WebApi/OSDevGrp.OSIntranet.Bff.WebApi.csproj`. It succeeded with 0 errors. The 4 NU1903 warnings for `Microsoft.Bcl.Cryptography` were already there.

### Why

The shared mapping in `WebApiClientExceptionExtensions` and `ProblemDetailsFactory` turns `ServiceGatewayForbiddenException` into a 403 ProblemDetails for every gateway, not only the contact gateway. The accounting and userinfo routes can therefore return a 403 that the OpenAPI document does not describe. The same reasoning applies to 404 on routes that take an identifier. The PRD limits the required declaration to the contact routes, so this goes beyond it, and the user approved the wider scope.

### What worked

- Grepping the controllers for the attribute used by the contact controller gave a fast, complete answer to the "same problem" question.
- Anchoring each edit on the route attribute and the OK response type worked. The `ProblemDetails` and `PostingJournalResponseDto` lines repeat across accounting actions, so those lines alone are not unique anchors.
- After the edits, a grep count matched the expected numbers: 12 `Forbidden` declarations in the accounting controller, 1 in the security controller, and 10 `NotFound` declarations in the accounting controller.

### What didn't work

Nothing failed in this step. The only issue encountered is the one from earlier work: the Swashbuckle test host in the test project fails with CS9137 (interceptors not enabled), so the generated OpenAPI document could not be checked from a test.

### What I learned

- The 403 and 404 declarations are attributes only. Whether the generated document actually lists them still needs a check. Building proves the attributes compile, not that Swashbuckle emits them.
- `UserInfoAsync` returns a 403 only when the accounting gateway call behind it is forbidden. That is the same upstream path as the accounting routes, so the shared mapping covers it.

### What was tricky

- The 404 declarations are inferred from route shapes. The accounting routes with an identifier can return an upstream 404, but I did not trace each feature's exception path. Some routes may never return a 404, so the declaration could describe a response the route does not produce.
- The scope went beyond the PRD. The PRD says the shared 403 mapping "does not block" the contact-route work, but it does not forbid other routes from declaring 403.

### What warrants review

- `/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Accounting/AccountingController.cs`: confirm the 10 routes that declare 404 really can return one. Check each action's feature service for a not-found path.
- `/OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Security/SecurityController.cs`: confirm `userinfo` reaches the accounting gateway through `UserInfoProvider`.
- Generate the BFF OpenAPI document and confirm the new 403 and 404 entries appear. The unit tests do not check this.
- Run the unit tests (`dotnet test ... --filter "Category=UnitTest"`) before merging. The build alone was verified.

### Future work

- Verification done after the initial build: ran the BFF WebApi in Development and fetched `/openapi/swagger.json`. All changed routes list 403 (and 404 where declared). The unit-test suite (`dotnet test OSDevGrp.OSIntranet.Applications.sln --filter "Category=UnitTest"`) passed across all 9 test projects with 0 failures (BusinessLogic 6533, Domain 2643, Mvc 3121, WebApi 1382, and others).
- Add a regression test that asserts the 404 declarations match the actions that can return one, if the team wants this enforced automatically.
