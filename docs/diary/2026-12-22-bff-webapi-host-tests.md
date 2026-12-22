# Diary: BFF WebApi HTTP contract tests

The [host-test PRD](/tasks/2026-12-22-bff-webapi-host-tests/PRD.md) starts with the React-facing user-info routes. The contact failure routes are a separate iteration.

## Step 1: Verify the user-info routes through the test host

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets implement

**Interpretation:** Implement the selected React JSON contract slice with an isolated BFF test host.

**Inferred intent:** Verify what React receives over HTTP without running external services or changing production code.

### What I did

Added `Microsoft.AspNetCore.Mvc.Testing` 11.0.1 to the BFF test project. The factory uses the in-memory settings in [WebApiHostFactory.cs](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/WebApiHostFactory.cs) as its only application configuration source. It uses strict mocks at the token-storage and gateway boundaries, leaving the query features, user-info provider, cookie handler, policies, and filters wired as in production. The [authentication helper](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/HostAuthentication.cs) declares the test claims explicitly and uses the running host's cookie ticket format.

### Why

The DTO mapping tests cannot prove the JSON paths and types emitted by the running app. The new tests assert those contracts and verify the different anonymous behavior of the two routes.

### What worked

The pre-change `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests --filter 'Category=UnitTest'` run passed 886 tests. The early test-project build with the new reference succeeded without `CS9137`. Once the test host was configured, all 12 new cases passed in a process with an empty home directory and no inherited application environment variables.

### What didn't work

The first `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests --filter 'Category=IntegrationTest&FullyQualifiedName~.Tests.Host.' -v quiet` run failed with `CS0104: 'OpenIdConnectOptions' is an ambiguous reference`. Restricting the application's options import to the configuration-key type resolved it.

The first HTTP run returned `InternalServerError` for both signed-in routes. The user-info provider resolves the accounting gateway even when the test user has no accounting access, so the host now supplies a strict mock instead of configuring a real WebApi client. Anonymous user info returned `401` with a `Location` header. The app did not redirect; the test now asserts the response status with automatic redirects disabled, rather than asserting the absence of the header.

The first isolated run confirmed startup threw `ClientId was not given in the configuration for openIdConnectOptions.` The assertion originally expected a capitalized options name; it now verifies the required setting named in the error rather than the spelling of an implementation variable.

### What I learned

Starting the host does not normally instantiate the named OIDC options. The factory opts in to startup validation of those options so the missing-`ClientId` case exercises the production configuration callback before any request.

### What was tricky

The existing [configuration integration tests](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Configuration/ConfigurationTests.cs) directly read user secrets. That is separate from application configuration inside the new host. The host can run with no secrets, while the full category needs non-secret placeholders for those existing tests.

### What warrants review

Check that the positive and negative signed-in cases vary token storage only, and that both JSON assertions use the actual path and Boolean value kind. Check that the missing-setting test uses the same factory except for the omitted key.

### Future work

Add the approved contact-route checks for upstream 403 and 404 and the `withinDays=366` validation using the same host.

## Step 2: Rename and verify the host factory

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets rename #sym:BffWebApiHostFactory to WebApiHostFactory

**Interpretation:** Rename the test-only factory, its file, and all call sites.

**Inferred intent:** Use a shorter name without changing the host's behavior.

### What I did

Renamed the type and file to [WebApiHostFactory.cs](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/WebApiHostFactory.cs), and updated all references in [UserInfoRouteTests.cs](/OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/UserInfoRouteTests.cs).

### What worked

Both `dotnet build OSDevGrp.OSIntranet.Bff.WebApi.Tests -v quiet` and `dotnet build OSDevGrp.OSIntranet.Applications.sln -v quiet` passed without `CS9137`. The existing `NU1903` warnings remained. The BFF unit filter passed 886 tests, unchanged. The clean host run passed all 12 new cases, and the full integration category passed all 17 cases with disposable placeholders for the legacy tests.

### Why

The test-project namespace already identifies the BFF, so the shorter name still distinguishes the factory.

### What didn't work

No build or test failed after the rename.

### What I learned

The missing-`ClientId` scenario also passes when a value for that key is present in the launching environment. That confirms the host neither falls back to inherited application settings nor hides the missing setting.

### What was tricky

The full category needs test-owned placeholders only for the existing configuration checks. Keep that setup in the temporary home so it does not change or rely on developer settings.

### What warrants review

After building the test project, reproduce the host-only run and the named startup error on Linux:

```bash
clean_home=$(mktemp -d)
clean_dotnet() {
    env -i HOME="$clean_home" DOTNET_CLI_HOME="$clean_home" PATH="$PATH" DOTNET_NOLOGO=1 dotnet "$@"
}
clean_dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests --no-build \
    --filter 'Category=IntegrationTest&FullyQualifiedName~.Tests.Host.'
env -i HOME="$clean_home" DOTNET_CLI_HOME="$clean_home" PATH="$PATH" DOTNET_NOLOGO=1 \
    Security__OIDC__ClientId=ignored-inherited-value \
    dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests --no-build \
    --filter 'Category=IntegrationTest&FullyQualifiedName~StartHost_WhenOidcClientIdIsOmitted'
```

For the full integration category, run the following in the same shell. The host ignores this store; the five pre-existing configuration tests read it.

```bash
clean_dotnet user-secrets set --project OSDevGrp.OSIntranet.Bff.WebApi.Tests <<'JSON'
{
  "Security:OIDC:Authority": "https://identity.example.invalid",
  "Security:OIDC:ClientId": "bff-host-tests",
  "Security:OIDC:ClientSecret": "test-placeholder",
  "Security:Cors:OriginCollection": "https://frontend.example.invalid",
  "Security:TrustedDomainCollection": "frontend.example.invalid"
}
JSON
clean_dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests --no-build --filter 'Category=IntegrationTest'
```

Remove the temporary directory created by `mktemp` after verification.

### Future work

Use the renamed factory for the contact-route slice.
