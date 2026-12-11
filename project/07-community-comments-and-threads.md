# Community Comments & Discussion Threads (https://docs.exegia.co/project/07-community-comments-and-threads)

> Depends on [Brief 00](/project/00-foundations-and-design-language), [Brief 01](/project/01-application-shell-and-multi-split-workspace), [Brief 02](/project/02-reading-and-browsing), [Brief 03](/project/03-contextual-lookup-panel) and [Brief 09](/project/09-accounts-profiles-and-roles). It must never be mistaken for authoritative scholarship.

## At a glance [#at-a-glance]

- Comments and threads anchor to a reference or to another comment.
- **Off by default.** When it is off, reading shows no community chrome at all.
- Verified scholars can **moderate**, and can **correct** factual claims. Corrections are attributed and additive.

## User stories [#user-stories]

- See other users' comments, if I opt in.
- Tell community content from scholarship at a glance.
- Start a thread on a verse or a comment, and reply.
- See each author's role (community, writer, scholar, theologian).
- *As a verified scholar:* moderate comments and correct wrong facts.
- *As a reader:* see when a claim was corrected, and by whom.

## Structure [#structure]

- Comments appear mainly as an opt-in layer in the context panel ([Brief 03](/project/03-contextual-lookup-panel)).
- Threads open in a **discussion pane** next to the text ([Brief 01](/project/01-application-shell-and-multi-split-workspace)).
- **Comment:** body, anchor, author + role, timestamps, thread, reactions/flags, moderation state, correction state (*none · corrected · disputed*).
- **Thread:** root anchor, ordered replies, participants.

## Moderation & correction (decided) [#moderation--correction-decided]

| Action | Who | Effect |
| --- | --- | --- |
| Flag / report | Everyone | Sends the comment for review |
| Moderate | Verified scholars and professionals | Hide or remove for guideline violations. The state is shown, never erased. |
| Correct | Verified scholars and professionals | Attaches an attributed correction. The original stays readable. |

- Corrections cover **factual or historical** claims only. Interpretation is shown as plurality.
- Every action is attributed and auditable.

## Key screens [#key-screens]

- **Community card:** author + role badge, time, body, reply count, reactions, "Open thread". An optional AI fact-check can attach ([Brief 08](/project/08-ai-assistance)).
- **Start a thread:** "Discuss this passage" from a selection, or "Reply" from a comment. The anchor is prefilled.
- **Thread view:** root anchor at the top, nested replies, role badges, composer at the bottom. Sort by time or relevance.
- **Correction card:** sits under the original. Shows who corrected (with verified badge), what was corrected, and sources. It reads as scholarly annotation, not punishment.
- **Correction composer** (verified only): select a comment → write the correction → cite sources from the library.
- **Moderation states:** "Under review" and "Removed" are shown honestly, so threads and notes don't break.

## Components [#components]

Community card · opt-in toggle · thread composer · discussion pane · reactions/flag · moderation tools · correction card · correction composer · moderation-state markers · role badge (shared with [Brief 09](/project/09-accounts-profiles-and-roles))

## Keyboard [#keyboard]

Toggle community layer · start a thread from a selection · reply · move between replies · flag. Reply and mention notifications follow [Brief 09](/project/09-accounts-profiles-and-roles).

## Trust [#trust]

- Never blur authority. Community content is separate in both look and structure.
- A role badge signals a credential, not infallibility.
- Design for civility: reporting, cooldowns, a guidelines link. Avoid heavy-handed censorship.
- Be transparent: when something is removed, explain it. Don't let it vanish.

## Edge cases [#edge-cases]

- **No comments yet:** "Be the first to discuss."
- **Removed comment with replies or anchored notes:** keep the thread intact and mark the gap.
- **Offline:** read from cache. New posts queue and the state is shown.
- **Spam:** reporting and rate limits.
- **Corrected comment later edited:** flag the correction as possibly stale for re-review.
- **Disputed correction:** a "Disputed" state and replies, not an edit war. The issuing scholar or a higher moderator can reverse it.

## Open questions [#open-questions]

- Is there a staff or admin tier above scholars?
- Are threads public, or can they be scoped to groups or study circles?
- How do reactions affect ordering without becoming a popularity contest?
- What is the appeal path for moderation decisions?
