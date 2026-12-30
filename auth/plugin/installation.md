# Installation (https://docs.exegia.co/auth/plugin/installation)

The Rust client is the `corpora-auth` crate. It is distributed from the Corpora Auth Git repository; the `v0.16.0` release is not installed from crates.io.

Use a [pinned submodule](#pin-the-submodule) for browser packages or to share a revision with a native app.

## Rust requirements [#rust-requirements]

| Requirement | Notes |
| --- | --- |
| Rust | The crate targets Rust 1.80 or later. |
| Tokio | Use your app's existing Tokio runtime, or add the runtime features shown below. |
| Supabase | Hosted, self-hosted or local GoTrue-backed project. |
| Desktop platform | macOS, Windows or Linux. Built-in native passkeys are available on supported macOS and Windows targets. |

Add the release tag to your app's `Cargo.toml`:

```toml Cargo.toml
[dependencies]
corpora-auth = { git = "https://github.com/exegia/corpora-auth", tag = "v0.16.0" }
tokio = { version = "1", features = ["macros", "rt-multi-thread"] }
```

If you use an existing Tokio runtime, you do not need another runtime dependency. The Rust crate uses the `corpora_auth` library name in source code:

```rust
use corpora_auth::{AuthBuilder, AuthConfig, SupabaseAuth};
```

`AuthBuilder::build()` is async because it validates configuration and restores the saved session before returning. Keep the returned `SupabaseAuth` handle alive while the account is signed in; its background refresh task stops when the handle is dropped.

The project URL and publishable key are supplied to `AuthConfig`; they are not Cargo features. See the [quickstart](/auth/quickstart) for the first sign-in and the [complete API guide](/auth/plugin/rust-api) for all methods, objects and errors.

## Pin the submodule [#pin-the-submodule]

From the app root, pin the Rust crate, browser client and hooks to one revision.

```bash
git submodule add https://github.com/exegia/corpora-auth.git vendor/corpora-auth
git -C vendor/corpora-auth checkout v0.16.0
git add .gitmodules vendor/corpora-auth
```

### Rust path dependency [#rust-path-dependency]

In the app’s root `Cargo.toml`, use a path relative to the manifest.

```toml
[dependencies]
corpora-auth = { path = "vendor/corpora-auth" }
```

Build the client inside a Tokio runtime. See the [Rust API](/auth/plugin/rust-api).

## Browser and React [#browser-and-react]

Run `make -C vendor/corpora-auth submodule` with Bun and Node installed.

Add these entries to your app’s `package.json` dependencies. Omit `@exegia/use-auth` if you only need the bindings.

```json
{
  "dependencies": {
    "@exegia/corpora-auth": "file:vendor/corpora-auth/dist-packages/guest-js",
    "@exegia/use-auth": "file:vendor/corpora-auth/dist-packages/react"
  }
}
```

Run `bun install` and commit the app manifest and lockfile with the submodule pointer. The hooks use the app’s React and React DOM 19.2.8 or later in the 19.x line. Keep the generated `dist-packages/` directories out of Git.

On another machine or in CI, prepare the pinned revision before installing the app.

```bash
git submodule update --init --recursive
make -C vendor/corpora-auth submodule
bun install --frozen-lockfile
```

To upgrade, fetch tags inside the submodule, check out the reviewed tag and repeat the build. Update the app lockfile and commit the new submodule pointer.

## Next [#next]

- [Quickstart](/auth/quickstart)
- [Rust configuration](/auth/plugin/configuration)
- [Supabase provider setup](/auth/plugin/provider-setup)