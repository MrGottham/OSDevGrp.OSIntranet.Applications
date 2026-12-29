# Diary: Close the typo-tolerant contact search PRD

This entry closes the [fuzzy contact matching PRD](../../tasks/2026-12-23-fuzzy-contact-matching/PRD.md). The implementation landed in `2c96f8ca` (matcher core) and `171a892e` (wiring into `Contact.IsMatch`). This step maps each acceptance criterion to its evidence and reruns the focused tests on `HEAD`.

## Step 1: Map acceptance criteria to evidence and rerun focused tests

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets do option 1

**Interpretation:** Close out the PRD as proposed in the previous suggestion (option 1): check the acceptance criteria, record the release note, and rerun the focused tests on `HEAD`.

**Inferred intent:** Mark the PRD complete only after the evidence is recorded, without changing production code.

### Acceptance criteria

| AC | Evidence |
| --- | --- |
| AC1: Literal search, no regex; any enabled field matches; missing and disabled fields never match | `Contact.IsMatch` no longer uses `Regex` ([Contact.cs](../../OSDevGrp.OSIntranet.Domain/Contacts/Contact.cs)). `.*`, `^Anders`, and `[` are covered in [IsMatchTests.cs](../../OSDevGrp.OSIntranet.Domain.Tests/Contacts/Contact/IsMatchTests.cs). Disabled-field and null-field cases are in the same file. |
| AC2: Name trim, NFC, ordinal case-insensitive substring, one-edit fallback for single words of at least four letters over `Rune`s | [IsNameMatchTests.cs](../../OSDevGrp.OSIntranet.Domain.Tests/Contacts/ContactMatcher/IsNameMatchTests.cs) covers `and`, the four one-edit types (`Andrs`, `Andxers`, `Andxrs`, `Andres`), `Andrss` and `Bo`/`Jo` negatives, `Soren`/`SØREN`/`Søern` against `Søren`, `Soeren`, decomposed `å`, supplementary substitution and swap, and the combining-mark minimum (`q\u0301zx`). Multi-word `Andres Jensen` and the literal `[` cases are included. |
| AC3: Email trim and ordinal, case-insensitive literal substring, no typo tolerance | [IsEmailMatchTests.cs](../../OSDevGrp.OSIntranet.Domain.Tests/Contacts/ContactMatcher/IsEmailMatchTests.cs) covers `ann+sales@`, case and outer whitespace, and the `ann.sales@` negative. |
| AC4: Phone digit normalization with one leading `+`, Unicode whitespace, `(`, `)`, `-` ignored; both sides need an ASCII digit; contiguous digit substring | [IsPhoneMatchTests.cs](../../OSDevGrp.OSIntranet.Domain.Tests/Contacts/ContactMatcher/IsPhoneMatchTests.cs) covers `12-34`, nonbreaking space, `+4512`, `+ 12-34`, and the negatives `12x34`, `12-35`, `12+34`, `+ ()-`, fullwidth digits, and `1234` against an extension number. |
| AC5: Shared domain matcher, `Rune`-based check, no package, no exposed scores | [ContactMatcher.cs](../../OSDevGrp.OSIntranet.Domain/Contacts/ContactMatcher.cs) is the only matcher. The F23.StringSimilarity evaluation is recorded in [the evaluation diary](2026-12-23-fuzzy-contact-matching.md) and was not adopted. |
| AC6: Authorization, filter binding, response shape, sort order, and unfiltered path unchanged | Query handler tests in [QueryAsyncTests.cs](../../OSDevGrp.OSIntranet.BusinessLogic.Tests/Contacts/QueryHandlers/GetMatchingContactCollectionQueryHandler/QueryAsyncTests.cs) cover a supplement-only value that must not match and a typo'd name that must pass through. Caller regressions in [ContactsAsyncTests.cs](../../OSDevGrp.OSIntranet.WebApi.Tests/Controllers/ContactController/ContactsAsyncTests.cs) and [LoadContactsTests.cs](../../OSDevGrp.OSIntranet.Mvc.Tests/Controllers/ContactController/LoadContactsTests.cs) pass unchanged. No controller, BFF, or React files changed. |

### Focused test run on `HEAD` (`171a892e`)

- `OSDevGrp.OSIntranet.Domain.Tests` with `FullyQualifiedName~ContactMatcher|FullyQualifiedName~Contact.IsMatch` and `Category=UnitTest`: 70 of 70 passed.
- `OSDevGrp.OSIntranet.BusinessLogic.Tests` with `FullyQualifiedName~GetMatchingContactCollectionQueryHandler` and `Category=UnitTest`: 12 of 12 passed.
- `OSDevGrp.OSIntranet.WebApi.Tests` with `FullyQualifiedName~ContactController` and `Category=UnitTest`: 66 of 66 passed. Built with `-p:SolutionDir=<repo>/` as noted in the wiring diary.
- `OSDevGrp.OSIntranet.Mvc.Tests` with `FullyQualifiedName~ContactController` and `Category=UnitTest`: 403 of 403 passed.

The full unfiltered solution run and the full Domain unit suite were already green in the [wiring diary](2026-12-28-fuzzy-contact-matching-wiring.md). Nothing has changed since then, so they were not rerun.

### Release note

Contact search in the upstream Web API and MVC now treats regex syntax such as `.*`, `^`, and `$` as literal text. Eligible name searches tolerate one typo; email and phone searches do not. The upstream filter parameter and response format are unchanged.

### What warrants review

- The `Contact.IsMatch` tests use the real `Contact` type, so the `Name.DisplayName` single-read guard is exercised rather than mocked.
- The wiring diary still says the changes are staged and uncommitted. That is out of date: both iterations are committed on `main`. This entry does not edit that older diary.

### Future work

- Run the unfiltered solution suite in CI with MySQL and the external services available. The wiring diary notes that this machine did not exercise those paths against real infrastructure.
- Optional: add one caller-level literal-search test per caller (WebApi and MVC) if end-to-end coverage of `.*` is wanted. The PRD asks not to duplicate matching examples in caller tests, so this was not done here.
