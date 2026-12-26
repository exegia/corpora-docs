# Passkeys (https://docs.exegia.co/auth/plugin/passkeys)

## Project setup [#project-setup]

Enable passkeys in Supabase. For local development set `[auth.passkey] enabled = true` and configure `rp_id`, `rp_display_name` and `rp_origins` under `[auth.webauthn]`. Choose a stable relying party ID before enrolling users. Changing it can make their credentials unusable.

## Browser [#browser]

Use a secure context and check `getPasskeyCapability()`. The browser probe checks device support only. When injecting your own Supabase client, enable `auth: { experimental: { passkey: true } }` on that client. Handle project configuration failures separately.

Register a credential while signed in, then try signing in with it. Treat a cancelled prompt as a return to the sign-in screen. Refresh the credential list after registration, renaming or deletion.

## Rust [#rust]

`AuthBuilder::ceremony_provider` accepts a custom `CeremonyProvider`. Without an override the client uses the platform provider when available. Check `passkey_capability()` before displaying the option.

| Platform | Setup |
| --- | --- |
| macOS 13+ | Sign the app, enable Associated Domains and serve the Apple association file for the relying party. AuthenticationServices derives the origin. |
| Windows 10 19H1+ | Set `passkeys.origin` to an allowed relying party origin for the Windows WebAuthn API. |
| Linux | Supply a provider or offer another sign-in method. |

See [provider setup](/auth/plugin/provider-setup#passkeys) for the platform requirements.