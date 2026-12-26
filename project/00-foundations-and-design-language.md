# Foundations & Design Language (https://docs.exegia.co/project/00-foundations-and-design-language)

> **Read first.** Every other brief builds on this one and links back instead of repeating it.

## At a glance [#at-a-glance]

- **Corpora** (by Exegia) is a desktop app for comparative study of religious and secular texts.
- It treats primary texts, translations, scholarship and community discussion as one linked knowledge base.
- Central UX rule: **progressive disclosure**. A newcomer sees a clean page. An expert can open the full apparatus.

## Audience [#audience]

| Reader               | Wants                                                                          |
| -------------------- | ------------------------------------------------------------------------------ |
| Lay reader           | Comfortable reading; depth only when curious                                   |
| Student / clergy     | Cross-references, original languages, notes, comparison                        |
| Scholar / theologian | Dense apparatus, citation rigor, saved workspaces, authoritative contributions |

## Corpus scope [#corpus-scope]

- **Scripture:** Bible (many translations), Quran (Surah/Ayah), Tanakh, Book of Mormon, Septuagint, Targums.
- **Reference:** lexicons (Hebrew/Greek/Aramaic), commentaries, Church Fathers, historians, Apocrypha, papers.
- **Secular texts:** general reading mode.
- **Your own sources:** EPUB, TEI or PDF files, converted into corpora on your machine ([Brief 04](/project/04-library-and-content-management)).

Every brief must handle **right-to-left scripts**, **interlinear display**, **versification differences** and **non-verse structures** (paragraphs, pages).

## Glossary [#glossary]

Use these terms in the UI and in every brief.

| Term | Meaning |
| --- | --- |
| Corpus | One text collection, stored as a Text-Fabric archive (`.corpus`) |
| Section | A navigable unit: book, chapter, verse, surah, page |
| Passage | The text of a section, as shown to the reader |
| Node | Any addressable unit in a corpus (word, phrase, verse) with its features |
| Feature | Data attached to a node, such as lemma, morphology or gloss |
| Content version | An imported state of a corpus's text. Each one is immutable and checked by hash |
| Metadata revision | A change to title, description, language or visibility. It does not touch the text |
| Reference | A stable pointer to text: work, edition, revision and the exact quote |

## Design language [#design-language]

The target feel: a modern scholarly reading room. Think university-press seriousness, a well-set book, and a precise productivity tool. References: Logos, Zotero, Obsidian, critical editions.

**Principles**

1. **Reading comes first.** Chrome stays quiet. The text is the hero.
2. **Typography is the design.** Type, not color or ornament, carries the look.
3. **Restraint.** Neutral palette, whitespace, hairline rules, few accents.
4. **Provenance is always visible.** Source and authority read at a glance.
5. **Neutral across traditions.** No choice favors one tradition's framing.
6. **AI assists, never rules.** It is always sourced, labeled and dismissible.

**Type**

- Serif for reading; humanist sans for UI and metadata.
- Hebrew and Arabic get the same care as Latin. RTL is a first-class layout, not a patch.
- Two densities: **Comfortable** (reading) and **Compact** (apparatus).

**Color & layering**

- Paper/ink base. Light and dark themes; dark stays readable (not pure black).
- One restrained accent for interactive elements.
- **Content-layer language**, defined once here and reused everywhere: primary text · authoritative scholarship · community · AI-generated.
- Color roles are shared between the desktop and web components (`corpora-ui`), so both apps look the same.

**Logo**

- The mark is a clay tablet with three wedge strokes cut out of it. The surface shows through the strokes.
- Gold `#CA8900` on light surfaces, bright gold `#FFB71E` on dark ones.
- The wordmark is lowercase "corpora", black on light and white on dark. Use the outlined SVG and never set it in a font.
- Documentation sites use the badge version, with "docs" in a rounded badge under the wordmark.
- Its tilt is part of the drawing. Keep it unrotated and in one flat color.

## Technical frame [#technical-frame]

| Layer | What it is | Design impact |
| --- | --- | --- |
| Desktop app | Native Rust app built on GPUI (`gpui-corpora`) | Native window, menus and keyboard norms on macOS, Windows and Linux. It is an application, not a website. |
| Web companion | React app (`corpora-web`) with the shared `corpora-ui` components | The same components and tokens as desktop |
| Local sidecar | `corpora` CLI, runs beside the app | Conversion and validation run on the user's machine. The UI shows job progress and results. |
| Core | Converters (TEI, EPUB, PDF), validators, corpus reader | Results are verdicts with reasons. Design for "valid" and "not valid, here's why". |
| API | `api.exegia.co/v1`, with sign-in via Supabase | Owns accounts, corpus records, visibility and versions |
| Storage | Corpus files on Hugging Face; one private repository per corpus | A "public" corpus is readable through the app. The storage stays private. |

Constraints:

- **Offline-first.** The library is local. Sync and community add on top.
- **Large corpora.** Virtualized long documents, fast local search, responsive panes.
- **Source text is never rewritten.** Validators and AI may report or propose. They never edit the archived wording silently.

Developer docs: [docs.exegia.co](https://docs.exegia.co).

## Cross-cutting requirements [#cross-cutting-requirements]

Every brief covers its own part of each of these:

- **States:** empty, loading, partial, offline, error, "available to download", and "job running".
- **Keyboard-first:** every primary action has a shortcut; the command palette is the global accelerator.
- **Accessibility:** contrast, focus order, screen-reader labels, reduced motion, RTL.
- **Trust:** contested theology, moderation, AI humility and attribution, handled with care.

## Decided policies [#decided-policies]

**Monetization: free by default**

- Content is free or paid **by license**. Open and public-domain works are free. Commercially licensed works are paid ([Brief 04](/project/04-library-and-content-management)).
- **AI features are paid**, including AI-capable content ([Brief 08](/project/08-ai-assistance)).
- **Plugins are paid** ([Brief 10](/project/10-plugin-system)).
- **Everything else is free:** reading, notes, non-AI search, diff, community, import.
- Purchases attach to the account and follow it to every device. Nothing charges twice. No paywall nags on free features ([Brief 09](/project/09-accounts-profiles-and-roles)).

**Moderation: verified scholars correct facts**

- Verified scholars and professionals can moderate, and can add **attributed corrections** to factual claims ([Brief 07](/project/07-community-comments-and-threads)).
- A correction never replaces the original. Both stay visible.
- Interpretation and theology are shown as plurality, never overruled.
- Only **verified** roles get these powers. Everyone can flag.

## Deliverables (per brief) [#deliverables-per-brief]

1. Scope and user stories
2. Where it lives in the shell
3. Annotated user flows
4. Wireframe descriptions (layout, hierarchy, states)
5. Component inventory (new + reused)
6. Interaction and keyboard model
7. Edge cases and failure states
8. Open questions

## Build order [#build-order]

00 Foundations → [01 Shell](/project/01-application-shell-and-multi-split-workspace) → [02 Reading](/project/02-reading-and-browsing) → [03 Context](/project/03-contextual-lookup-panel) → [04 Library](/project/04-library-and-content-management) → [05 Diff](/project/05-version-diff-compare) → [06 Notes](/project/06-notes-and-lists) → [07 Community](/project/07-community-comments-and-threads) → [08 AI](/project/08-ai-assistance) → [09 Accounts](/project/09-accounts-profiles-and-roles) → [10 Plugins](/project/10-plugin-system)

The shell and reading come first because every other feature renders inside them.