# Diary: Refine the contact birthday display requirements

This session refined the domain-service and HTTP requirements for contact birthday displayers. No application code was changed.

## Step 1: Define the shared builder and its consumers

**Author:** main

### Prompt Context

**Verbatim prompt:** Lets refine [PRD.md](vscode-remote://wsl%2Bubuntu/home/os/osdevgrp/OSDevGrp.OSIntranet.Applications/tasks/2026-12-14-contact-dynamic-texts/PRD.md)

**Interpretation:** Resolve the open design decisions in the contact dynamic-texts PRD before implementation.

**Inferred intent:** Reuse the same birthday formatting in contact detail and upcoming birthdays without weakening the existing eligibility rules.

### What I did

I reviewed the current features, response types, accounting builder, and prior contact query diary. I updated [/tasks/2026-12-14-contact-dynamic-texts/PRD.md](../../tasks/2026-12-14-contact-dynamic-texts/PRD.md) to specify one shared `IContactTextsBuilder`, four nullable birthday displayers in independent date-and-age pairs, and integration into both features in one slice. Contact detail exposes the resulting texts alongside the raw contact and always includes the three birthday labels in `StaticTexts`.

### Why

Missing birthday data is legitimate in a detail response, but an upcoming birthday entry is only useful when both dates and ages are available and valid.

### What worked

Separating the builder's formatting responsibility from the feature's filtering responsibility preserved the existing upcoming birthday behavior without requiring a second builder.

### What didn't work

No commands failed. The original draft counted five displayers and left the detail integration unsettled; the revised criteria specify four displayers and both consumers.

### What I learned

The detail response needs a non-null texts object even when neither birthday pair is available. The response-level labels are independent of whether the corresponding values exist.

### What was tricky

The shared interface must allow missing displayers without making the four displayers on a valid upcoming birthday entry nullable.

### What warrants review

Check that the criteria distinguish contact detail's nullable pairs and unconditional labels from upcoming birthdays' required pairs and unchanged skip rule.

### Future work

Implement both feature integrations and run the solution build and focused contact unit tests specified in the PRD.

## Step 2: Separate HTTP mapping from formatting and document the safeguards

**Author:** main

### Prompt Context

**Verbatim prompt:** Let update this PRD

**Interpretation:** Update the BFF contacts PRD to expose the shared birthday displayers in the detail HTTP response, then clarify the boundary and mitigate the remaining risks raised in follow-up.

**Inferred intent:** Give the future UI localized birthday values without duplicating formatting or changing the list response.

### What I did

I updated [/tasks/2026-12-11-expose-bff-contacts/PRD.md](../../tasks/2026-12-11-expose-bff-contacts/PRD.md) to define independently nullable `birthday` and `upcomingBirthday` objects for detail and the same nested displayer shape with both objects required for upcoming birthdays. I kept list items unchanged and added HTTP test criteria for missing data. In the dynamic-texts PRD, I assigned DTO mapping and serialization to the BFF contacts PRD and documented the constructor and age-formatting safeguards. A targeted repository search found one construction site for each affected response type. No build or tests were run for these documentation changes.

### Why

Keeping HTTP mapping separate lets the domain-service slice ship without changing serialized responses. The HTTP slice can then reuse its results instead of formatting dates and ages again.

### What worked

One nested birthday shape works for both endpoints. Nullability belongs on the outer pair, while both displayers are required whenever the pair is present.

### What didn't work

No commands failed. The previous HTTP acceptance criteria described `age` both as a value displayer and as a raw `ushort`; the revised criteria use the displayer consistently in the BFF contract.

### What I learned

`Age` is a label, while `AgeAndYears` is a parameterized value template. Resolving the template as a response-wide static label would omit its required age argument.

### What was tricky

The constructor changes are safe only if callers move together and existing readable properties retain their semantics. Likewise, tests need distinct current and upcoming ages to catch accidental reuse of one formatted value.

### What warrants review

Verify the HTTP mapping with both, either, and neither birthday pair present. In the domain-service slice, use the Danish age template to test the two distinct ages and confirm that the upcoming birthdays feature still skips incomplete or out-of-range entries.

### Future work

Apply and verify the domain-service changes first. Map the results and verify serialized response shapes when implementing the BFF HTTP contract.
