# OAuth (https://docs.exegia.co/auth/plugin/oauth)

The standalone Rust client uses the system browser for social sign-in. It creates a PKCE verifier and challenge, listens on a one-use loopback callback, then exchanges the returned code with Supabase Auth. Your app does not need an HTTP server or a custom URI scheme.

```rust
let session = auth
    .start_oauth_flow("github", None) // use Some(vec!["read:user".to_owned()]) to request scopes
    .await?;
```

## Two callback URLs [#two-callback-urls]

There are two different redirects in the flow:

1. **Provider to Supabase:** the callback URL shown by Supabase for the provider. For hosted projects it usually looks like `https://your-project-ref.supabase.co/auth/v1/callback`. Add this to the OAuth app at GitHub, Google, or another provider.
2. **Supabase to your app:** the loopback URL used by Corpora Auth after Supabase handles provider consent. Supabase must allow every callback URL listed below.

```text
http://127.0.0.1:43823/callback
http://127.0.0.1:43824/callback
http://127.0.0.1:43825/callback
```

These are the default `oauth.callback_ports`. Add all three in Supabase **Authentication → URL Configuration → Redirect URLs**. If you configure different ports, add each matching loopback URL. Supabase compares these URLs exactly.

## Cancel sign-in [#cancel-sign-in]

`start_oauth_flow` remains pending while the browser round-trip is active. Call `cancel_oauth_flow()` when the user cancels in your app; the pending flow then returns `ErrorKind::OauthFlowInterrupted`.

```rust
let auth = std::sync::Arc::new(auth);
let auth_for_flow = std::sync::Arc::clone(&auth);
let flow = tokio::spawn(async move {
    auth_for_flow.start_oauth_flow("github", None).await
});

// When the user presses Cancel:
auth.cancel_oauth_flow().await;
```

The default flow timeout is 300 seconds. Tune it and callback ports with `AuthConfig.oauth`; see [Rust configuration](/auth/plugin/configuration).

## Sign in versus linking [#sign-in-versus-linking]

`start_oauth_flow` creates a session for the provider account. `link_identity(provider, scopes)` instead links a provider identity to the currently signed-in user and returns the updated identity list. `identities()` reads that list; `unlink_identity(identity_id)` removes an identity. Enable manual linking in the Supabase Auth settings before calling these methods. Unlinking the final sign-in method is refused with `ErrorKind::LastSignInMethod`.

Keep the provider client secret in Supabase's provider settings. It is not passed to `start_oauth_flow` and must not be bundled with the app. See [Supabase provider setup](/auth/plugin/provider-setup).

## Browser applications [#browser-applications]

Browser applications use the browser client rather than a loopback listener. See the [browser API reference](/auth/plugin/javascript-api) for its redirect options.