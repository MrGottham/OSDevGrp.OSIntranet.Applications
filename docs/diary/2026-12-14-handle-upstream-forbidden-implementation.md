# Diary: Implement upstream 403 handling

This entry records the implementation of the upstream 403 mapping in the BFF gateway conversion, following the 404 precedent.

## Step 1: Map upstream 403 to a safe BFF response

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets make a plan for this. Behavior change for all gateways is accepted. Test category UnitTest should be the test category. Stale backlog text is accepted. Make those tests aswell.
**Interpretation:** Implement the accepted PRD in one iteration, with the global behavior change, `[Category("UnitTest")]` on tests, and the stale `TODO.md` text left unchanged.
**Inferred intent:** Turn an upstream 403 into a safe BFF 403 instead of an internal server error, and cover every converter overload and model type with tests.

### What I did

- Added [ServiceGatewayForbiddenException.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces/Exceptions/ServiceGatewayForbiddenException.cs), modeled on the not-found exception.
- Added a 403 branch and `IsForbidden` helper to [WebApiClientExceptionExtensions.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.ServiceGateways/Extensions/WebApiClientExceptionExtensions.cs). It sits after the 404 branch and uses a fixed message, so upstream details are not exposed.
- Added a 403 entry to [ProblemDetailsFactory.cs](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/OSDevGrp.OSIntranet.Bff.WebApi/Filters/ErrorHandling/ProblemDetailsFactory.cs), returning 403 with title "Forbidden".
- Removed `Forbidden` from the unsupported-status tests, and added 403 tests for each of the three converter overloads (`WebApiClientException`, `<ErrorModel>`, `<ErrorResponseModel>`).
- Added 404 tests for the `ErrorModel` and `ErrorResponseModel` overloads, which previously had none.
- Added a `ProblemDetails` region covering 403, 404, and 400. The converter has no `ProblemDetails` overload. The generated client's `WebApiClientException<ProblemDetails>` binds to the base overload.

### Why

The shared converter had no 403 branch, so an upstream 403 fell through to `NotSupportedException` and became a 500. The generated client already emits 403 for the contact operations, so no contract change or client regeneration was needed.

### What worked

- `dotnet build` on the solution: 0 errors, pre-existing warnings only.
- Converter tests: 153/153 pass with `Category=UnitTest`.
- Full-solution `dotnet test --filter "Category=UnitTest"` passed for every project. That run started before the last test edits, so `OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests` was rerun afterwards: 290/290 pass.

### What didn't work

- My first two attempts to add the 404 tests failed with `Invalid input: "path": Required`. I had left out the `path` argument. Retrying with the path succeeded.
- The first run of the new `ProblemDetails` 400 test failed. The 400 pass-through appends status and response text to the upstream message, so an exact match was wrong. The test now uses `Does.StartWith`, matching the existing test at line 56 of the same file.

### What I learned

- The factory dictionary is keyed by exact `exception.GetType()`, so a subclass of `ServiceGatewayExceptionBase` would not match its entry and would fall back to 500.
- `WebApiClientException<ProblemDetails>` is a subclass of `WebApiClientException`, so one private status branch covers all three overloads. Per-overload tests still guard each public entry point.

### What was tricky

The 404 branch in the converter is unconditional for all three overloads, but the `ErrorModel` and `ErrorResponseModel` overloads had no 404 tests until now. Adding them confirmed the same routing for each model.

### What warrants review

- The global behavior change: every gateway now returns a 403 for an upstream 403, as accepted in the PRD.
- The stale opt-in text in [TODO.md](/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/TODO.md) lines 56-57. It was left unchanged on purpose, as accepted.

### Future work

- Verify the BFF's own authorization 403 response body. That is outside this change and not verified here.
- Check the gateway-originated 403 in the BFF OpenAPI document once the contact endpoints are delivered.
