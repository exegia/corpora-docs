# Introduction (https://docs.exegia.co/content/corpora-auth)

<img src="/content/corpora-auth/images/banner.png" alt="Introduction banner" width="100%" />

Desktop authentication has a few problems the web does not: token storage that is not a plain-text JSON file, OAuth redirects with no web server to redirect to, sessions that survive a restart, and background refreshes that must never race a sign-out. This plugin solves them once and exposes the result to both sides of a Tauri app.

## What ships [#what-ships]

| Artifact                       | What it is                                                                                                        |
| ------------------------------ | ----------------------------------------------------------------------------------------------------------------- |
| `tauri-plugin-supabase-auth`   | The Rust plugin. Owns the session, the keychain, the OAuth loopback, and the refresh task                         |
| `@exegia/plugin-supabase-auth` | Typed webview bindings over `invoke`, plus push auth-state events                                                 |
| `@exegia/use-auth`              | React hooks built on the bindings: session, auth actions, onboarding, identities, passkeys |

All three are versioned in lockstep from one repository.

## Guarantees worth knowing [#guarantees-worth-knowing]





**Refresh tokens never reach the webview**

    Sessions crossing the IPC boundary are sanitized. Only Rust sees the full
    session.




**No zombie sessions**

    Every mutation serializes through one lock held across the network await, so
    a sign-out racing a background refresh always ends fully signed out.




**Offline-friendly**

    Launching offline with an unexpired stored session keeps you signed in;
    refresh retries in the background. Corrupt or revoked stored sessions
    degrade to signed-out, never a crash.




**Nothing hangs**

    Every call resolves or rejects within a 15 second network budget. A stalled
    request surfaces as a `network` error, not a pending promise.







## Where to go next [#where-to-go-next]





**[Quickstart](/content/corpora-auth/quickstart)**

    Install, configure, and sign someone in.




**[React hooks](/content/corpora-auth/components/overview)**

    Session state and never-throwing auth actions, with no UI of their own.




**[JavaScript API](/content/corpora-auth/plugin/javascript-api)**

    Every binding, and the structured error type behind each rejection.




**[Permissions](/content/corpora-auth/plugin/permissions)**

    The default command set, and the account mutations you opt into.
