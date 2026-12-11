# AI Assistance (https://docs.exegia.co/project/08-ai-assistance)

> Depends on [Brief 00](/project/00-foundations-and-design-language), [Brief 03](/project/03-contextual-lookup-panel), [Brief 06](/project/06-notes-and-lists) and [Brief 07](/project/07-community-comments-and-threads). AI assists and never decides. This brief defines the trust rules every AI feature shares.

## At a glance [#at-a-glance]

Four AI features:

1. **Semantic search** across passages and their related context.
2. **Fact-check assist** for community comments. It cites sources and gives no verdicts.
3. **Note organization** (the interaction is in [Brief 06](/project/06-notes-and-lists)).
4. **Import assist:** reviewing conversion findings and proposing fixes for hard text such as OCR'd historical scripts ([Brief 04](/project/04-library-and-content-management)).

Every AI output is **sourced, labeled, editable and dismissible**.

## Monetization (decided) [#monetization-decided]

- All AI features are paid. Everything non-AI is free ([Brief 00](/project/00-foundations-and-design-language)).
- Reference lookup and keyword search stay free. Only the semantic layer is gated.
- **Locked state:** explains what the feature does and how to unlock it. It never blocks free features.
- Entitlement belongs to the account ([Brief 09](/project/09-accounts-profiles-and-roles)).

## User stories [#user-stories]

- Search by reference, keyword, or a plain-language question.
- See results that respect what I have installed, with citations.
- Get sourced help checking a comment's factual claims.
- Get help organizing my notes without losing control.
- Always know when something is AI, and be able to dismiss it.

## Structure [#structure]

- **Command palette + search** (from [Brief 01](/project/01-application-shell-and-multi-split-workspace)): references, keywords and questions in one input.
- **Fact-check** is an opt-in action on community cards ([Brief 07](/project/07-community-comments-and-threads)).
- **Note organization** lives in Notes ([Brief 06](/project/06-notes-and-lists)).
- **Import assist** lives in the import job view ([Brief 04](/project/04-library-and-content-management)).

## Key screens [#key-screens]

- **Search:** one input. Results are grouped by type (primary text, scholarship, notes, community). Each result shows attribution and relevance. Semantic ranking is labeled.
- **Result card:** snippet, exact reference, attribution chip, "Open in pane".
- **AI answer** (optional): a labeled layer above the results, with inline citations. Dismiss it to see the raw results.
- **Fact-check card:** claims checked, what the sources say, confidence, links. Phrased as "Here's what the sources say", never true/false.
- **Proposal review** (notes and import): a preview of proposed changes with a one-line rationale. Accept, partially accept or reject, then undo.

## Trust language (defined once) [#trust-language-defined-once]

- **Label:** the same "AI-generated" treatment everywhere ([Brief 00](/project/00-foundations-and-design-language)).
- **Source:** factual claims cite installed sources. No unsourced assertions.
- **Humility:** state confidence honestly. On contested theology, show the range of views; don't judge doctrine.
- **Dismissible:** any AI output can be closed, revealing the raw data underneath.
- **Scope honesty:** AI works only from what is available, and says when it lacks sources.
- **Source text is protected:** AI may propose a reading. Only a person can approve it. The original wording stays archived and is never rewritten.

## Fact-check rules [#fact-check-rules]

- Check **factual or historical** claims only. **Interpretive** claims get perspectives, not checks.
- Never pass a moral or doctrinal verdict on a person's belief.
- Frame it as help for the reader's own judgment.

## Components [#components]

Search input + palette · grouped results + result card · AI answer layer · fact-check card · proposal review (shared with [Brief 06](/project/06-notes-and-lists)) · AI label + citation chip · locked-state card

## Keyboard [#keyboard]

Open palette · switch result groups · open in pane · fact-check the focused comment · dismiss AI. Literal matching shows first; semantic interpretation is a clearly separate step.

## Edge cases [#edge-cases]

- **No sources:** say so and offer downloads ([Brief 04](/project/04-library-and-content-management)).
- **Offline:** state which features work locally and which need a connection.
- **Low confidence:** "Inconclusive", and what's missing.
- **Conflicting sources:** show the range.
- **Not purchased:** locked state, with free search right beside it.
- **Entitlement lapses:** AI re-locks cleanly. Notes and data stay.

## Open questions [#open-questions]

- AI pricing: subscription, one-time or hybrid? Metered or unlimited?
- Which models run on-device and which are hosted? This affects privacy and offline use.
- Synthesized answers in v1, or attributed retrieval only?
- Consent rules for using notes and comments with AI ([Brief 09](/project/09-accounts-profiles-and-roles))?
