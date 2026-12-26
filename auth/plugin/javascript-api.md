# JavaScript API (https://docs.exegia.co/auth/plugin/javascript-api)

The package root and `@exegia/corpora-auth/web` share the same configured client. [Configure it once](/auth/quickstart) before calling any action.

```ts
import {
  signInWithPassword, onAuthStateChange, signOut,
} from "@exegia/corpora-auth";

const unsubscribe = await onAuthStateChange(({ event }) => {
  console.log(event);
});
await signInWithPassword({ email, password });
await signOut();
unsubscribe();
```

## Session lifecycle [#session-lifecycle]

| Action | Behavior |
| --- | --- |
| `signUp` | Returns a session or a confirmation step |
| `signInWithOtp`, `verifyOtp` | Request and redeem a one-time code |
| `signInWithOAuth` | Start an [OAuth redirect](/auth/plugin/oauth) |
| `getSession`, `getUser` | Read the current session or user |
| `refreshSession` | Request a fresh access token |
| `resetPasswordForEmail`, `updateUser` | Start recovery or update the current user |

## Account [#account]

Use `getIdentities`, `linkIdentity` and `unlinkIdentity` to manage providers. Enable manual linking in the project first.

## Passkeys [#passkeys]

Check `getPasskeyCapability` before calling `registerPasskey` or `signInWithPasskey`. Manage enrolled credentials with `listPasskeys`, `renamePasskey` and `deletePasskey`. See [Passkeys](/auth/plugin/passkeys).

## Auth state events [#auth-state-events]

The browser forwards `SIGNED_IN`, `SIGNED_OUT`, `TOKEN_REFRESHED` and `PASSWORD_RECOVERY`. Reload identities and passkeys after mutations. For failed actions, use [isAuthError](/auth/plugin/errors) to narrow the error.