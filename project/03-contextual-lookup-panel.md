# Contextual Lookup Panel (https://docs.exegia.co/project/03-contextual-lookup-panel)

> Depends on [Brief 00](/project/00-foundations-and-design-language), [Brief 01](/project/01-application-shell-and-multi-split-workspace) and [Brief 02](/project/02-reading-and-browsing). This is the signature interaction, so design it with the most care.

## At a glance [#at-a-glance]

- Select a word, phrase or verse. The panel shows everything related to it.
- Every selection resolves to a **node** in the corpus and a stable **reference** (work, edition, revision, exact quote).
- Results are limited to what is installed. Gaps show a way to get the content, never a dead end.

## User stories [#user-stories]

- Click a word or verse and see context for it.
- Lexical data: original word, lemma, root, morphology, glosses.
- Cross-references across corpora.
- Scholarship: modern scholars, classical commentary, Church Fathers, historians.
- Community comments, **off by default**, clearly separate.
- Act on it: open in a pane, note it ([Brief 06](/project/06-notes-and-lists)), discuss it ([Brief 07](/project/07-community-comments-and-threads)), search deeper ([Brief 08](/project/08-ai-assistance)).

## Structure [#structure]

The panel lives in the context region ([Brief 01](/project/01-application-shell-and-multi-split-workspace)) and follows the active pane's selection. It has four filterable layers:

| Layer               | Source                                                |
| ------------------- | ----------------------------------------------------- |
| 1. Lexical          | The selected node's features in the corpus            |
| 2. Cross-references | Linked passages in other corpora                      |
| 3. Scholarship      | Commentaries and papers, grouped by tradition and era |
| 4. Community        | User comments; opt-in and visually distinct           |

## Key screens [#key-screens]

- **Trigger:** a selection fills the panel. An inline mark confirms what is selected, and it stays while the user works in the panel.
- **Header:** reference + snippet, a **pin** to keep the panel while navigating, and the layer filters.
- **Context card:** an attribution chip (source, type, authority tier, era, tradition). Community cards show the author's role ([Brief 09](/project/09-accounts-profiles-and-roles)). AI items carry the AI label.
- **Density:** Comfortable shows summaries that expand. Compact shows the full apparatus.
- **Card actions:** open in pane · save to note · start thread · copy reference.

## Availability states [#availability-states]

| State | Show |
| --- | --- |
| Installed | The full card |
| Exists but not installed | A stub with the source name + a "Get" action ([Brief 04](/project/04-library-and-content-management)) |
| Does not exist | Nothing. Never imply the user is missing something. |

Make "you don't have it" and "it doesn't exist" look clearly different.

## Components [#components]

Panel host (dock/float/hide) · selection header + pin + filters · context card · community card · download stub · card action menu

## Keyboard [#keyboard]

Toggle panel · cycle layers · expand/collapse card · primary card action · toggle community layer. Pinning detaches the panel from the selection. Opening a source either replaces the active pane or opens a new one (the user sets the default).

## Trust [#trust]

- Authority tier and provenance are always visible. Community opinion never blends with scholarship.
- When sources conflict, show the range of views, not one answer.
- Attribution names a tradition without ranking it.

## Open questions [#open-questions]

- How is the related-content graph built: publisher metadata, cross-reference datasets, the reference-linking service, AI ([Brief 08](/project/08-ai-assistance)), or a mix?
- How much should the UI adjudicate conflicts, versus only presenting them?
- Default order within Scholarship: era, authority, tradition or relevance?
