# Corpora Docs

This repository publishes [docs.exegia.co](https://docs.exegia.co). The Astro/Fumapress application lives in `docs/`. Edit its guides in `docs/content/`. The previous backend README remains in `backend/README.md`.

Use Node 24, npm and Python 3. Run `make setup` to install the locked dependencies, `npm --prefix docs run dev` to preview, and `make ci` for the typecheck, production build, generated API pages and navigation checks. The site build reads the checked-in section mirrors and Core snapshot offline.

## Publishing

Open a feature PR against `dev`. Ready PRs run the docs typecheck, site build and navigation checks. The daily promotion merges reviewed work from `dev` into `next`, where automation cuts a draft `release/vX.Y.Z` PR. A merge to `main` builds the static site, then uses the automation App to push the verified output to `gh-pages` with Git. GitHub Pages serves it at `docs.exegia.co`. Readers can search the generated index in their browser.

Release PRs run `make pack` to archive the static build. Pages publishes from the root of `gh-pages`. To restore a previous site, revert its publication commit on that branch.

[Documentation ownership and release updates](contributing/multi-repo-docs.mdx) · [Site implementation](docs/README.md)
