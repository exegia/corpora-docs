# Accounts, Profiles & Roles (https://docs.exegia.co/project/09-accounts-profiles-and-roles)

> Depends on [Brief 00](/project/00-foundations-and-design-language). It supports Community ([Brief 07](/project/07-community-comments-and-threads)), sync for notes ([Brief 06](/project/06-notes-and-lists)) and workspaces ([Brief 01](/project/01-application-shell-and-multi-split-workspace)), and ownership ([Brief 04](/project/04-library-and-content-management)).

## At a glance [#at-a-glance]

- **Local first:** reading, notes and import work without an account. Sign in to sync, publish, buy and contribute.
- The account owns your **corpora**, **purchases**, notes and contributions. Your data is private by default.
- **Verified** roles unlock moderation and correction. Claimed roles are for display only.

## User stories [#user-stories]

- Sign up, sign in, and use the app on all my devices.
- Have a profile that carries my library, notes, comments and role.
- Show my role on my contributions; understand what others' badges mean.
- Control what's public (comments, role, published corpora) and what's private (notes, reading, library).
- Use the app offline without signing in.
- See everything I've bought or own in one place.
- *As a verified scholar:* use my moderation and correction tools.

## Structure [#structure]

- **Account entry** in the chrome: sign-in state, profile, settings.
- **Profile:** name, avatar, role, bio, public contributions, published corpora, join date.
- **Ownership:** corpora I created or imported (private or public), notes, comments, workspaces, purchases.
- **Entitlements:** the source of truth for "owned / unlocked", across devices and reinstalls.

## Roles [#roles]

| Role | How it's granted | Capabilities |
| --- | --- | --- |
| Community member | Default | Read, comment, flag |
| Writer | Claimed or verified | Badge only |
| Scholar / theologian / professional | **Verified** | Moderate + correct ([Brief 07](/project/07-community-comments-and-threads)) |
| Admin | Set on the server, never editable from a profile | Platform administration |

- A badge signals a credential, not correctness.
- Claimed and verified must look clearly different.
- Neutral across traditions: no tradition's credentials rank above another's.

## Key screens [#key-screens]

- **Auth:** sign up, sign in, recover. Message: "Use the app now. Sign in to sync and contribute."
- **Own profile:** identity, role with explanation, and tabs for library, notes/lists and comments/threads. Privacy controls.
- **Public profile:** identity, badge, public contributions. Minimal.
- **Verification:** what evidence is needed, plus pending and verified states. State plainly that verification unlocks moderation.
- **Privacy:** per-item public/private settings. Personal study data is private by default.
- **Purchases:** owned items, history, payment methods. Buying starts in context ([Brief 04](/project/04-library-and-content-management), [Brief 10](/project/10-plugin-system)); this screen is the home for what you own.
- **Settings:** devices and sync, data export, sign out, delete account (with clear consequences).

## Components [#components]

Auth flows · account entry · own profile (tabs + privacy) · public profile · role badge + explainer (shared with [Brief 07](/project/07-community-comments-and-threads)) · verification flow · purchases view · sync and account settings

## Keyboard [#keyboard]

Open account · open settings · search my contributions. Sync runs in the background with a status indicator. Offline changes queue up and reconcile later.

## Edge cases [#edge-cases]

- **Never signed in:** everything local works. Contributing and syncing prompt sign-in; it's a prompt, not a wall.
- **Signed out on one device:** new actions from that session stop. Explain what happened instead of failing silently.
- **Sync conflict:** reconcile safely, and let the user see both versions.
- **Role revoked:** powers are removed. Past corrections stay attributed and may be re-reviewed.
- **Account deleted:** define what happens to public comments (anonymize or keep), to published corpora, and to proof of purchase.
- **New device:** owned items show as owned and download without buying again.

## Open questions [#open-questions]

- Who runs verification, and what evidence counts as "professional"?
- AI pricing model, and the payment provider for each platform?
- How much profile and social surface goes in v1?
- Data residency for religious study data, which may be sensitive?
