# Rust client (https://docs.exegia.co/auth/plugin/rust-api)

This guide uses the standalone Rust crate from Corpora Auth **v0.16.0**. It works in a Rust desktop application on macOS, Windows and Linux. The crate owns the Supabase session and refresh task; your app owns its windows, UI and user-facing messages.

The examples below use the public API shipped at [`v0.16.0`](https://github.com/exegia/corpora-auth/tree/v0.16.0). Start with the [short setup](#1-create-a-supabase-project-and-get-the-two-values) and [sign-in example](#3-build-the-client-and-sign-in).

## 1. Create a Supabase project and get the two values [#1-create-a-supabase-project-and-get-the-two-values]

The Rust client needs a **project URL** and a **publishable API key**.

1. In the [Supabase Dashboard](https://supabase.com/dashboard), create or open your project.
2. Open the project's **Connect** dialog, or go to **Settings → API Keys**.
3. Copy the project URL and its **Publishable key**. Older projects may show an `anon` key instead; that is the legacy client-safe key.

The URL looks like `https://your-project-ref.supabase.co`. A publishable key starts with `sb_publishable_`; a legacy `anon` key is a JWT that often starts with `eyJ`.

**Never put a secret key or legacy `service_role` key in a desktop app.** A key embedded in a desktop app can be extracted. Secret keys bypass Row Level Security (RLS). The publishable key is designed for clients, but you still need RLS and appropriate database policies for any data your app accesses.

For local development, start a Supabase stack and use the URL and publishable key shown by `supabase status` (or by the local `supabase start` output). The usual local URL is `http://127.0.0.1:54321`. Plain HTTP is accepted only for loopback URLs. The Rust crate also includes a project-local stack: from a checkout, run `make supabase-up`; its mail catcher is at `http://127.0.0.1:54324`.

## 2. Add the crate [#2-add-the-crate]

The crate is distributed from the Git repository. Pin a release tag so builds keep using the same API:

```toml Cargo.toml
[dependencies]
corpora-auth = { git = "https://github.com/exegia/corpora-auth", tag = "v0.16.0" }
tokio = { version = "1", features = ["macros", "rt-multi-thread"] }
```

If your app already provides a Tokio runtime, use it instead of adding another runtime. `AuthBuilder::build()` and the network methods are async and must run inside that runtime.

## 3. Build the client and sign in [#3-build-the-client-and-sign-in]

Load the values from your app's normal configuration path. For local development, environment variables are convenient; for a shipped desktop app, remember that the project URL and publishable key are public client configuration, not secret credentials.

```rust
use corpora_auth::{AuthBuilder, AuthConfig, ErrorKind};

#[tokio::main]
async fn main() -> Result<(), Box<dyn std::error::Error>> {
    let config = AuthConfig {
        url: Some(std::env::var("SUPABASE_URL")?),
        publishable_key: Some(std::env::var("SUPABASE_PUBLISHABLE_KEY")?),
        ..AuthConfig::default()
    };

    // The identifier scopes this app's session in the OS credential store.
    let auth = AuthBuilder::new("co.example.my-desktop-app", config)
        .build()
        .await?;

    match auth.sign_in_with_password("person@example.com", "their-password").await {
        Ok(session) => println!("Signed in as {}", session.user.email.as_deref().unwrap_or("(no email)")),
        Err(error) if error.kind == ErrorKind::InvalidCredentials => {
            eprintln!("Email or password is incorrect");
        }
        Err(error) => return Err(error.into()),
    }

    Ok(())
}
```

`AuthBuilder::new(identifier, config)` takes a stable identifier for your app and an `AuthConfig`. By default, sessions use the OS credential store and refresh automatically. `build()` validates configuration, restores a saved session before it returns, then starts the background refresh task. Keep one `SupabaseAuth` handle per signed-in account and share it between tasks with `Arc` if needed. Dropping the handle stops its refresh task.

Do not print a `Session` or its tokens. The full Rust `Session` includes a refresh token. Avoid logging passwords, publishable keys or session values too.

## 4. Choose session storage [#4-choose-session-storage]

`AuthConfig.session_persistence` accepts `SessionPersistence::Keychain` (the default), `File` or `None`.

| Mode | Behavior | Setup |
| --- | --- | --- |
| `Keychain` | OS credential store; separate namespace per app identifier. Uses macOS Keychain, Windows Credential Manager or Linux Secret Service. | The identifier passed to `AuthBuilder::new` must be non-empty. |
| `File` | Stores the serialized session below your app data directory. Unix files are set to owner-only `0600`; Windows uses the directory's per-user ACL. | Call `.data_dir(absolute_path)` on the builder. Keep the directory private. |
| `None` | Stores nothing between calls or launches. | No extra setup. |

```rust
use corpora_auth::{AuthBuilder, AuthConfig, SessionPersistence};

let config = AuthConfig {
    url: Some(project_url),
    publishable_key: Some(publishable_key),
    session_persistence: SessionPersistence::File,
    ..AuthConfig::default()
};

let auth = AuthBuilder::new("co.example.my-desktop-app", config)
    .data_dir(app_data_dir) // must be an absolute path
    .build()
    .await?;
```

For an app with an existing secure storage system, implement `corpora_auth::persistence::SessionStore` and pass it to `.session_store(store)`. The trait has `load`, `save` and `clear` methods and must be `Send + Sync`. `MemoryStore` is available in that module for tests.

## 5. AuthConfig options [#5-authconfig-options]

`AuthConfig` is a public struct in `corpora_auth::config`. Start with `AuthConfig::default()` and override fields you need.

| Field | Default | Meaning |
| --- | --- | --- |
| `url` | Required | Supabase project URL. It must be HTTPS except for `localhost`, `127.0.0.1` or `[::1]`. |
| `publishable_key` | Required | Publishable key, or the older client-safe `anon` key. Never use a secret or `service_role` key. |
| `session_persistence` | `Keychain` | `Keychain`, `File` or `None`. |
| `auto_refresh` | `true` | Refresh the current session in the background. |
| `refresh_buffer_secs` | `60` | Begin refresh this many seconds before session expiry. Must be greater than zero. |
| `oauth` | Default ports and timeout | `OAuthConfig { callback_ports, flow_timeout_secs }`. Default ports are `[43823, 43824, 43825]`; timeout is 300 seconds. Ports must be at least 1024 and the list cannot be empty. |
| `passkeys` | No origin override | `PasskeyConfig { origin }`. Windows needs an origin for the built-in provider; macOS derives it from Associated Domains. |

Configuration validation returns `ErrorKind::Configuration` with the invalid or missing field named in the message. For a complete `AuthConfig` example, see [configuration](/auth/plugin/configuration).

## 6. Password, sign-up and one-time-code methods [#6-password-sign-up-and-one-time-code-methods]

`SupabaseAuth` provides these account entry points:

| Method | Result | Purpose |
| --- | --- | --- |
| `sign_up(email, password, data)` | `Result<SignUpResult>` | Create an account. `data` is optional JSON user metadata. Check whether `status` is `SignedIn` or `PendingConfirmation`. |
| `sign_in_with_password(email, password)` | `Result<Session>` | Sign in with an email and password. |
| `sign_in_with_otp(target, redirect_to)` | `Result<()>` | Send an email or SMS one-time code/link. `target` is `OtpTarget::Email(...)` or `OtpTarget::Phone(...)`. |
| `verify_otp(target, token, kind)` | `Result<Session>` | Verify an email, SMS or recovery code. `kind` is `OtpKind::Email`, `Sms` or `Recovery`. |
| `reset_password_for_email(email, redirect_to)` | `Result<()>` | Send a password recovery email. |

```rust
use corpora_auth::{OtpKind, OtpTarget};

let signup = auth.sign_up("person@example.com", password, None).await?;
if signup.status == corpora_auth::SignUpStatus::PendingConfirmation {
    println!("Check your email, then enter the code");
}

auth.sign_in_with_otp(OtpTarget::Email("person@example.com".into()), None).await?;
let session = auth
    .verify_otp(
        OtpTarget::Email("person@example.com".into()),
        code_from_the_user,
        OtpKind::Email,
    )
    .await?;
```

Whether sign-up returns a session or waits for confirmation depends on the Supabase project's email confirmation settings. Enable the desired email or phone auth method in the Supabase project before using it. Local email confirmation messages appear in the local mail catcher.

## 7. Read and observe the session [#7-read-and-observe-the-session]

| Method or type | Details |
| --- | --- |
| `session().await` | `Option<Session>`; `None` means no current session. |
| `user().await` | `Option<User>` for the current session. |
| `refresh_session().await` | Forces a refresh and returns the refreshed `Session`. |
| `sign_out().await` | Signs out and clears stored session material. |
| `update_user(email, password, data).await` | Updates any provided email, password or JSON user metadata and returns the updated `User`. Pass `None` for a field you are not changing. |
| `on_auth_state_change(callback)` | Registers a Rust callback and returns a `ListenerHandle`. |
| `remove_auth_listener(handle)` | Stops that callback. |

The callback receives `AuthChangePayload { event, session }`. Its `session` is a `SanitizedSession`: it contains the access token, expiry, token type and `User`, but **not** the refresh token. Events are `SignedIn`, `SignedOut`, `TokenRefreshed`, `PasswordRecovery`, `IdentitiesChanged` and `PasskeysChanged`.

```rust
let listener = auth.on_auth_state_change(|change| {
    println!("Auth event: {:?}", change.event);
    // Update UI state through your app's thread-safe event channel here.
});

if let Some(session) = auth.session().await {
    println!("Current user id: {}", session.user.id);
}

auth.remove_auth_listener(listener);
```

Keep callbacks short. If your UI framework requires updates on a specific thread, send the sanitized event to that thread. Do not send refresh tokens to UI events.

## 8. OAuth provider sign-in [#8-oauth-provider-sign-in]

`start_oauth_flow(provider, scopes)` opens the system browser, starts a one-use loopback callback, performs the PKCE exchange and returns a `Session` after sign-in. `cancel_oauth_flow()` cancels an in-flight sign-in; the pending `start_oauth_flow` returns `ErrorKind::OauthFlowInterrupted`.

Before calling Rust, a project owner must enable the provider in Supabase:

1. In Supabase **Authentication → Sign In / Providers**, enable the provider.
2. Create the provider's OAuth app in its developer console and enter the Supabase GoTrue callback shown by Supabase. For hosted projects it is `https://<project-ref>.supabase.co/auth/v1/callback`.
3. In Supabase's Auth URL configuration, allow the loopback callbacks used by this client. With default settings, add `http://127.0.0.1:43823/callback`, `http://127.0.0.1:43824/callback` and `http://127.0.0.1:43825/callback`.
4. Keep the provider client secret in Supabase's provider settings. Never place that secret in the desktop app.

See [provider setup](/auth/plugin/provider-setup) for provider-console details and [OAuth flow details](/auth/plugin/oauth) for redirect behavior.

```rust
let session = auth.start_oauth_flow("github", None).await?;
// Optional scopes: Some(vec!["read:user".to_owned()])
```

For account linking, `link_identity(provider, scopes)` runs OAuth for the currently signed-in user and returns the updated `Vec<Identity>`. Enable manual identity linking in Supabase first. `identities()` lists linked methods and `unlink_identity(identity_id)` removes one and returns the updated list. The unlink call refuses to remove the final way into an account.

## 9. Passkeys [#9-passkeys]

`passkey_capability()` checks local ceremony availability without a network request. On macOS and Windows, the crate has built-in native providers. Windows needs `passkeys.origin` configured and allowed by the project's relying-party origins. macOS uses Apple's Associated Domains setup. Linux has no built-in provider; use `.ceremony_provider(...)` if your host supplies a ceremony. See [passkey setup](/auth/plugin/passkeys) for the platform requirements.

The high-level methods are:

| Method | Result |
| --- | --- |
| `register_passkey()` | `PasskeyRegistrationResult`, with `Completed` and a passkey, or `Cancelled`. |
| `sign_in_with_passkey()` | `PasskeySignInResult`, with `Completed` and a sanitized session, or `Cancelled`. The full current session is available from `session()`. |
| `list_passkeys()` | `Vec<Passkey>` for the current account. |
| `rename_passkey(passkey_id, friendly_name)` | Updated `Passkey`. |
| `delete_passkey(passkey_id)` | `()`. |

If the host app implements its own WebAuthn prompt, use the two-step API: `passkey_registration_options()` → `passkey_registration_verify(challenge_id, credential_json)`, or `passkey_authentication_options()` → `passkey_authentication_verify(challenge_id, credential_json)`. Pass the server's `options` JSON to the ceremony and send the resulting credential JSON back unchanged. App-supplied `CeremonyProvider` takes precedence over a built-in provider.

## 10. Handle errors [#10-handle-errors]

Auth methods return `corpora_auth::Result<T>`, which is an alias for `Result<T, corpora_auth::Error>`. Check `error.kind`; use `error.message` for logs or diagnostics, not direct user-facing copy. `retry_after_secs` is optional and is set when the server reports a rate-limit delay.

```rust
use corpora_auth::{Error, ErrorKind};

fn user_message(error: &Error) -> &'static str {
    match error.kind {
        ErrorKind::InvalidCredentials => "Email or password is incorrect.",
        ErrorKind::EmailNotConfirmed => "Confirm your email, then try again.",
        ErrorKind::OtpExpired => "That code expired. Request a new one.",
        ErrorKind::RateLimited => "Too many attempts. Wait, then try again.",
        ErrorKind::Network => "Cannot reach the sign-in service. Check your connection.",
        ErrorKind::SessionExpired => "Your session expired. Sign in again.",
        ErrorKind::OauthFlowInterrupted => "Sign-in was cancelled. You can try again.",
        ErrorKind::Configuration => "Authentication is not configured correctly.",
        _ => "Sign-in failed. Try again.",
    }
}
```

All error kinds in v0.16.0 are:

| `ErrorKind` | Meaning |
| --- | --- |
| `InvalidCredentials` | Password or other credentials were rejected. |
| `EmailAlreadyRegistered` | Sign-up used an email that already has an account. Avoid revealing account existence in public UI. |
| `EmailNotConfirmed` | Email confirmation is still required. |
| `OtpExpired` | One-time code/link is expired, used or invalid. |
| `Network` | Connection, request or timeout failure. |
| `Configuration` | Missing/invalid client configuration, disabled provider or required server setup. |
| `SessionExpired` | Refresh token is invalid, expired, missing or already used. |
| `OauthFlowInterrupted` | OAuth browser flow was cancelled, timed out or could not be opened. |
| `RateLimited` | Supabase throttled a request; inspect `retry_after_secs` when present. |
| `PermissionDenied` | The server rejected an operation for the current user or assurance level. |
| `IdentityAlreadyLinked` | The provider identity belongs to another account. |
| `LastSignInMethod` | Unlinking would leave the account without a sign-in method. |
| `PasskeyChallengeExpired` | The server challenge expired or was already consumed. Start a fresh ceremony. |
| `PasskeyVerificationFailed` | Passkey assertion/registration was rejected or the credential limit was reached. |
| `PasskeyUnsupported` | No usable local ceremony provider is available. |
| `Unknown` | An error did not match a known category. |

An OS passkey prompt dismissed by the user is a successful `Cancelled` status, not an `Error`. OAuth cancellation instead returns `OauthFlowInterrupted` from the pending flow.

## API reference [#api-reference]

### `AuthBuilder` [#authbuilder]

| Method | Signature | What it does |
| --- | --- | --- |
| `new` | `AuthBuilder::new(identifier: impl Into<String>, config: AuthConfig) -> AuthBuilder` | Creates a builder. `identifier` separates this app's default OS credential-store entry from other apps. |
| `data_dir` | `.data_dir(path: impl Into<PathBuf>) -> Self` | Sets the absolute app-private directory used only with `SessionPersistence::File`. |
| `session_store` | `.session_store(store: impl SessionStore + 'static) -> Self` | Supplies the host's own `SessionStore`; it overrides the selected built-in persistence backend. |
| `ceremony_provider` | `.ceremony_provider(provider: impl CeremonyProvider + 'static) -> Self` | Supplies a host-owned WebAuthn prompt. It takes precedence over the built-in platform provider. |
| `build` | `.build(self) -> Result<SupabaseAuth>` | Validates configuration, restores the stored session, and starts the refresh task. Call inside a Tokio runtime. |

### `SupabaseAuth` [#supabaseauth]

All methods take `&self`. Unless noted as synchronous, they are `async fn` methods; await them to receive the listed result. `Result<T>` means `std::result::Result<T, corpora_auth::Error>`.

#### Sign-up and sign-in [#sign-up-and-sign-in]

| Method | Signature | Result |
| --- | --- | --- |
| `sign_up` | `sign_up(&self, email: &str, password: &str, data: Option<serde_json::Value>)` | `Result<SignUpResult>`; `data` becomes optional user metadata. |
| `sign_in_with_password` | `sign_in_with_password(&self, email: &str, password: &str)` | `Result<Session>`. |
| `sign_in_with_otp` | `sign_in_with_otp(&self, target: OtpTarget, redirect_to: Option<String>)` | `Result<()>`; asks Supabase to send an email or SMS code/link. |
| `verify_otp` | `verify_otp(&self, target: OtpTarget, token: &str, kind: OtpKind)` | `Result<Session>`. |
| `start_oauth_flow` | `start_oauth_flow(&self, provider: &str, scopes: Option<Vec<String>>)` | `Result<Session>` after system-browser OAuth and PKCE. |
| `cancel_oauth_flow` | `cancel_oauth_flow(&self)` | `()`; aborts the active OAuth flow. The pending flow returns `OauthFlowInterrupted`. |
| `sign_in_with_passkey` | `sign_in_with_passkey(&self)` | `Result<PasskeySignInResult>`; the full session is available from `session()`. |

`OtpTarget` is `Email(String)` or `Phone(String)`. `OtpKind` is `Email`, `Sms` or `Recovery`.

#### Session and account [#session-and-account]

| Method | Signature | Result |
| --- | --- | --- |
| `session` | `session(&self)` | `Option<Session>` for the current signed-in user. |
| `user` | `user(&self)` | `Option<User>` for the current session. |
| `refresh_session` | `refresh_session(&self)` | `Result<Session>` after a forced refresh. |
| `sign_out` | `sign_out(&self)` | `Result<()>`; revokes the current session and clears local session storage. |
| `reset_password_for_email` | `reset_password_for_email(&self, email: &str, redirect_to: Option<String>)` | `Result<()>`; requests a recovery message. |
| `update_user` | `update_user(&self, email: Option<String>, password: Option<String>, data: Option<serde_json::Value>)` | `Result<User>`; updates only the supplied values. |

#### State listeners [#state-listeners]

| Method | Signature | Result |
| --- | --- | --- |
| `on_auth_state_change` | `on_auth_state_change<F>(&self, cb: F) -> ListenerHandle` where `F: Fn(&AuthChangePayload) + Send + Sync + 'static` | Registers a synchronous Rust callback. |
| `remove_auth_listener` | `remove_auth_listener(&self, handle: ListenerHandle)` | Removes the callback. |

The payload is `AuthChangePayload { event: AuthChangeEvent, session: Option<SanitizedSession> }`. Events: `SignedIn`, `SignedOut`, `TokenRefreshed`, `PasswordRecovery`, `IdentitiesChanged` and `PasskeysChanged`. The listener session never includes a refresh token.

#### Linked identities [#linked-identities]

| Method | Signature | Result |
| --- | --- | --- |
| `identities` | `identities(&self)` | `Result<Vec<corpora_auth::models::Identity>>` for the current account. |
| `link_identity` | `link_identity(&self, provider: &str, scopes: Option<Vec<String>>)` | `Result<Vec<Identity>>` after OAuth adds the provider to the current account. |
| `unlink_identity` | `unlink_identity(&self, identity_id: &str)` | `Result<Vec<Identity>>` after removing the identity. Refuses to remove the last sign-in method. |

#### Passkey management and custom ceremony [#passkey-management-and-custom-ceremony]

| Method | Signature | Result |
| --- | --- | --- |
| `passkey_capability` | `passkey_capability(&self)` | `PasskeyCapability`; local check, no network. |
| `register_passkey` | `register_passkey(&self)` | `Result<PasskeyRegistrationResult>`. |
| `list_passkeys` | `list_passkeys(&self)` | `Result<Vec<Passkey>>`. |
| `rename_passkey` | `rename_passkey(&self, passkey_id: &str, friendly_name: &str)` | `Result<Passkey>`. |
| `delete_passkey` | `delete_passkey(&self, passkey_id: &str)` | `Result<()>`. |
| `passkey_registration_options` | `passkey_registration_options(&self)` | `Result<PasskeyChallenge>` for a host-supplied registration ceremony. |
| `passkey_registration_verify` | `passkey_registration_verify(&self, challenge_id: &str, credential: &serde_json::Value)` | `Result<Passkey>` after the host returns credential JSON. |
| `passkey_authentication_options` | `passkey_authentication_options(&self)` | `Result<PasskeyChallenge>` for host-supplied passkey sign-in. |
| `passkey_authentication_verify` | `passkey_authentication_verify(&self, challenge_id: &str, credential: &serde_json::Value)` | `Result<Session>` after the host returns credential JSON. |

`CeremonyProvider` is a `Send + Sync` trait with `availability(&self) -> Availability`, `create(&self, options_json: &str) -> CeremonyOutcome` and `get(&self, options_json: &str) -> CeremonyOutcome`. `Availability` is `Available` or `Unavailable(String)`. `CeremonyOutcome` is `Completed(String)`, `Cancelled` or `Unsupported(String)`. The completed string is the raw credential JSON returned by the OS or host prompt.

### Public models [#public-models]

The crate root exports `AuthBuilder`, `SupabaseAuth`, `AuthConfig`, `SessionPersistence`, `OtpTarget`, `OtpKind`, `Error`, `ErrorKind`, `Result`, `ListenerHandle`, `User`, `Session`, `SanitizedSession`, `SignUpResult`, `SignUpStatus`, `AuthChangeEvent`, `AuthChangePayload`, `Passkey`, `PasskeyCapability`, `PasskeyChallenge`, `PasskeyFlowStatus`, `PasskeyRegistrationResult` and `PasskeySignInResult`.

`Identity` is public at `corpora_auth::models::Identity`. `KeychainStore`, `FileStore`, `NoneStore`, `MemoryStore` and the `SessionStore` trait are public at `corpora_auth::persistence`. `Availability`, `CeremonyOutcome` and `CeremonyProvider` are exported from the crate root for custom passkey prompts.

### Object fields [#object-fields]

| Object | Fields and purpose |
| --- | --- |
| `User` | `id: String`; `email`, `phone`, `email_confirmed_at`, `phone_confirmed_at`, `last_sign_in_at`, `created_at` and `updated_at` are optional. `user_metadata` and `app_metadata` are JSON values. |
| `Session` | `access_token`, `refresh_token`, `expires_at`, `token_type` and `user`. Use `is_expired()` to check its expiry. `sanitized()` makes the refresh-token-free `SanitizedSession`. |
| `SanitizedSession` | `access_token`, `expires_at`, `token_type` and `user`. Safe to pass to UI state listeners; it does not include the refresh token. |
| `SignUpResult` | `status` (`SignedIn` or `PendingConfirmation`) and optional sanitized `session`. |
| `AuthChangePayload` | `event` plus optional sanitized `session`. |
| `Identity` | `identity_id: String` (ID used by `unlink_identity`), `provider_subject: String`, `provider: String`, optional `email`, `created_at` and `last_sign_in_at`. The raw provider claims are not exposed. |
| `Passkey` | `id: String`, optional `friendly_name`, optional `created_at` and `last_used_at`. Credential material is not exposed. |
| `PasskeyCapability` | `usable: bool` and optional `reason: String`; local availability only, with no network request. |
| `PasskeyChallenge` | `challenge_id: String`, server `options: serde_json::Value` and Unix-seconds `expires_at: i64`. |
| `PasskeyRegistrationResult` | `status: PasskeyFlowStatus` and optional registered `passkey: Passkey`. |
| `PasskeySignInResult` | `status: PasskeyFlowStatus` and optional sanitized `session: SanitizedSession`. |

All these structs use Rust snake_case fields and serialize as camelCase JSON. `AuthChangeEvent` values are `SignedIn`, `SignedOut`, `TokenRefreshed`, `PasswordRecovery`, `IdentitiesChanged` and `PasskeysChanged`. `PasskeyFlowStatus` is `Completed` or `Cancelled`.

### Other public methods and traits [#other-public-methods-and-traits]

| Type | Public API | Details |
| --- | --- | --- |
| `AuthConfig` | `validate(self) -> Result<ValidatedConfig>` | Checks URL, key, refresh, OAuth and passkey-origin settings before client construction. `ValidatedConfig` exposes `url`, `publishable_key`, `session_persistence`, `auto_refresh`, `refresh_buffer_secs`, `callback_ports`, `flow_timeout_secs` and `passkey_origin`. |
| `Session` | `sanitized(&self) -> SanitizedSession`; `is_expired(&self) -> bool` | Removes the refresh token for listener/UI use, or checks `expires_at` against the current time. |
| `Error` | Public fields `kind: ErrorKind`, `message: String`, `retry_after_secs: Option<u64>` | `message` is developer-oriented. `retry_after_secs` may be set for rate limits. |
| `Error` | `new(kind: ErrorKind, message: impl Into<String>) -> Error`; `configuration(message: impl Into<String>) -> Error`; `network(message: impl Into<String>) -> Error`; `oauth_interrupted(message: impl Into<String>) -> Error`; `session_expired(message: impl Into<String>) -> Error`; `unknown(message: impl Into<String>) -> Error` | Constructors for an error. Normal app code usually handles errors returned by the client rather than creating them. |
| `SessionStore` | `load(&self) -> Option<Session>`; `save(&self, session: &Session)`; `clear(&self)` | Implement this `Send + Sync` trait to provide host-owned session persistence. Built-in store I/O failures are logged and do not fail a sign-in call. |
| `KeychainStore` | `new(identifier: &str) -> Self`; `with_service(service: impl Into<String>) -> Self` | OS credential-store backend. Use `with_service` only when migrating an existing credential namespace. |
| `FileStore` | `new(app_data_dir: PathBuf) -> Self` | File backend; normally configure it with `AuthBuilder::data_dir` so path validation happens at build time. |
| `NoneStore` | Unit struct | Built-in in-memory-only backend. |
| `MemoryStore` | `new() -> Self`; `set_raw(raw: impl Into<String>)`; `raw() -> Option<String>` | Test helper. `set_raw` can seed a stored session fixture; it is not production persistence. |

## Test locally [#test-locally]

You can test the app against Supabase local development instead of a hosted project. Start the local stack, use its loopback URL and publishable/anon key, then create a test account through `sign_up` or the local dashboard. Confirmation and recovery emails appear in the local mail catcher. Use a dedicated test project and account; do not use a real user's credentials in fixtures or automated tests.

To test without a live account, inject `MemoryStore` or a test implementation of `SessionStore`, and use a mock HTTP server for Supabase Auth responses. The crate itself uses `wiremock` and fixture accounts in its tests. Do not put account passwords or tokens in checked-in fixtures.

## Next [#next]

- [Configuration](/auth/plugin/configuration)
- [OAuth provider setup](/auth/plugin/provider-setup)
- [Passkeys](/auth/plugin/passkeys)
- [Errors](/auth/plugin/errors)