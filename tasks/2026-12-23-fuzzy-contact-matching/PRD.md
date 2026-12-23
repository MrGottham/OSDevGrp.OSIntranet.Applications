# PRD: Typo-tolerant contact search

## Goal

Help users find contacts by name despite a small typo, while keeping email and phone searches predictable. Apply the same matching rules in the upstream Web API and MVC contact list, without changing the BFF or React.

## Relevant Codebase

- [Contact.IsMatch](../../OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs#L153) currently interprets search text as a regular expression. It returns a boolean and respects the enabled search fields.
- The [matching query handler](../../OSDevGrp.OSIntranet.BusinessLogic/Contacts/QueryHandlers/GetMatchingContactCollectionQueryHandler.cs#L42) calls the shared matcher before applying stored supplements. Both the [upstream Web API](../../OSDevGrp.OSIntranet.WebApi/Controllers/ContactController.cs#L119) and [MVC](../../OSDevGrp.OSIntranet.Mvc/Controllers/ContactController.cs#L103) use that handler with their existing field selections.
- The [upstream filter PRD](../2026-12-23-filter-webapi-contacts/PRD.md) defines the HTTP filter contract. This follow-up changes matching behavior, not that contract.

## Acceptance Criteria

1. Treat search text as literal text, not as a regular expression. Regex escapes, wildcards, and anchors no longer have special meaning. A contact matches if any enabled field matches. Missing and disabled fields never contribute a match.
2. **Names:** Trim outer whitespace and normalize both values to Unicode NFC. Try an ordinal, case-insensitive substring match against the display name first. If that fails, apply typo tolerance only when the entire query is one name word containing at least four Unicode letters. Compare it with each display-name word containing at least four Unicode letters. Words are runs of Unicode letters and combining marks; combining marks do not count toward the minimum. Spaces, hyphens, and apostrophes separate words. Use culture-independent case matching and allow at most one insertion, deletion, substitution, or adjacent swap of Unicode scalar values, not UTF-16 code units. Multi-word queries remain literal-only. Do not strip accents or transliterate `æ`, `ø`, or `å`; `Soren` can match `Søren` by one substitution, but `Soeren` does not match.
3. **Email:** Trim outer whitespace and use an ordinal, case-insensitive literal substring match. Punctuation such as `+`, `.`, and `@` remains meaningful. Do not apply typo tolerance.
4. **Phone:** For each enabled phone field, trim outer whitespace on both sides. Each value may have one `+` at the start, before any other characters. Ignore that `+`, Unicode whitespace, `(`, `)`, and `-`. Both values must contain at least one ASCII digit (`0`–`9`); any other character in either value makes that phone field ineligible, including an embedded `+` or letters in an extension. Match the normalized query as a contiguous substring of the field's digits. Do not apply typo tolerance or infer country codes.
5. Keep normalization, word selection, and the one-edit check in the shared domain matcher. Use a small check over `Rune` values for the name-only fallback. Do not add a package dependency or expose similarity scores.
6. Preserve authorization, filter binding and validation, response shape, and existing sort order. Omitted, empty, or whitespace-only filters still take the unfiltered path. Preserve the Web API's six enabled fields (name, email, primary phone, secondary phone, home phone, and mobile phone) and MVC's four (name, email, home phone, and mobile phone). Match before applying stored supplements; do not rank matches by similarity.

## Package Decision

[F23.StringSimilarity 7.0.1](https://www.nuget.org/packages/F23.StringSimilarity/7.0.1) is MIT-licensed and ran on `net11.0`. Both tested algorithms passed the original name examples but counted a substitution and an adjacent swap involving supplementary Unicode letters as two UTF-16 edits rather than one scalar edit. Do not adopt the package. See the [evaluation diary](../../docs/diary/2026-12-23-fuzzy-contact-matching.md) for the probe results.

## Scope

- In scope: shared domain contact matching and focused tests. Verify the behavior for the existing upstream Web API and MVC callers without changing their controllers.
- Out of scope: BFF and React code or tests, public API and generated client changes, relevance ranking, fuzzy email or phone matching, nickname dictionaries, and language-specific spelling aliases.

## Delivery and Release Notes

Ship literal name, email, and phone matching and the `Rune`-based name typo tolerance in one change. Do not release a literal-only intermediate version.

Release note: Contact search in the upstream Web API and MVC now treats regex syntax such as `.*`, `^`, and `$` as literal text. Eligible name searches tolerate one typo; email and phone searches do not. The upstream filter parameter and response format are unchanged.

## Verification

### Domain matching

- Use synthetic contacts to show that `and` finds `Anders Jensen` literally; `Andrs`, `Andxers`, `Andxrs`, and `Andres` each find it by one insertion, deletion, substitution, or swap, respectively; and `Andrss` does not match by two edits. Verify that `Bo` does not find `Jo`, that a combining mark does not make `q\u0301zx` eligible to match `q\u0301zy`, and that `Anders Jensen` matches literally but `Andres Jensen` does not use typo tolerance.
- Verify Danish text with `SØREN`, `Søern`, and `Soren` against `Søren`, and with an `å` entered in both precomposed and decomposed form. Verify that `Soeren` does not match. Verify that `\U00010400ABC` matches `\U0001E900ABC` by one substitution and that `A\U00010400BC` matches `\U00010400ABC` by one adjacent swap (using the Unicode characters represented by the escapes).
- Verify that literal email punctuation matters (e.g. `ann+sales@` matches `Ann+Sales@example.com`, but not `ann.sales@example.com`). Verify that `[` matches a display name containing a literal `[` but does not match `Anders`, without throwing.
- Verify that `12-34` matches `+45 (12) 34 56 78`, and so does `12` followed by a nonbreaking space and `34`. Verify that `12x34`, `12-35`, `12+34`, `+ ()-`, and `１２３４` do not match that number, and that `1234` does not match a stored number such as `+45 (12) 34 56 78 ext. 9`.
- Verify that disabled fields are ignored and missing values do not match.

### Query handler

Use real synthetic contacts with stubbed repositories: a value present only in a stored supplement must not make a contact match, while a contact that matched before supplementation must still receive its supplement.

### Caller regressions

Reuse the upstream Web API route tests and MVC contact-list tests to guard the existing query selection, enabled fields, and list behavior. Do not duplicate the matching examples in the caller tests. Run these regressions and the focused domain and query-handler tests without live Microsoft Graph.
