# Corpora Auth (https://docs.exegia.co/auth)

[Pin the repository as a Git submodule](/auth/plugin/installation) and choose the client for your app.

| Client | Use it for |
| --- | --- |
| [Rust](/auth/plugin/rust-api) | Native applications using Tokio, OS credential storage and browser-based OAuth |
| [TypeScript](/auth/plugin/javascript-api) | Browser sessions, redirects and WebAuthn through Supabase |
| [React](/auth/components/overview) | Hooks for sign-in, sessions, onboarding, identity linking and passkeys |

The Rust and browser clients manage their own sessions. React shares the browser client.

Start with the [quickstart](/auth/quickstart) or [configure providers](/auth/plugin/provider-setup) for OAuth and passkeys.