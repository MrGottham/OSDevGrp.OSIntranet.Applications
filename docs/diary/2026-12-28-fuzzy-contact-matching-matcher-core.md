# Diary: Typo-tolerant contact search, matcher core (iteration A)

The [PRD](../../tasks/2026-12-23-fuzzy-contact-matching/PRD.md) is split into slices. This iteration adds the shared, unwired matcher core in the Domain project with focused unit tests. `Contact.IsMatch` still uses regex, so behavior is unchanged until the wiring slice lands.

## Step 1: Add the unwired matcher core and unit tests

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets go
**Interpretation:** Start implementing iteration A from the agreed plan: the pure matcher helpers and their unit tests, without wiring them into `Contact.IsMatch`.
**Inferred intent:** Land the hard-to-get-right matching rules (Unicode-scalar one-edit, word selection, phone digits) under test before any behavior changes ship.

### What I did

I added [ContactMatcher.cs](/OSDevGrp.OSIntranet.Domain/Contacts/ContactMatcher.cs), an internal static class in `OSDevGrp.OSIntranet.Domain.Contacts`. It exposes `IsNameMatch`, `IsEmailMatch`, and `IsPhoneMatch`. Private helpers handle trimming and NFC normalization, word selection over runs of letters and combining marks, a `Rune`-based one-edit check (substitution, adjacent swap, insertion, deletion), and phone digit extraction.

I added three test files under [Contacts/ContactMatcher/](/OSDevGrp.OSIntranet.Domain.Tests/Contacts/ContactMatcher/): `IsNameMatchTests.cs`, `IsEmailMatchTests.cs`, and `IsPhoneMatchTests.cs`. They use the PRD's examples. The Domain project already exposes internals to its test assembly, so no project changes were needed.

### Why

The PRD requires Unicode-scalar edit semantics, which the rejected F23.StringSimilarity package does not provide. Building the helpers in isolation lets the rules be tested directly, and keeps main green while the wiring slice is still pending.

### What worked

- The `Rune`-based one-edit check passes the supplementary-plane substitution and swap cases that the package failed.
- Using `Rune.ToUpperInvariant` per rune keeps case matching culture-independent and avoids string-length changes.
- Running the filtered test command first gave a fast loop: 37 tests passed on the first run after build.

### What didn't work

- My first `dotnet build --no-incremental` piped through `grep` in the same command as a full `dotnet test --no-build` hung. The shell showed no output for roughly 10 minutes, so I stopped it with `stop_bash` and ran the test command on its own instead. The rerun completed in about a minute.
- My first draft of the single-word check counted only word runes. A query such as `-Andrs` would have been treated as one word and allowed a typo match against `Anders`. I caught it on review and changed the check to require that every rune of the query is a word rune. The `-Andrs` case is now a test.

### What I learned

- In this repo, the Domain unit suite takes about 10 minutes for 2680 tests, so filtered runs are the practical inner loop.
- `Rune.IsWhiteSpace` covers Unicode spaces such as U+00A0, so the phone rule's "ignore Unicode whitespace" maps directly onto it.

### What was tricky

- The PRD says combining marks count as word characters but not toward the four-letter minimum. The minimum therefore has to count letter runes separately from word runes. The `q\u0301zx` case depends on this.
- The name rule has two layers: a literal substring check on the whole display name, then a typo check that only applies to single-word queries against display-name words with at least four letters.

### What warrants review

- [ContactMatcher.cs](/OSDevGrp.OSIntranet.Domain/Contacts/ContactMatcher.cs): `IsWithinOneSubstitutionOrSwap` and `IsWithinOneDeletion`. Check the index arithmetic at the first mismatch and the swap condition.
- `IsSingleWordEligibleForTypoTolerance`: the query must consist only of word runes, have exactly one word, and have at least four letters.
- `TryGetPhoneDigits`: one leading `+` is stripped, whitespace and `(`, `)`, `-` are skipped, and any other rune makes the value ineligible.

### Future work

- Wire the helpers into `Contact.IsMatch` and remove the regex. Add domain `IsMatch` tests, query-handler tests, and caller regression tests in the same change, as the PRD requires.

## Step 2: Close the email gap and the phone-prefix question

**Author:** main

### Prompt Context

**Verbatim prompt:** I sse we handle name and phone in @ContactMatcher.cs but not email. Did we forget this?
**Interpretation:** The email rule from the PRD was missing from the matcher core, since the step plan had listed only name and phone helpers.
**Inferred intent:** Make sure every field rule in the shared matcher exists before the wiring slice.

Follow-up prompt: "Any open items in this iteration?" and then "3. it should be allowed" (answering whether whitespace after a leading `+` is accepted in a phone number).

### What I did

I added `IsEmailMatch` to [ContactMatcher.cs](/OSDevGrp.OSIntranet.Domain/Contacts/ContactMatcher.cs). It trims the query and performs an ordinal, case-insensitive literal substring match with no typo tolerance. I added [IsEmailMatchTests.cs](/OSDevGrp.OSIntranet.Domain.Tests/Contacts/ContactMatcher/IsEmailMatchTests.cs) with the `ann+sales@` and `ann.sales@` cases, plus two name cases for a literal `[`. I added the phone case `+ 12-34` to [IsPhoneMatchTests.cs](/OSDevGrp.OSIntranet.Domain.Tests/Contacts/ContactMatcher/IsPhoneMatchTests.cs). I also marked the five iteration A todos done in the session database.

### Why

The PRD defines the email rule as part of the shared matcher, and the step plan had dropped it. Without it, the wiring slice would have had no email helper to call. The phone question was an open PRD ambiguity, and the answer (allow whitespace after the `+`) matches the rule that ignores Unicode whitespace.

### What worked

- The email helper needed no new machinery. The `+`, `.`, and `@` cases are plain substring checks, so the PRD's punctuation rule holds by construction.
- The phone behavior already matched the answer. Adding a test locked it in without a code change.
- The full Domain unit suite passed: 2680 of 2680 before the phone test addition, and 38 of 38 matcher tests after it.

### What didn't work

Nothing failed in this step. The only issue was the omission of the email rule, which I found by reviewing the plan against the PRD.

### What I learned

- The step plan and the PRD can drift. Checking each PRD acceptance criterion against the code, rather than the plan's step list, is what surfaced the gap.

### What was tricky

- The PRD leaves open whether a space may follow a leading `+`. Treating it as allowed means the `+` is stripped first and whitespace is then ignored, so `+ ()-` still has no digits and is ineligible.

### What warrants review

- [ContactMatcher.cs](/OSDevGrp.OSIntranet.Domain/Contacts/ContactMatcher.cs): `IsEmailMatch` trims only the query, as the PRD specifies. The stored address is matched as-is.
- The phone test `+ 12-34` documents the decision that whitespace after a leading `+` is allowed.

### Future work

- The git index had the four new files staged (`A`). I did not run `git add`, so this needs confirmation before any commit.
- Iteration C: wire `IsNameMatch`, `IsEmailMatch`, and `IsPhoneMatch` into `Contact.IsMatch`, remove the regex, and add domain, query-handler, and caller regression tests.
