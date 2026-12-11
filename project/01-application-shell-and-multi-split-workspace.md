# Application Shell & Multi-Split Workspace (https://docs.exegia.co/project/01-application-shell-and-multi-split-workspace)

> Depends on [Brief 00](/project/00-foundations-and-design-language). Design this first: every other feature lives inside it.

## At a glance [#at-a-glance]

- The frame: navigation, a pane workspace in the center, and a context region that the user can open.
- Panes split, resize, link and save as named **workspaces**.
- At one pane it feels calm and complete. At four it feels powerful.

## User stories [#user-stories]

- Know where I am and how to move around.
- Split the workspace (text | translation | commentary | notes) and resize, rearrange, add or close panes.
- Link panes so they follow the same reference, then unlink them.
- Start from a preset layout; save my own as a named workspace.
- Feel native on macOS, Windows and Linux.

## Structure [#structure]

| Region | Holds |
| --- | --- |
| Navigation rail (collapsible) | Library, current reading, Notes, Community, Search/palette, Account |
| Workspace (center) | The pane grid |
| Context region (right) | Lookup panel ([Brief 03](/project/03-contextual-lookup-panel)) and inspectors. It can dock, float or hide. |
| Global chrome | Native window controls, palette entry, workspace switcher, theme and density |
| Activity indicator | Background jobs: downloads, imports, sync ([Brief 04](/project/04-library-and-content-management)) |

## Pane model [#pane-model]

- **Splits:** horizontal and vertical, nestable. Set a maximum depth and a minimum pane size so no pane shrinks to a sliver.
- **Generic containers:** each pane declares its content type: reader, commentary, notes, diff, search, discussion or a plugin pane.
- **Pane header:** reference/title, content-type chip, and the controls (split, link, maximize, close).
- **Linking:** scroll sync and reference sync. Several independent link groups, each with a visible indicator.
- **Presets:** *Read* (1-up), *Translation Compare* (2-up), *Study* (text + commentary + notes), *Original Language* (interlinear + lexicon). All editable.
- **Saved workspaces:** layout, loaded corpora and link groups. Restore in one step.

## Key screens [#key-screens]

- **First run:** one reading pane, a quiet rail, the context region hidden. It should feel like a book.
- **Study (3-up):** text | commentary | notes. Text and commentary are linked; notes are independent.
- **Pane header:** title left, type chip, icon controls right. Controls show on hover in Comfortable and stay visible in Compact.
- **Split and rearrange:** drag a divider to resize. Drop targets show while dragging a pane.
- **Workspace switcher:** saved workspaces and presets, with new, rename and delete.

## Components [#components]

Window frame · navigation rail · pane container + header + controls · split divider · link-group indicator · workspace switcher · palette entry ([Brief 08](/project/08-ai-assistance)) · context region host · background-activity indicator

## Keyboard [#keyboard]

New split (H/V) · close pane · next pane · maximize/restore · toggle rail · toggle context region · command palette · switch workspace. Every drag has a keyboard equivalent. Exactly one **active pane** at a time; global actions target it.

## Edge cases [#edge-cases]

- **Small screens:** a minimum pane size, then panes stack or tab.
- **Missing corpus on restore:** a placeholder with a download action ([Brief 04](/project/04-library-and-content-management)).
- **Changed corpus on restore:** the saved content version is gone. Offer to open the current version and say so.
- **Mismatched versification** in linked panes: alignment rules live in [Brief 05](/project/05-version-diff-compare).

## Open questions [#open-questions]

- Pop-out windows in v1, or in-window tiling only?
- Maximum split depth?
- Do saved workspaces sync across devices ([Brief 09](/project/09-accounts-profiles-and-roles))?
