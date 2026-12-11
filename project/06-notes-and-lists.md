# Notes & Lists (with AI organization) (https://docs.exegia.co/project/06-notes-and-lists)

> Depends on [Brief 00](/project/00-foundations-and-design-language), [Brief 01](/project/01-application-shell-and-multi-split-workspace), [Brief 02](/project/02-reading-and-browsing) and [Brief 03](/project/03-contextual-lookup-panel).

## At a glance [#at-a-glance]

- Notes anchor to a **reference**: the exact text at a specific content version. They survive corpus updates honestly.
- Notes group into **lists**.
- AI can suggest how to organize them. The user decides, and can always undo.

## User stories [#user-stories]

- Anchor a note to a verse, a span or a comment.
- Write free-form notes with light formatting.
- Organize notes into lists.
- Let AI suggest lists when I create a note, or when I ask.
- See why AI suggested something, and undo it.
- Find notes fast and jump back to the text.

## Structure [#structure]

- A **Notes** destination in the rail, plus a **notes pane** for writing beside the text.
- **Note:** body, anchors, tags, lists, created/updated. Private by default.
- **List:** name, description, notes, AI-grouping metadata if any.
- Anchored notes appear as margin markers in the reader ([Brief 02](/project/02-reading-and-browsing)) and as actions in the context panel ([Brief 03](/project/03-contextual-lookup-panel)).

## Key screens [#key-screens]

- **Create:** selection → quick composer prefilled with the reference and quote.
- **Notes pane:** notes for this text or all notes. Each shows reference, snippet, preview, tags and list.
- **Notes destination:** search; filter by tag, list, tradition or date; lists in a sidebar.
- **Note detail:** editor, anchors with jump links, tags, lists.
- **AI organization:**
  - *On create:* a dismissible chip ("Add to list X?"). Never files a note silently.
  - *On demand:* "Organize" shows a preview of proposed changes. Accept all, some or none.
  - Every AI grouping is labeled, explained in one line, and undoable.

## AI rules [#ai-rules]

1. **Suggest, never take over.** The user confirms every change.
2. **Reviewable.** Show what moves where, and why, before applying.
3. **Reversible.** One-step undo. Manual structure is never destroyed.
4. **Labeled.** AI-made lists stay marked until the user adopts them.
5. AI organization is paid ([Brief 00](/project/00-foundations-and-design-language)). Notes and lists are free. The mechanics live in [Brief 08](/project/08-ai-assistance).

## Components [#components]

Note composer (popover + full editor) · note card · Notes destination · list · in-text marker · AI suggestion chip · reorganization preview with accept/partial/reject + undo

## Keyboard [#keyboard]

New note from selection · open notes pane · search notes · jump to anchor · organize · accept/undo a suggestion. Jumping to an anchor opens it in a pane and highlights the text.

## Edge cases [#edge-cases]

- **Source removed:** the note stays, marked "Source unavailable", with a download action ([Brief 04](/project/04-library-and-content-management)).
- **Corpus updated:** if the quoted text still matches, keep the anchor. If not, mark it **stale** and show the old quote. Never move an anchor silently.
- **Anchored comment removed or corrected** ([Brief 07](/project/07-community-comments-and-threads)): keep the note, mark the anchor, and show the correction.
- **Large collections:** fast search and virtualized lists.
- **Manual vs. AI structure:** manual always wins.

## Open questions [#open-questions]

- Do notes sync across devices, and can they be shared ([Brief 09](/project/09-accounts-profiles-and-roles))?
- Can a note become a public contribution ([Brief 07](/project/07-community-comments-and-threads))?
- Images and diagrams in notes for v1?
