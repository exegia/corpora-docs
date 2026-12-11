# Version Diff / Compare (https://docs.exegia.co/project/05-version-diff-compare)

> Depends on [Brief 00](/project/00-foundations-and-design-language), [Brief 01](/project/01-application-shell-and-multi-split-workspace), [Brief 02](/project/02-reading-and-browsing) and [Brief 04](/project/04-library-and-content-management).

## At a glance [#at-a-glance]

- Compare two **editions** (KJV vs. NIV, two manuscript traditions) or two **content versions** of one corpus (what changed in an update).
- Units align by section (verse, ayah, paragraph). Differences show at word level.
- When alignment is uncertain, say so. Never invent a correspondence.

## User stories [#user-stories]

- Pick two versions and see how they differ.
- Word- and phrase-level highlights.
- Side-by-side or inline.
- Both sides stay aligned while I scroll.
- It works when versification differs.
- Act on a difference: note it, look it up, discuss it.

## Structure [#structure]

- A diff runs in a **pane** ([Brief 01](/project/01-application-shell-and-multi-split-workspace)) or a 2-up preset.
- Both versions must be installed. A missing one routes to the Library ([Brief 04](/project/04-library-and-content-management)).
- Alignment maps sections first, then diffs the words inside each aligned pair.

## Key screens [#key-screens]

- **Selector bar:** Version A / Version B (limited to the same work, or versions of the same corpus), a swap button, and a mode toggle.
- **Side by side:** two columns, row-aligned units, highlighted spans, a legend, synced scroll.
- **Inline:** one merged column showing additions, removals and substitutions. Calm academic styling, not loud colors.
- **Alignment bridges:** connectors for splits, merges and renumbering. Unmatched units are marked as unmatched.
- **Navigator:** next/previous difference, plus an overview scrollbar showing where differences cluster.
- **Per-difference actions:** note · look up · thread · copy both readings.

## Alignment rules [#alignment-rules]

- Match section IDs first; diff words inside each match.
- **Versification mismatch:** handle splits, merges, renumbering and one-sided content explicitly.
- **Loose parallels** (paraphrase, reordering): best effort, low-confidence matches flagged.
- **Mixed scripts:** each side keeps its own direction (RTL/LTR).

## Components [#components]

Diff pane · selector bar · aligned two-column renderer · inline renderer · highlight styles + legend · alignment bridges · unmatched markers · difference navigator · action menu

## Keyboard [#keyboard]

Next/previous difference · toggle mode · swap · jump to reference (both sides follow). Sync is on by default and can be turned off briefly.

## Edge cases [#edge-cases]

- **One version missing:** prompt to get it.
- **No usable alignment:** explain why and offer plain side-by-side reading.
- **Very large works:** virtualize and compute differences as the user scrolls.
- **Whitespace or punctuation only:** a toggle to ignore or show these.

## Open questions [#open-questions]

- Strictly two-way in v1, or more?
- Where does alignment data come from: precomputed mappings, on-device diffing, or AI-assisted ([Brief 08](/project/08-ai-assistance))?
- Does original vs. translation belong here or in interlinear reading ([Brief 02](/project/02-reading-and-browsing))?
