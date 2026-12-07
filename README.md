# Corpora Docs

This repository publishes [docs.exegia.co](https://docs.exegia.co). The Astro/Fumapress application lives in `docs/`. Edit its guides in `docs/content/`. The previous backend README remains in `backend/README.md`.

Use Node 24, npm and Python 3. Run `make setup` to install the locked dependencies, `npm --prefix docs run dev` to preview, and `make ci` for the typecheck, production build, generated API pages and navigation checks. The site build reads the checked-in section mirrors and Core snapshot offline.

## Publishing

Open a feature PR against the current `release/vX.Y.Z`. The ready PR runs the docs checks. The release PR merges into `main`, the production branch for the docs-only Vercel project `corpora-apps/corpora-api-docs`. Its Root Directory is `docs`, with source files outside the root included for the mirrors. The project retains the custom hostname and its deployment history.

Before promotion, record the current deployment ID with `vercel inspect docs.exegia.co --scope corpora-apps --json`. Check the preview using `vercel curl / --deployment <preview-url> --scope corpora-apps`. To restore a previously verified production deployment, run `vercel rollback <deployment-id> --scope corpora-apps` from a checkout linked to this docs project and verify the public routes.

[Documentation ownership and release updates](contributing/multi-repo-docs.mdx) · [Site implementation](docs/README.md)
