# React hooks (https://docs.exegia.co/auth/components/overview)

[Install both local packages](/auth/plugin/installation) and [configure the browser client](/auth/quickstart) before rendering. Import hooks from `@exegia/use-auth`. Your app owns the UI.

Use `useSession` to read the current session and `useAuth` to start sign-in or sign-out. For multi-step flows, use `useOnboardingFlow`, `useIdentities` or `usePasskeys`. See the [hook reference](/auth/components/hooks) and [web example](https://github.com/exegia/corpora-auth/tree/main/examples/web-app).