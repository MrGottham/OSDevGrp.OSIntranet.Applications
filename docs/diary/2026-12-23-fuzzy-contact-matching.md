# Diary: Typo-tolerant contact search

The [PRD](../../tasks/2026-12-23-fuzzy-contact-matching/PRD.md) calls for evaluating F23.StringSimilarity before adding a dependency to the shared contact matcher.

## Step 1: Evaluate F23.StringSimilarity

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets evaluate the package like you recommend

**Interpretation:** Check the latest stable package's license, .NET compatibility, and name edit semantics before changing the matcher.

**Inferred intent:** Make an evidence-based decision about the dependency without changing search behavior in this iteration.

### What I did

I checked [F23.StringSimilarity 7.0.1 on NuGet](https://www.nuget.org/packages/F23.StringSimilarity/7.0.1) and the restored package metadata. I ran `dotnet run --file /home/os/.copilot/session-state/34a40e86-e80c-4896-934b-26130aeb3a81/files/FuzzyContactPackageProbe.cs` with SDK 11.0.101. The temporary file-based app targeted `net11.0` and loaded the 7.0.1 assembly. It compared `OptimalStringAlignment.Distance` and `Damerau.Distance` with a threshold of one after NFC normalization, invariant case conversion, and Unicode-scalar word selection. I left the production projects and PRD unchanged.

### Why

Both algorithms handle an adjacent swap, but framework compatibility alone does not establish that one edit means one Unicode letter.

### What worked

The package declares the MIT license and ships a `.NET Standard 2.0` assembly. Both algorithms passed 22 of 24 name cases, including all name examples in the PRD, all four edit types, both NFC directions, word separators, minimum letter counts, and literal matching.

### What didn't work

The probe exited with status 1 and reported `FAIL supplementary letter substitution: expected=True; OSA=False; Damerau=False` and `FAIL supplementary letter swap: expected=True; OSA=False; Damerau=False`. For the swap `Distance("A\U00010400BC", "\U00010400ABC")` both returned 2 instead of 1. Substituting `\U00010400` with `\U0001E900` before `ABC` also failed the one-edit threshold with both algorithms.

### What I learned

Both tested APIs measure edits in UTF-16 code units rather than Unicode scalar values. NFC and scalar-aware word selection do not fix that difference in the distance calculation.

### What was tricky

The Danish examples alone do not expose this mismatch: their letters are in the Basic Multilingual Plane and occupy one UTF-16 code unit each.

### What warrants review

Do not adopt the package as-is if edits are meant to operate on Unicode letters rather than UTF-16 code units. Keep the two failing examples as regression tests for the shared matcher.

### Future work

Use a small, bounded one-edit check over `Rune` values for the name-only fallback. Leave the literal name, email, and phone behavior in the next implementation slice.
