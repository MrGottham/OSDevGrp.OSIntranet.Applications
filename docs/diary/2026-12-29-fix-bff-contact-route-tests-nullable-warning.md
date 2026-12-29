# Diary: Fix CS8602 nullable warning in Bff ContactRouteTests

Fix the build warning `CS8602: Dereference of a possibly null reference` reported in `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs` at line 457, shown in a pasted build output screenshot.

## Step 1: Make the OpenAPI filter parameter lookup null-safe

**Author:** main

### Prompt Context

**Verbatim prompt:** [Pasted Image](file:///c%3A/Users/OleS%C3%B8rensen/AppData/Roaming/Code/User/workspaceStorage/vscode-chat-images/image-1798528894683.png) . Go fix the warning
**Interpretation:** The user pasted a screenshot of a build log showing a CS8602 warning in `ContactRouteTests.cs` and wants that warning removed.
**Inferred intent:** Get the Bff.WebApi.Tests project building cleanly without changing what the tests check.

### What I did
Located `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs` and read the `GetOpenApiFilterParameterAsync` helper around line 457. The return statement chained `document.Paths[route].Operations[HttpMethod.Get].Parameters?`, dereferencing `Paths[route]` and `Operations` without null checks. I changed it to:

```csharp
return document.Paths[route]?.Operations?[HttpMethod.Get]?.Parameters?.SingleOrDefault(parameter => parameter.Name == "filter");
```

Then I ran `dotnet build` on `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj --no-incremental`.

### Why
The warning is a nullable-analysis warning, and the project has `<Nullable>enable</Nullable>` (see `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj`). The helper's return type is already `IOpenApiParameter?`, so making the chain null-safe matches the method's contract and needs no new types or assertions.

### What worked
The build succeeded with `0 Warning(s)`. The fix was a single-expression change, so it was easy to review.

### What didn't work
Nothing failed. The first build ran cleanly and I didn't need a second attempt.

### What I learned
In Microsoft.OpenApi v2 (`using Microsoft.OpenApi;`), both the `Paths` entry and the `Operations` dictionary are treated as nullable by the compiler. Indexing them directly produces CS8602 at the start of the chained expression, which is where the screenshot points.

### What was tricky
The behavior changed slightly. Before, a missing route or GET operation threw `KeyNotFoundException` or a null reference. Now the helper returns `null`. The test that consumes it will fail on its assertion instead, which gives a clearer message, but it is a behavior change to be aware of.

### What warrants review
Review the one-line change in `/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs` around line 457. Confirm the callers of `GetOpenApiFilterParameterAsync` assert non-null (or otherwise handle `null`) so a missing parameter still fails the test. To validate, run `dotnet build /OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj` and check for zero warnings.

### Future work
None identified. The rest of the file had no other nullable warnings in the build output.
