# PRD: Route-level host tests for Bff.WebApi

## Problem

`OSDevGrp.OSIntranet.Bff.WebApi` has no route-level HTTP tests. Its unit tests cover individual components, but cannot prove the behavior clients see when those components run together. The [previous contact route tests](../../docs/diary/2026-12-21-bff-contact-route-host-tests.md) were reverted because the team did not see enough value in maintaining a host for one controller. This proposal revisits that decision for two specific gaps, not to establish host coverage for every controller:

- [React contacts navigation](../2026-12-21-react-contacts-navigation/PRD.md) AC2 and AC7 require `hasExternalContactsAccess` at the exact JSON paths React reads. [Iteration 2](../../docs/diary/2026-12-22-react-contacts-navigation-iteration-2.md) added the DTO mappings and unit tests; the outstanding evidence is the JSON emitted by the running BFF.
- The contact routes need evidence that upstream 403 and 404 failures map to the intended HTTP responses, and that invalid `withinDays` is rejected before the gateway is called.

## Relevant Codebase

- [Program.cs](../../OSDevGrp.OSIntranet.Bff.WebApi/Program.cs#L200) defines the authorization policies. `Policies.Contact` and the accounting policies use `Schemes.Internal` (cookie authentication) and require specific claims.
- [OSDevGrp.OSIntranet.Bff.WebApi.csproj](../../OSDevGrp.OSIntranet.Bff.WebApi/OSDevGrp.OSIntranet.Bff.WebApi.csproj) grants `InternalsVisibleTo` for `OSDevGrp.OSIntranet.Bff.WebApi.Tests`, so tests can reference `Program`. The spike in [2026-12-21-bff-webapi-host-spike.md](../../docs/diary/2026-12-21-bff-webapi-host-spike.md) confirmed that a `WebApplicationFactory<Program>` host starts and that the test project builds with it.
- [OSDevGrp.OSIntranet.Mvc.Tests.csproj](../../OSDevGrp.OSIntranet.Mvc.Tests/OSDevGrp.OSIntranet.Mvc.Tests.csproj#L19) already references `Microsoft.AspNetCore.Mvc.Testing` 11.0.1, the version to reuse.
- [Security user info](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Security/SecurityController.cs#L21) requires `Policies.AuthenticatedUser`, whereas [home index](../../OSDevGrp.OSIntranet.Bff.WebApi/Controllers/Home/HomeController.cs#L42) allows anonymous requests. Their response mappings are separate, so both routes need HTTP assertions.
- The previous host replaced `IContactGateway` and `ITokenStorage` with mocks and used the real cookie handler. It relied on local settings for OpenID Connect, CORS, and trusted domains; this PRD requires test-owned settings instead.

## Goal

Verify the HTTP contracts for security user info, home index, and the listed contact failures through the real BFF pipeline. Use one reusable in-process host with test-owned configuration and mocked external boundaries. Keep the tests out of the `Category=UnitTest` run.

## User Stories

- As a developer, I want a test host for the BFF so that I can verify a route's authorization, serialization, and error mapping without running upstream services.
- As a reviewer of the React contacts navigation work, I want evidence that `hasExternalContactsAccess` reaches the JSON response at the documented paths, so I can rely on the flag the UI reads.

## Acceptance Criteria

1. The test project references `Microsoft.AspNetCore.Mvc.Testing` 11.0.1, matching the Mvc tests project. No production project references change.
2. A reusable `WebApplicationFactory<Program>` exposes mocks for `ITokenStorage` and `IContactGateway` where needed. The suite makes no upstream network calls. Keep the production authentication handler, policies, query features, user-info provider, DTO mapping, and filters wired as-is.
3. Use an HTTPS test client with automatic redirects disabled. Authenticated requests send a test ticket using the host's real `Schemes.Internal` cookie handler. Declare fixture claims explicitly: name identifier, name, and email for `Policies.AuthenticatedUser`, plus the Contacts claim for `Policies.Contact`. Do not derive fixture claims from policy definitions or replace authorization handlers. A newly required claim must cause the affected signed-in test to fail until the fixture is deliberately updated. Anonymous requests send no cookie.
4. With general Contacts access in both cases, a usable Microsoft token yields JSON Boolean `true` and no Microsoft token yields JSON Boolean `false`. Verify HTTP 200 and the exact field in the response body:
   - `GET /api/security/userinfo`: `$.hasExternalContactsAccess`.
   - `GET /api/home/index`: `$.userInfo.hasExternalContactsAccess`.
   - Without a cookie, `/api/security/userinfo` returns HTTP 401 without redirecting to sign-in; `/api/home/index` returns HTTP 200 with `$.userInfo` set to JSON `null`.
5. Verify the following with a client that satisfies the contact policy and feature prerequisites:
   - `GET /api/contact/{id}` with a valid identifier: an upstream forbidden error returns HTTP 403 with `application/problem+json` and the BFF's fixed public detail, not the upstream message. Verify the gateway was reached so a policy denial cannot pass the test.
   - `GET /api/contact/{id}` with a valid identifier: an upstream not-found error returns HTTP 404 with `application/problem+json`.
   - `GET /api/contact/withbirthdays?withinDays=366` returns HTTP 400 without calling the gateway.
6. Place the route tests, shared host factory, and authentication helper together in `Host/` within the `OSDevGrp.OSIntranet.Bff.WebApi.Tests` project. Tag each host test method with `[Category("IntegrationTest")]`, not `UnitTest`. The folder organizes the files; the category controls test selection. Keep one behavior per method; status, error body, and gateway interactions are separate checks.
7. From the repository root, `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests --filter "Category=IntegrationTest"` passes. `dotnet test OSDevGrp.OSIntranet.Bff.WebApi.Tests --filter "Category=UnitTest"` passes with the same test count as the pre-change baseline.
8. **Test host configuration is isolated.** OpenID Connect, CORS, and trusted-domain startup settings come from documented, non-secret test configuration, with no fallback to developer user secrets, local settings files, or inherited BFF environment variables. With a required setting omitted, verify that startup fails with an error naming the missing setting. With all required test settings provided, verify that the AC7 integration run passes in a clean environment without developer configuration. The `ConfigurationTests` verify that the user-secrets store contains the required keys, so the clean run must supply those keys through user secrets in an isolated temporary home, never the developer's store. The host itself still ignores user secrets. Record the setup and results so a reviewer can reproduce both checks without changing their own settings.
9. **The test dependency does not break the build.** After adding `Microsoft.AspNetCore.Mvc.Testing`, run `dotnet build OSDevGrp.OSIntranet.Bff.WebApi.Tests` and `dotnet build OSDevGrp.OSIntranet.Applications.sln` from the repository root. Both builds must succeed without `CS9137`, diagnostic suppression, or changes to production project or shared build settings. If `CS9137` recurs and cannot be resolved within the test project, report it as a blocker.

## Scope

### In scope

- The `OSDevGrp.OSIntranet.Bff.WebApi.Tests` project: package reference, host factory, authentication helper, and host tests.
- Route tests for `api/security/userinfo`, `api/home/index`, and the contact routes listed in AC5.

### Out of scope

- Production code changes, including changes to the existing `hasExternalContactsAccess` contract.
- Repeating the full permission/token matrix from the DomainServices tests, testing successful contact payloads, or broadening contact route coverage beyond AC5.
- Host tests for the accounting, WebApi, and Mvc projects.
- Real upstream services, real Microsoft authentication, and real MySQL.
- Changes to the `Category=UnitTest` filter or CI configuration.

## Decision

The team approved the route-level tests defined in AC4 and AC5 on 2026-12-22. This supersedes the earlier decision to accept the coverage gap for these scenarios only. It does not require host tests for every BFF controller.
