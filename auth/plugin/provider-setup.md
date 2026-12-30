# Supabase provider setup (https://docs.exegia.co/auth/plugin/provider-setup)

This page explains the Supabase-side setup for a Rust desktop app using Corpora Auth. The client needs a project URL and a publishable key. OAuth providers need separate provider credentials, which stay in the Supabase project.

## Know which value goes where [#know-which-value-goes-where]

| Value | Where to get it | Where it belongs |
| --- | --- | --- |
| Project URL | Supabase Dashboard **Connect** dialog, or **Settings → API Keys** | Your app's `AuthConfig.url`. |
| Publishable key | Supabase Dashboard **Connect** dialog, or **Settings → API Keys** | Your app's `AuthConfig.publishable_key`. Legacy projects may use the `anon` key. |
| Provider client ID and client secret | The provider's developer console, after creating an OAuth app | Supabase **Authentication → Sign In / Providers**. The secret never belongs in your desktop app. |

The project URL and publishable key are public client settings. They do not sign a user in by themselves. The user's Supabase session supplies their identity. Never use a Supabase **secret** or legacy **`service_role`** key in client code: it bypasses Row Level Security. Keep provider OAuth secrets in Supabase's provider settings as well.

For local development, start Supabase and use the URL/key printed by `supabase status`. Corpora Auth accepts the usual loopback URL `http://127.0.0.1:54321`. The local mail catcher for email confirmation and recovery is usually `http://127.0.0.1:54324`.

## Email and password [#email-and-password]

Enable the desired email sign-in and confirmation behavior in Supabase **Authentication → Sign In / Providers → Email**. For local development, confirmation and recovery messages are captured in the local mail catcher. A hosted project sends email through its configured email service.

The client methods are `sign_up`, `sign_in_with_password`, `sign_in_with_otp`, `verify_otp` and `reset_password_for_email`. See the [Rust API guide](/auth/plugin/rust-api) for complete examples and result types.

## OAuth providers [#oauth-providers]

For each provider you want to offer:

1. Create an OAuth application in that provider's developer console.
2. Copy the provider **client ID** and **client secret** into that provider's settings under Supabase **Authentication → Sign In / Providers**.
3. In the provider console, set its callback/redirect URL to the Supabase Auth callback. For a hosted project, the form is `https://<project-ref>.supabase.co/auth/v1/callback`; use the exact URL Supabase shows for your project.
4. In Supabase **Authentication → URL Configuration → Redirect URLs**, allow the Rust client's loopback callbacks:

```text
http://127.0.0.1:43823/callback
http://127.0.0.1:43824/callback
http://127.0.0.1:43825/callback
```

The provider sends the browser back to Supabase first. Supabase then redirects to the Rust client's loopback listener. These are two different redirects: the provider's callback is the Supabase URL; the loopback URLs belong in Supabase's redirect allow-list.

### GitHub [#github]

Create an OAuth App in [GitHub Developer settings](https://github.com/settings/developers). Set its Authorization callback URL to your Supabase Auth callback. Copy the GitHub client ID and secret to Supabase's GitHub provider settings.

### Google [#google]

Create a **Web application** OAuth client in [Google Cloud Credentials](https://console.cloud.google.com/apis/credentials). Set its authorized redirect URI to your Supabase Auth callback. Copy the client ID and secret to Supabase's Google provider settings.

### Apple [#apple]

Create an Apple **Services ID** in [Apple Developer identifiers](https://developer.apple.com/account/resources/identifiers/list/serviceId). Configure the Supabase Auth callback as its Return URL. Apple expects a signed client-secret JWT generated from the `.p8` key; keep the `.p8` key and generated secret on the server side and rotate the JWT before it expires.

Apple does not accept `http://localhost` or `http://127.0.0.1` for its Return URL, so Apple OAuth needs a hosted HTTPS Supabase project or an HTTPS endpoint in front of a local project. That restriction concerns Apple's callback to Supabase. The later Supabase-to-app loopback redirect remains allowed.

## Local provider configuration [#local-provider-configuration]

If you configure a local Supabase stack with `supabase/config.toml`, keep the provider secret in your untracked local environment file and reference it from config. For example:

```toml supabase/config.toml
[auth.external.github]
enabled = true
client_id = "env(SUPABASE_AUTH_EXTERNAL_GITHUB_CLIENT_ID)"
secret = "env(SUPABASE_AUTH_EXTERNAL_GITHUB_SECRET)"
```

Set `SUPABASE_AUTH_EXTERNAL_GITHUB_CLIENT_ID` and `SUPABASE_AUTH_EXTERNAL_GITHUB_SECRET` in the environment used to start the local stack. Restart Supabase after changing provider configuration. Do not commit the environment file.

## Account linking [#account-linking]

Identity linking attaches another provider to the currently signed-in account. Enable manual account linking in the Supabase project's Auth configuration before calling `link_identity`:

```toml supabase/config.toml
[auth]
enable_manual_linking = true
```

The Rust client runs the provider OAuth flow for the current user and returns the refreshed identity list. It refuses to unlink the account's last sign-in method. See the [identity methods](/auth/plugin/rust-api#8-oauth-provider-sign-in).

## Passkeys [#passkeys]

Passkeys require Supabase Auth passkeys enabled and platform relying-party configuration. Apple's native prompt also needs Associated Domains and the relying-party domain's association file. Windows needs a configured origin. See the [passkey guide](/auth/plugin/passkeys) for current platform requirements.