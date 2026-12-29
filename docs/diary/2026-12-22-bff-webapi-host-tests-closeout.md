# Diary: Close the BFF WebApi host-test PRD

This entry closes the [host-test PRD](../../tasks/2026-12-22-bff-webapi-host-tests/PRD.md). The last open criterion was AC8: the integration category must not depend on developer user secrets.

## Step 1: Keep the user-secrets check and amend AC8

**Author:** main

### Prompt Context

**Verbatim prompt:** We made ConfigurationTests to ensure user secrets was set
**Interpretation:** The five `ConfigurationTests` exist to verify that the developer's user-secrets store contains the required keys. Step 1 of the first pass replaced that source with in-memory values, which removed the check.
**Inferred intent:** Restore the secrets check and resolve the conflict with AC8 rather than weaken the test.

### Decision

The user chose option C: keep the user-secrets source inside `IntegrationTest` and amend AC8 in the PRD. The PRD's AC8 now says the `ConfigurationTests` verify the user-secrets store, so the clean run supplies those keys through user secrets in an isolated temporary home. The host still ignores user secrets.

### What I did

- Restored `AddUserSecrets<ConfigurationTests>()` in [ConfigurationTests.cs](../../OSDevGrp.OSIntranet.Bff.WebApi.Tests/Configuration/ConfigurationTests.cs). The file now matches its committed state.
- Amended AC8 in [PRD.md](../../tasks/2026-12-22-bff-webapi-host-tests/PRD.md).
- The csproj is unchanged, so the `UserSecrets` reference stays in use.

### What worked

- `dotnet build OSDevGrp.OSIntranet.Bff.WebApi.Tests/OSDevGrp.OSIntranet.Bff.WebApi.Tests.csproj`: 0 errors, no `CS9137`.
- Clean-environment runs below.

### Verification

Each run used an empty temporary home and no inherited application settings. The integration run had the placeholder user secrets set in that home:

```bash
clean_home=$(mktemp -d)
run() { env -i HOME="$clean_home" DOTNET_CLI_HOME="$clean_home" PATH="$PATH" DOTNET_NOLOGO=1 "$@"; }
run dotnet user-secrets set --project OSDevGrp.OSIntranet.Bff.WebApi.Tests <<'JSON'
{
  "Security:OIDC:Authority": "https://identity.example.invalid",
  "Security:OIDC:ClientId": "bff-host-tests",
  "Security:OIDC:ClientSecret": "test-placeholder",
  "Security:Cors:OriginCollection": "https://frontend.example.invalid",
  "Security:TrustedDomainCollection": "frontend.example.invalid"
}
JSON
run dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests --no-build --filter 'Category=IntegrationTest'
run dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests --no-build --filter 'Category=UnitTest'
env -i HOME="$clean_home" DOTNET_CLI_HOME="$clean_home" PATH="$PATH" DOTNET_NOLOGO=1 \
    Security__OIDC__ClientId=ignored-inherited-value \
    dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests --no-build \
    --filter 'Category=IntegrationTest&FullyQualifiedName~StartHost_WhenOidcClientIdIsOmitted'
rm -rf "$clean_home"
```

| Run | Result |
| --- | --- |
| `Category=IntegrationTest`, placeholder user secrets in the temporary home | 26 passed, 0 failed |
| `Category=IntegrationTest`, no user secrets | 5 failed (the `ConfigurationTests`), 21 passed |
| `Category=UnitTest` | 886 passed, 0 failed (matches the baseline) |
| Missing `ClientId` with inherited `Security__OIDC__ClientId` set | 1 passed |

The no-secrets run is the expected result: the five `ConfigurationTests` fail without the developer's secrets store, and the host tests still pass. The missing-`ClientId` run confirms that the host does not fall back to inherited settings.

### What warrants review

- Confirm that the amended AC8 wording matches the intent.
- Confirm that the five `ConfigurationTests` now require the secrets store, as the user intended.

## Step 2: Close the PRD

**Author:** main

### What I did

Recorded the closure here. The PRD has no status field, so this entry is the completion record, following [2026-12-21-all-prds-closed.md](./2026-12-21-all-prds-closed.md).

| Acceptance criteria | Evidence |
| --- | --- |
| AC1, AC2, AC3, AC6 | [2026-12-22-bff-webapi-host-tests.md](./2026-12-22-bff-webapi-host-tests.md) Steps 1–3 and the committed `Host/` files |
| AC4, AC5 | [UserInfoRouteTests.cs](../../OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/UserInfoRouteTests.cs) and [ContactRouteTests.cs](../../OSDevGrp.OSIntranet.Bff.WebApi.Tests/Host/ContactRouteTests.cs) |
| AC7 | Step 1 clean-environment results above |
| AC8 | Step 1 clean-environment results and the missing-`ClientId` run above |
| AC9 | Step 1 build results above |

### Future work

- Host tests for the accounting, WebApi, and Mvc projects remain out of scope, as the PRD states.
