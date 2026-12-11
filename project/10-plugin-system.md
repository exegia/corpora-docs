# Plugin System (https://docs.exegia.co/project/10-plugin-system)

> Depends on [Brief 00](/project/00-foundations-and-design-language), [Brief 01](/project/01-application-shell-and-multi-split-workspace) and [Brief 04](/project/04-library-and-content-management). Design it last, but plan for it from the start.

## At a glance [#at-a-glance]

- Plugins add panes, context layers, content sources and commands, **only at declared extension points**.
- Each plugin is sandboxed, declares its permissions, and shows its author.
- **All plugins are paid**, tied to the account.

## User stories [#user-stories]

- Discover, install, enable, disable and remove plugins.
- Gain features without clutter or instability.
- Trust a plugin: know what it accesses and who made it.
- See plugins inside the surfaces I already use.
- *As a developer:* clear, bounded places to add UI and capabilities.

## Extension points [#extension-points]

| Point | Extends | Example |
| --- | --- | --- |
| Pane types | [Brief 01](/project/01-application-shell-and-multi-split-workspace) | Map or timeline pane |
| Context providers | [Brief 03](/project/03-contextual-lookup-panel) | A new context layer |
| Content sources | [Brief 04](/project/04-library-and-content-management) | A new catalog provider or import format |
| Commands / search | [Brief 08](/project/08-ai-assistance) | Palette actions, search sources |
| Notes extensions *(maybe)* | [Brief 06](/project/06-notes-and-lists) | Annotation tools |

Each plugin declares its extension points, permissions and provenance (author, verification).

## Pricing (decided) [#pricing-decided]

- Every plugin is paid. Cards show **purchasable** or **owned**.
- A locked plugin explains its value before asking you to buy.
- Owned plugins reinstall free on any device ([Brief 09](/project/09-accounts-profiles-and-roles)).

## Key screens [#key-screens]

- **Directory:** cards with name, author, what it extends, a permissions summary, a trust badge, price/ownership, and Buy/Install.
- **Detail:** description, extension points, permissions, data access, version and changelog, author, what the purchase includes, reviews *(optional)*.
- **Buy → install:** summary → own → install → grant permissions → enabled.
- **Installed:** enable/disable, updates, permissions review, uninstall, and "where this appears".
- **In context:** plugin content carries a "from *plugin X*" label. Plugin panes appear in the pane picker with that label.
- **Permission prompt:** plain language (content, notes, network, community data), with grant or deny.

## Coherence & trust [#coherence--trust]

- **Containment:** plugins render only at extension points, using shared design tokens. They can't restyle the app.
- **Provenance:** plugin content never poses as core scholarship ([Brief 03](/project/03-contextual-lookup-panel)).
- **Permissions:** explicit. Sensitive access (notes, community, network) is flagged.
- **Sandbox:** plugins run isolated from the core app, with only the capabilities they declare.
- **Performance:** a misbehaving plugin can't slow reading. It can be disabled and recovered.

## Components [#components]

Directory + plugin card · plugin detail · buy-and-install flow · installed manager · permission prompt · plugin attribution · extension-point surfaces (pane picker, context providers, catalog sources, palette)

## Keyboard [#keyboard]

Open plugins · search the directory · toggle a plugin · run plugin commands from the palette. Toggling takes effect immediately, and the UI shows what changed.

## Edge cases [#edge-cases]

- **Crash:** isolate it, disable it, keep reading stable, offer recovery.
- **Incompatible version:** block the load and explain why.
- **Two plugins claim the same surface:** apply a visible precedence rule.
- **Uninstall while in use** (workspaces, notes): warn first, then degrade gracefully.
- **Offline:** limited directory. Plugins that need the network say so.
- **Entitlement lapses:** disable gracefully and keep the user's data.

## Open questions [#open-questions]

- Plugin pricing: one-time or subscription? Developer revenue share?
- Reviewed directory or open distribution? (This matters for a scholarly tool.)
- Plugin API and sandbox model for the native Rust app and the web companion. One model or two?
- v1: ship the framework, or ship core features and reserve the extension points?
