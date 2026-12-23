# PRD: Typo-tolerant contact search

## Goal

Help users find contacts by name despite a small typo, while keeping email and phone searches predictable. Apply the same matching rules in the upstream Web API and MVC contact list, without changing the BFF or React.

## Relevant Codebase

- [Contact.IsMatch](../../OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs#L153) currently interprets search text as a regular expression. It returns a boolean and respects the enabled search fields.
- The [matching query handler](../../OSDevGrp.OSIntranet.BusinessLogic/Contacts/QueryHandlers/GetMatchingContactCollectionQueryHandler.cs#L42) calls the shared matcher before applying stored supplements. Both the [upstream Web API](../../OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs#L119) and [MVC](../../OSDevGrp.OSIntranet.Mvc/Controllers/ContactController.cs#L103) use that handler with their existing field selections.
- The [upstream filter PRD](../2026-12-23-filter-webapi-contacts/PRD.md) defines the HTTP filter contract. This follow-up changes matching behavior, not that contract.

## Acceptance Criteria

1. Treat search text as literal text, not as a regular expression. Regex escapes, wildcards, and anchors no longer have special meaning. A contact matches if any enabled field matches. Missing and disabled fields never contribute a match.
2. **Names:** Trim outer whitespace and normalize Unicode to NFC for comparison. Try a case-insensitive substring match against the display name first. If that fails and the query is a single name word of at least four letters, compare it with each display-name word of at least four letters. Words are runs of Unicode letters and combining marks, so spaces, hyphens, and apostrophes separate words. Accept at most one insertion, deletion, substitution, or adjacent-letter swap. Multi-word queries remain literal-only. Preserve Danish letters; do not strip accents or transliterate `æ`, `ø`, or `å`.
3. **Email:** Use a case-insensitive literal substring match after trimming outer whitespace. Punctuation such as `+`, `.`, and `@` remains meaningful. Do not apply typo tolerance.
4. **Phone:** For each enabled phone field, ignore formatting spaces, parentheses, hyphens, and an optional leading `+` on both sides. Match a nonempty contiguous sequence of digits; do not discard letters or other unsupported query characters to turn them into a phone match. Do not apply typo tolerance or infer country codes.
5. Evaluate the stable [F23.StringSimilarity](https://www.nuget.org/packages/F23.StringSimilarity) package for the name-only edit-distance comparison. Adopt it in the domain project only after confirming license and target framework compatibility and passing the matching examples below. Keep normalization, word selection, and the one-edit threshold in application code. Do not expose package types or scores in any contract.
6. Preserve each caller's enabled fields, authorization, filter binding and validation, response shape, and existing sort order. Do not move filtering after stored supplements are applied or rank matches by similarity.

## Scope

- In scope: shared domain contact matching, focused tests, and a domain-only package reference if the evaluation passes. Verify the behavior for the existing upstream Web API and MVC callers without changing their controllers.
- Out of scope: BFF and React code or tests, public API and generated client changes, relevance ranking, fuzzy email or phone matching, nickname dictionaries, and language-specific spelling aliases.

## Verification

- Use synthetic contacts to show that `and` finds `Anders Jensen` literally; `Andres` finds it by one adjacent swap; `Andrss` does not match by two edits; and `Bo` does not find `Jo`. Verify that `Anders Jensen` matches literally but `Andres Jensen` does not use typo tolerance.
- Verify Danish text with `SØREN` and `Søern` against `Søren`, and with an `å` entered in both precomposed and decomposed form. Verify that `Soeren` is not treated as an alias for `Søren`.
- Verify that literal email punctuation matters (e.g. `ann+sales@` matches `Ann+Sales@example.com`, but not `ann.sales@example.com`), that `12-34` matches `+45 (12) 34 56 78`, and that neither `12x34` nor `12-35` matches that phone number. Verify that regex metacharacters are treated as text without throwing.
- Verify that disabled fields are ignored and missing values do not match. Run focused domain and query-handler tests and the upstream Web API and MVC contact-list regression tests without live Microsoft Graph.
