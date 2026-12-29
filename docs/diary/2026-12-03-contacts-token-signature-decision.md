# Contacts user info: token signature decision

Iteration 2 of `tasks/2026-12-01-contacts-user-info/PRD.md`.

## Decision

Option A: accept the unverified read of the stored access token. `UserHelper.GetDefaultCountryCode` and `HasMicrosoftToken` keep using `ReadJwtToken` without signature validation.

## Reasoning

- The BFF acquires the access token directly from the identity provider's token endpoint over TLS.
- The token stays server-side, so tampering with it requires existing server access, which signature validation would not block.
- Signature validation would add an identity-provider key dependency for little gain.

## Follow-up

Revisit if tokens are ever stored from a source other than the token endpoint.
