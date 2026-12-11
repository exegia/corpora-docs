# Reading & Browsing (https://docs.exegia.co/project/02-reading-and-browsing)

> Depends on [Brief 00](/project/00-foundations-and-design-language) and [Brief 01](/project/01-application-shell-and-multi-split-workspace), and renders inside a pane. It is the most-used surface, so treat it as the hero.

## At a glance [#at-a-glance]

- Shows a corpus's **passages**, navigated by its **sections** (book → chapter → verse, Surah → Ayah, page).
- Every word is a **node**. Clicking it starts a lookup ([Brief 03](/project/03-contextual-lookup-panel)).
- Multi-script and RTL are first-class. Long corpora stay smooth.

## User stories [#user-stories]

- Open any installed or imported corpus and read it comfortably.
- Navigate by structure: verses, surahs, table of contents or pages.
- Jump straight to a reference ("John 3:16", "Surah 2:255").
- Adjust font, size, spacing, margins and theme.
- Toggle interlinear and original-language display, and read RTL text correctly.
- Have my place remembered, with easy back and forward.
- *For imported corpora:* check extracted text against the original file.

## Structure [#structure]

- The reader lives in a **pane** ([Brief 01](/project/01-application-shell-and-multi-split-workspace)). Several readers can run side by side.
- **Section navigator:** an outline of the corpus's own sections. Never assume one versification scheme.
- **Reference jump:** a quick input, also reachable from the command palette.
- **Running header:** current reference, corpus and content version ([Brief 04](/project/04-library-and-content-management)).

## Key screens [#key-screens]

- **Reading surface:** a centered column at a comfortable line length. Section markers stay quiet. The header shows the current reference, and progress is subtle.
- **Markers:** verse and section numbers are present but low-key. Clicking selects the passage and opens the lookup ([Brief 03](/project/03-contextual-lookup-panel)).
- **Word popover:** a small inline popover for the selected word, with a quick gloss and "Open in context panel". It must dismiss cleanly.
- **Section navigator:** slide-in or docked, a collapsible tree, current position highlighted, type to filter.
- **Typography popover:** reading typeface vs. original-language typeface, size, spacing, column width, theme, density. Previews live.
- **Interlinear mode:** the original with an aligned translation, either interlinear or parallel, correct in both RTL and LTR.
- **Non-verse texts** (papers, prose, PDFs): sections, footnotes, and page references instead of verses.
- **Source view (imported corpora):** open the original page or file next to the extracted text, so readers can verify it.

## Multi-script & RTL [#multi-script--rtl]

- Correct letter shaping and fonts for Hebrew and Arabic, the right base direction per corpus, and mixed-direction runs (a Latin citation inside Hebrew).
- Interlinear stays readable in both directions.
- Selection, cursor and verse clicks behave correctly in RTL.

## Components [#components]

Text renderer (virtualized) · section marker · running header + progress · section navigator · reference jump · word popover · typography popover · interlinear renderer · footnote/apparatus marker · source view

## Keyboard [#keyboard]

Next/previous section · jump to reference · open navigator · toggle original language · text size · typography popover. Click places the cursor; drag selects a span. The last position per corpus is restored on reopen.

## Edge cases [#edge-cases]

- **No verse structure** (papers) vs. dense versification.
- **Versification differences:** the reader follows each corpus's own sections.
- **No original-language data:** hide the toggle, or offer a download ([Brief 04](/project/04-library-and-content-management)).
- **Large corpora:** smooth scroll and instant jumps.
- **Partial content:** show what's available and mark what isn't.
- **Imported corpus with known extraction problems:** mark the affected passages and link to the review report ([Brief 04](/project/04-library-and-content-management)).
- **Content version changed while reading:** offer to reload; don't swap the text silently.

## Open questions [#open-questions]

- Parallel reading inside the reader, or leave it all to panes ([Brief 01](/project/01-application-shell-and-multi-split-workspace)) and diff ([Brief 05](/project/05-version-diff-compare))?
- How are the source's own footnotes told apart from app context ([Brief 03](/project/03-contextual-lookup-panel))?
- Pagination, continuous scroll, or the user's choice?
