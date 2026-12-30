# Configuration (https://docs.exegia.co/auth/plugin/configuration)

The Rust client receives an `AuthConfig` value when you create an `AuthBuilder`.

```rust
use corpora_auth::{AuthBuilder, AuthConfig, SessionPersistence};
use corpora_auth::config::{OAuthConfig, PasskeyConfig};

let config = AuthConfig {
    url: Some("https://your-project-ref.supabase.co".into()),
    publishable_key: Some("YOUR_SUPABASE_PUBLISHABLE_KEY".into()),
    session_persistence: SessionPersistence::Keychain,
    auto_refresh: true,
    refresh_buffer_secs: 60,
    oauth: OAuthConfig {
        callback_ports: vec![43823, 43824, 43825],
        flow_timeout_secs: 300,
    },
    passkeys: PasskeyConfig {
        origin: Some("https://auth.example.com".into()),
    },
};

let auth = AuthBuilder::new("co.example.desktop", config).build().await?;
```

## Find the project URL and key [#find-the-project-url-and-key]

Open the project in the [Supabase Dashboard](https://supabase.com/dashboard). The **Connect** dialog shows its URL and client key. To browse or create keys, open **Settings → API Keys**. Prefer a **publishable** key. An existing project may use its legacy `anon` key.

The publishable key and project URL are client configuration. A desktop app cannot keep embedded values secret. Never use a **secret** key or legacy **`service_role`** key in this crate or any code shipped to users; those keys bypass Row Level Security.

For a local Supabase stack, use the URL and publishable/anon key reported by `supabase status`. Corpora Auth allows `http://localhost`, `http://127.0.0.1` and `http://[::1]` for local development. Hosted URLs must use HTTPS.

## Options [#options]

| Field | Default | Meaning |
| --- | --- | --- |
| `url` | None; required by `build()` | Supabase project URL. Must be HTTPS except for a loopback local URL. |
| `publishable_key` | None; required by `build()` | Publishable or legacy anon key. |
| `session_persistence` | `SessionPersistence::Keychain` | Where the session persists: `Keychain`, `File` or `None`. |
| `auto_refresh` | `true` | Refresh the current session in the background. |
| `refresh_buffer_secs` | `60` | Start a refresh this many seconds before expiry. Must be greater than zero. |
| `oauth.callback_ports` | `[43823, 43824, 43825]` | Loopback ports tried by OAuth, in order. The list must not be empty; ports must be at least 1024. |
| `oauth.flow_timeout_secs` | `300` | Stop waiting for a browser callback after this many seconds. Must be greater than zero. |
| `passkeys.origin` | None | HTTPS/HTTP origin asserted by the built-in Windows passkey provider. macOS derives the origin from Associated Domains. |

Bad or missing values return `ErrorKind::Configuration` and identify the field in the error message. `AuthBuilder::data_dir(path)` is separate from `AuthConfig`: it is required only with `SessionPersistence::File`, and the path must be absolute.

## Session persistence [#session-persistence]

| Choice | Storage |
| --- | --- |
| `Keychain` | macOS Keychain, Windows Credential Manager or Linux Secret Service. The app identifier passed to `AuthBuilder::new` separates app sessions. |
| `File` | `supabase-auth-session.json` under the absolute directory passed to `.data_dir(...)`. Unix permissions are restricted to `0600`; Windows uses the user ACL on the app data directory. |
| `None` | No saved session. The user signs in again after the app exits. |

If you already have an application credential store, implement `corpora_auth::persistence::SessionStore` and pass your type to `AuthBuilder::session_store(...)`.

Keep the app identifier stable. The default keychain service is `corpora-auth:{identifier}`. To reuse an existing service with the same session format and account, pass `corpora_auth::persistence::KeychainStore::with_service(service)` to `session_store`. A new service needs a fresh sign-in.

## OAuth callback ports [#oauth-callback-ports]

The Rust client opens the system browser and listens on the first free callback port. Supabase must allow every configured callback URL exactly. For the defaults, add:

```text
http://127.0.0.1:43823/callback
http://127.0.0.1:43824/callback
http://127.0.0.1:43825/callback
```

Add them in Supabase **Authentication → URL Configuration → Redirect URLs**. If you change `oauth.callback_ports`, add each matching `/callback` URL there too. See [provider setup](/auth/plugin/provider-setup).

## Browser [#browser]

Pass the project URL and public key to `configureWeb({ url, anonKey })`. Set `storageKey` to isolate multiple accounts on one origin. If you inject a client, its Supabase options control persistence and refresh. See the [quickstart](/auth/quickstart).

## Next [#next]

- [Quickstart](/auth/quickstart)
- [Complete Rust API](/auth/plugin/rust-api)
- [Provider setup](/auth/plugin/provider-setup)
- [Passkeys](/auth/plugin/passkeys)