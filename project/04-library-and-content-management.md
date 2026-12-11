# Library & Content Management (https://docs.exegia.co/project/04-library-and-content-management)

> Depends on [Brief 00](/project/00-foundations-and-design-language) and [Brief 01](/project/01-application-shell-and-multi-split-workspace). Every other feature reads its content from here.

## At a glance [#at-a-glance]

- Three ways in: **Catalog** (published corpora), **My Library** (owned and downloaded), **Import** (convert your own EPUB, TEI or PDF).
- Import runs on the user's machine through the local sidecar. The UI shows progress and a clear validation verdict.
- Every corpus has stable **content versions** and **visibility** (private or public). Price and ownership are visible before any commitment.

## User stories [#user-stories]

- Browse what's available and what I own.
- Download corpora: texts, translations, lexicons, commentaries, papers.
- Import my own EPUB, TEI or PDF and see whether it converted cleanly.
- See and install updates (new content versions).
- Manage storage: sizes, local vs. remote, remove safely.
- See license and attribution.
- Filter by tradition, type, language or title.
- Tell free from paid at a glance, and buy simply.

## Structure [#structure]

| View | Purpose |
| --- | --- |
| My Library | Owned, downloaded and imported corpora. Searchable, with local/remote indicators. |
| Catalog | Published corpora. Filter by tradition, type, language, source, free/paid. |
| Import | Choose a file → convert → validate → save as a private corpus |
| Downloads & jobs | Downloads, conversions and validations with progress |

**Corpus metadata:** title, description, type, tradition, language, edition, source/publisher, size, license, visibility, current content version, price/ownership state.

## Import flow [#import-flow]

1. **Choose a file:** EPUB, TEI or PDF.
2. **Convert locally:** the sidecar runs the Core converter. Show progress per job, and let it run in the background.
3. **Validate:** the corpus is loaded and checked. Show **Valid**, or **Not valid** with readable reasons.
4. **PDF:** extraction is scored. Below the quality threshold, show the review report with problems located on the page, instead of producing a weak corpus.
5. **Save:** a private corpus is created and the first content version is recorded.
6. **Publish (optional):** switch the corpus to public. Its storage stays private; readers get it through the app.

Rule: conversion never rewrites the source. The original file stays available so readers can check extracted text against it.

## Versions [#versions]

- **Content version:** a new import of the text. Immutable, checked by hash. "Update available" means a new content version exists.
- **Metadata revision:** a change to title, description, language or visibility. It never changes the text.
- Show the user which content version a pane, note or workspace is pinned to.

## Free vs. paid (decided) [#free-vs-paid-decided]

- Price follows the license: open and public-domain works are free, commercial ones are paid.
- AI-capable content and plugins are paid ([Brief 08](/project/08-ai-assistance), [Brief 10](/project/10-plugin-system)). Import is free.
- Ownership states: **free · price · owned · included in plan**.
- No dark patterns. Price shows up front, and nothing charges without an explicit purchase.
- Purchases attach to the account ([Brief 09](/project/09-accounts-profiles-and-roles)).

## Key screens [#key-screens]

- **My Library:** grid or list with type and tradition chips, a filter sidebar, search, local/remote and visibility badges. Bulk update and storage tools.
- **Catalog:** item cards with source, size, license, price/ownership and the main action. States: queued · downloading · installed · update available.
- **Item detail:** metadata, content versions, dependencies (such as a commentary's base text), license, price and what it includes, size. Actions: get, buy, update, remove.
- **Import:** a drop zone → job card (converting · validating · valid / not valid) → save.
- **Purchase:** summary (what, price, terms) → confirm → download. Owned items never ask again.
- **Storage:** total, per-item, largest items. Warn before removing anything a workspace or note uses.

## Cross-feature hooks [#cross-feature-hooks]

- [Brief 02](/project/02-reading-and-browsing) and [Brief 03](/project/03-contextual-lookup-panel) route missing content here through "Get" stubs.
- [Brief 05](/project/05-version-diff-compare) needs both versions installed and routes here when one is missing.
- [Brief 10](/project/10-plugin-system): plugins can register content sources.

## Components [#components]

Library destination (My Library / Catalog / Import) · filter sidebar · corpus card · item detail · import drop zone + job card · validation verdict (reasons list) · purchase flow · downloads & jobs manager · storage view + safe remove · update center · visibility toggle

## Keyboard [#keyboard]

Search library · filter · get/update · open detail · start import. Jobs run in the background; a global indicator shows activity without blocking reading.

## Edge cases [#edge-cases]

- **Offline:** My Library works fully. Catalog shows the last-known list and "Reconnect to browse". Downloads queue for later.
- **Failed download:** resumable, with a clear retry.
- **Import fails validation:** show the reasons, keep the source file, offer to retry or report.
- **Uncertain save** (the network dropped mid-save): show "Pending, checking…". Never retry silently or create a duplicate.
- **Dependencies:** offer to fetch a commentary and its base text together.
- **License limits:** view-only or attribution-required, shown honestly.
- **Owned but not downloaded** (new device): show Owned with a Download action, never Buy.
- **Offline purchase:** requires a connection; owned content reads offline.

## Open questions [#open-questions]

- AI pricing: one-time, subscription or both?
- Who curates the catalog, and how is source authority checked?
- Do plugins own their content lifecycle, or register into this manager?
- Publisher revenue split (a business question, flagged for product).
