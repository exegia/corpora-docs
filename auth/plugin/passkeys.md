# Passkeys (https://docs.exegia.co/auth/plugin/passkeys)

Supabase Auth passkey support is experimental and may change. See the current [Supabase passkey guide](https://supabase.com/docs/guides/auth/passkeys) before enabling it for a production project.

Corpora Auth owns the Supabase challenge and verification requests. A ceremony provider owns the local OS prompt. The Rust crate includes built-in native providers on macOS and Windows; Linux does not have a built-in provider.

## Browser [#browser]

Use a secure context and check `getPasskeyCapability()`. The browser probe checks device support only. When injecting your own Supabase client, enable `auth: { experimental: { passkey: true } }` on that client. Handle project configuration failures separately.

Register a credential while signed in, then try signing in with it. Treat a cancelled prompt as a return to the sign-in screen. Refresh the credential list after registration, renaming or deletion.

## Check device capability [#check-device-capability]

`passkey_capability()` is local and synchronous. It does not contact Supabase. Check it before showing passkey actions:

```rust
let capability = auth.passkey_capability();
if capability.usable {
    // Show the passkey button in your UI.
} else if let Some(reason) = capability.reason {
    // Keep the action hidden; `reason` can explain why to the user.
}
```

Device capability and project configuration are separate. A usable device can still receive `ErrorKind::Configuration` if passkeys are disabled or the relying-party settings are wrong on the Supabase project.

## Platform support [#platform-support]

| Platform | Built-in prompt | Setup |
| --- | --- | --- |
| macOS | Apple's Authentication Services, macOS 13+ | Sign the app with an App ID that has Associated Domains. Serve the `webcredentials:<rp-id>` association for the relying-party domain over HTTPS. |
| Windows | Windows WebAuthn API, Windows 10 19H1+ | Set `AuthConfig.passkeys.origin` and include that exact origin in Supabase's relying-party origins. Older systems report the built-in provider unavailable. |
| Linux | None | Supply a host-owned `CeremonyProvider`, or disable passkey UI for this platform. |

On macOS, the OS derives the origin from Associated Domains; `passkeys.origin` is ignored. On Windows, configure an HTTPS origin controlled by your app and allow it on the Supabase project.

## Enable passkeys in Supabase [#enable-passkeys-in-supabase]

1. In Supabase **Authentication → Passkeys**, enable passkey authentication.
2. Set the relying-party ID to a domain you control, a display name, and the list of allowed origins.
3. Configure the platform association for macOS as described above.
4. Keep the relying-party ID stable. Changing it makes previously registered credentials unusable.

For local/self-hosted projects, follow Supabase's server configuration for passkeys. Apple native prompts require a real HTTPS relying-party domain; a loopback-only local URL is not enough for Associated Domains.

## Register, sign in and manage passkeys [#register-sign-in-and-manage-passkeys]

Passkey registration requires an already authenticated account. Passkey sign-in is discoverable: the authenticator lets the user choose an account without asking for an email first.

```rust
let registration = auth.register_passkey().await?;
match registration.status {
    corpora_auth::PasskeyFlowStatus::Completed => {
        if let Some(passkey) = registration.passkey {
            println!("Registered passkey {}", passkey.id);
        }
    }
    corpora_auth::PasskeyFlowStatus::Cancelled => {
        // The user dismissed the native prompt. This is not an error.
    }
}

let result = auth.sign_in_with_passkey().await?;
if result.status == corpora_auth::PasskeyFlowStatus::Completed {
    let session = auth.session().await;
    // Update app state without logging session tokens.
}
```

Other account methods are `list_passkeys()`, `rename_passkey(id, name)` and `delete_passkey(id)`. The returned `Passkey` exposes its ID, optional friendly name and timestamps, not credential material.

## Supply a custom ceremony provider [#supply-a-custom-ceremony-provider]

Pass a type that implements `CeremonyProvider` to `.ceremony_provider(...)` on `AuthBuilder`. A custom provider takes precedence over the built-in OS implementation. Its `create` and `get` methods receive the server's WebAuthn options JSON and must return the raw credential JSON, `Cancelled`, or `Unsupported`.

```rust
use corpora_auth::{Availability, CeremonyOutcome, CeremonyProvider};

struct HostPasskeys;

impl CeremonyProvider for HostPasskeys {
    fn availability(&self) -> Availability {
        Availability::Available
    }

    fn create(&self, options_json: &str) -> CeremonyOutcome {
        // Show the host's registration prompt and serialize its credential.
        run_host_registration_prompt(options_json)
    }

    fn get(&self, options_json: &str) -> CeremonyOutcome {
        // Show the host's sign-in prompt and serialize its assertion.
        run_host_sign_in_prompt(options_json)
    }
}

let auth = AuthBuilder::new("co.example.desktop", config)
    .ceremony_provider(HostPasskeys)
    .build()
    .await?;
```

`run_host_registration_prompt` and `run_host_sign_in_prompt` above stand for your platform integration. The provider may wait for the user; no network timeout covers the OS prompt. The Supabase challenge expiry is the limit for completing the ceremony.

If your app already has its own WebAuthn implementation, use the two-step methods: registration calls `passkey_registration_options()` then `passkey_registration_verify(challenge_id, credential_json)`; sign-in calls `passkey_authentication_options()` then `passkey_authentication_verify(challenge_id, credential_json)`. Send the returned credential JSON back without reshaping it.

## Common cases [#common-cases]

- A dismissed prompt returns `PasskeyFlowStatus::Cancelled`, not an error.
- `PasskeyChallengeExpired` means start a new ceremony.
- `PasskeyVerificationFailed` means the credential was rejected, already registered, missing or over the project limit.
- `PasskeyUnsupported` means no ceremony provider is available on this device.
- Keep another sign-in method available so users do not lose account access when removing credentials.

For the complete method signatures and error table, see [Rust API](/auth/plugin/rust-api). Browser passkeys are documented with the [browser API](/auth/plugin/javascript-api).