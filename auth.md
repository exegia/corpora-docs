# Introduction (https://docs.exegia.co/auth)

Corpora Auth provides a standalone Rust client and browser clients for Supabase Auth. A Rust desktop host can keep its UI and window framework while Corpora Auth manages sessions, refresh, account methods and platform credential prompts.

## What ships [#what-ships]

| Client | Use it for |
| --- | --- |
| `corpora-auth` | Native Rust apps, including GPUI or other desktop hosts on macOS, Windows and Linux. |
| `@exegia/corpora-auth` | Browser applications that use Supabase Auth. |
| `@exegia/use-auth` | React hooks for sessions, sign-in, identities and passkeys. |

The clients support password and OTP flows, OAuth, session refresh and account linking. Passkeys are available where the host has a compatible ceremony provider. Each host owns its UI and secure storage. Supabase enforces access to protected resources.

## Guarantees worth knowing [#guarantees-worth-knowing]

**Refresh tokens stay in the native client.** Rust receives the full session. Auth-state listeners receive a sanitized session without the refresh token.

**Session changes serialize.** A background refresh and sign-out cannot race to leave a signed-out user with a restored session.

**A stored session can be restored at startup.** The Rust builder waits for restore before it returns, then starts its background refresh task.

## Where to go next [#where-to-go-next]

- [Rust setup and complete API guide](/auth/plugin/rust-api)
- [Quickstart](/auth/quickstart)
- [Supabase provider setup](/auth/plugin/provider-setup)
- [Passkey setup](/auth/plugin/passkeys)
- [React hooks](/auth/components/overview)