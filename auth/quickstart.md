# Quickstart (https://docs.exegia.co/auth/quickstart)

This quickstart sets up the standalone Rust client from Corpora Auth **v0.16.0**. For every method, option, model and error, continue to the [complete Rust client guide](/auth/plugin/rust-api).

For a browser app, jump to [browser setup](#browser).

## 1. Get your Supabase URL and client key [#1-get-your-supabase-url-and-client-key]

Open your project in the Supabase Dashboard. The **Connect** dialog shows the project URL and publishable key. You can also open **Settings → API Keys**. For an older project, the client-safe `anon` key can be used. Never copy a secret or `service_role` key into a desktop application.

For local development, use the URL and publishable/anon key from `supabase status`. The Rust client accepts the local loopback URL `http://127.0.0.1:54321`.

## 2. Add dependencies [#2-add-dependencies]

```toml Cargo.toml
[dependencies]
corpora-auth = { git = "https://github.com/exegia/corpora-auth", tag = "v0.16.0" }
tokio = { version = "1", features = ["macros", "rt-multi-thread"] }
```

## 3. Build once, then use the client [#3-build-once-then-use-the-client]

Set `SUPABASE_URL` and `SUPABASE_PUBLISHABLE_KEY` in your development environment. For this local smoke test, also set `TEST_ACCOUNT_EMAIL` and `TEST_ACCOUNT_PASSWORD` to a test account. A real app passes the email and password entered in its sign-in form.

```rust
use corpora_auth::{AuthBuilder, AuthConfig};

#[tokio::main]
async fn main() -> Result<(), Box<dyn std::error::Error>> {
    let config = AuthConfig {
        url: Some(std::env::var("SUPABASE_URL")?),
        publishable_key: Some(std::env::var("SUPABASE_PUBLISHABLE_KEY")?),
        ..AuthConfig::default()
    };
    let email = std::env::var("TEST_ACCOUNT_EMAIL")?;
    let password = std::env::var("TEST_ACCOUNT_PASSWORD")?;

    let auth = AuthBuilder::new("co.example.desktop", config).build().await?;
    if let Some(session) = auth.session().await {
        println!("Welcome back, {}", session.user.email.as_deref().unwrap_or("user"));
    } else {
        let session = auth.sign_in_with_password(&email, &password).await?;
        println!("Signed in as {}", session.user.id);
    }
    Ok(())
}
```

The builder restores a saved session before returning and starts automatic refresh. Its default persistence uses the OS credential store. Keep the `SupabaseAuth` handle alive while the user is signed in; dropping it stops the refresh task.

Do not ship the test-account environment variables or hardcode a real user's password. In your app, pass the values collected by the sign-in form. Do not print the `Session`, which contains a refresh token.

## Browser [#browser]

Call `configureWeb` before rendering the app or reading the session.

```ts
import { configureWeb, getSession } from "@exegia/corpora-auth";

configureWeb({
  url: import.meta.env.VITE_SUPABASE_URL,
  anonKey: import.meta.env.VITE_SUPABASE_ANON_KEY,
});
const session = await getSession();
```

The result is `null` when signed out. If your app already uses Supabase, pass `configureWeb({ client: supabase.auth })` instead to share the session and refresh timer.

## React [#react]

After browser setup, use [useSession](/auth/components/hooks#usesession) in your components. The [web example](https://github.com/exegia/corpora-auth/tree/main/examples/web-app) demonstrates the setup.

## Next steps [#next-steps]

- [Complete Rust method and error reference](/auth/plugin/rust-api)
- [Configure email, OAuth and other providers](/auth/plugin/provider-setup)
- [Tune persistence, refresh and OAuth callback ports](/auth/plugin/configuration)
- [Passkeys and platform setup](/auth/plugin/passkeys)