# Quickstart (https://docs.exegia.co/auth/quickstart)

Follow [installation](/auth/plugin/installation) to pin the submodule. Use a Supabase project URL and a public client key. Keep server credentials out of client applications.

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

## Rust [#rust]

Build the [Rust client](/auth/plugin/rust-api) inside a Tokio runtime. After `build().await` completes, `auth.session().await` returns the restored session if one is available.

## React [#react]

After browser setup, use [useSession](/auth/components/hooks#usesession) in your components. The [web example](https://github.com/exegia/corpora-auth/tree/main/examples/web-app) demonstrates the setup.