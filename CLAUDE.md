# corpora-docs — Codebase Guide

## Purpose

This repository builds and publishes [docs.exegia.co](https://docs.exegia.co), the documentation site for every Corpora project. It holds guides, the API reference and product specs. It holds no product code: each project lives in its own `exegia/*` repository and is documented here.

The agent brief in [AGENTS.md](AGENTS.md) applies to every task and is imported here:

@AGENTS.md

Also read the contributor guide at [docs/content/contributing/multi-repo-docs.mdx](docs/content/contributing/multi-repo-docs.mdx).

---

## Repository Structure

```text
corpora-docs/
├── docs/                         # The Astro + Fumapress site
│   ├── content/                  # Every published page (MDX) and sidebar (meta.json)
│   │   ├── index.mdx, install.mdx, dev.mdx
│   │   ├── api/  graphql/  cli/  mcp-tools/  core/  data/  auth/   # "Libraries"
│   │   ├── project/              # Product overview, personas, spec, design briefs
│   │   ├── contributing/         # How this site is maintained
│   │   └── support/
│   ├── public/                   # Static files, served from the site root
│   │   ├── images/               # Screenshots, recordings, persona avatars
│   │   ├── auth/                 # Images for the auth section
│   │   └── reference/            # Pinned Core model snapshot, GraphQL schema
│   ├── src/                      # MDX components and content config
│   ├── scripts/                  # Build-time generators (model reference, OpenAPI patch)
│   ├── openapi.json              # Deployed API contract; API pages are generated from it
│   ├── press.config.tsx          # Fumapress site config
│   └── package.json, bun.lock
├── .github/
│   ├── scripts/                  # Release, version, changelog and site-check scripts
│   ├── workflows/                # PR checks, promotion, release, Pages publish
│   ├── rulesets/                 # Branch rulesets applied with `make rulesets-apply`
│   └── actions/setup/            # Shared toolchain setup for CI
├── Makefile                      # Entry point for checks and release steps
├── VERSION, CHANGELOG.md
├── AGENTS.md                     # Short agent brief
└── README.md
```

There is no Mintlify site any more. Do not add `docs.json`, root-level `.mdx` pages, or section mirrors.

---

## Tech Stack

| Concern | Detail |
| --- | --- |
| Site | [Astro](https://astro.build) with `@fumapress/astro` and Fumadocs UI |
| Content | MDX with front matter (`title`, `description`); sidebars in `meta.json` |
| API reference | `fumadocs-openapi`, one page per operation in `docs/openapi.json` |
| Package manager | Bun (`docs/bun.lock`) |
| Runtime | Node 24, Python 3 for the check and release scripts |
| Hosting | GitHub Pages from the `gh-pages` branch, at `docs.exegia.co` |

---

## Commands

Run from the repository root unless noted.

```bash
make setup        # install the locked site dependencies
make ci           # typecheck, build, then verify sidebar, API pages and links
make pack         # make ci, then archive the site to dist/corpora-docs.tar.gz
make bump-info    # show the version the next release would get
make help         # list every target
```

Preview locally from `docs/`:

```bash
bun install
bun run dev       # live preview
bun run build     # static build into docs/dist
```

`make ci` ends with `.github/scripts/check_site.py docs/dist`. That script lists pages, anchors and files that must exist in the build. When you remove or rename a page, update it in the same change.

---

## Writing and Editing Pages

- Add a page as `docs/content/<section>/<name>.mdx` with `title` and `description` front matter.
- List the page in that folder's `meta.json`, or it will not appear in the sidebar.
- Put images in `docs/public/` and link them from the site root: `/images/cli/corpora-help.svg`.
- Pages are MDX: a bare `<`, `{` or `}` in prose breaks the build. Put them in code spans or escape them.
- Keep published URLs stable. API operation URLs come from `operationId` and must not change.
- Document released behaviour only. Check a claim against the released source or help text, and link the release or merged change that shipped it. Label anything that is development-only.
- Do not hand-edit `docs/openapi.json` or `docs/public/reference/`. Refresh them with their scripts (below).

### Upstream inputs

| Input | Refresh with |
| --- | --- |
| Deployed API contract and latest release tags | `python3 .github/scripts/release-inputs.py` (writes files; review the diff) |
| Core model snapshot | `python3 docs/scripts/refresh-core-reference.py /path/to/corpora-core <revision>`; pin the revision the released API uses |
| CLI guide | The **Update CLI guide** workflow opens a PR on each CLI release |

---

## Branches and Releases

Work moves `feature branch → dev → next → release/vX.Y.Z → main`, and every step is a pull request.

- **Branch names:** `<type>/<slug>`, where type is a Conventional Commit type (`docs/`, `fix/`, `ci/`, `chore/`…). `make pr-guard` rejects anything else.
- **PR titles:** Conventional Commit form, for example `docs(cli): describe saved jobs`.
- **Base branch:** always `dev`. Never open a PR straight to `next` or `main`.
- **Commits:** gitmoji plus Conventional Commit, for example `📝 docs(cli): Describe saved jobs`.
- **Required checks on a PR:** `guard`, `check`, `Detect hardcoded secrets`. Review threads must be resolved before merge.

Release steps, each reproducible with `make`:

1. **Promote:** the **Promote to next** workflow (daily, or run by hand) opens `dev → next` with the next version.
2. **Cut:** a push to `next` creates `release/vX.Y.Z` and a draft PR into `main`.
3. **Release:** merging that PR tags `vX.Y.Z`, publishes the GitHub release, builds the site and pushes it to `gh-pages`.
4. **Sync:** automation merges `main` back into `next` and `dev`.

`next` and `main` accept merge commits only. `dev` accepts squash or merge.

---

## Secret Scan

Gitleaks runs on every PR (the PR's commit range) and on pushes to `dev`, `next` and `main` (full history, including `gh-pages`).

Guides contain sample values such as `YOUR_ANON_KEY` and abbreviated JWTs, which the scanner flags. When a flagged value is a documented placeholder, add its fingerprint to `.gitleaksignore` with a comment. Fingerprints include the commit SHA, so:

- A squash merge changes the SHA and the entry must be re-keyed. Prefer a merge commit for PRs that add such entries.
- Each release republishes `llms-full.txt` on `gh-pages`. If sample values moved, the next full-history scan fails until the new fingerprints are added.

Never add a fingerprint for a real credential. Rotate it instead.

---

## Related Repositories

| Repository | Documented in |
| --- | --- |
| [corpora-api](https://github.com/exegia/corpora-api) | `docs/content/api/`, `graphql/` |
| [corpora-cli](https://github.com/exegia/corpora-cli) | `docs/content/cli/` |
| [corpora-data](https://github.com/exegia/corpora-data) | `docs/content/data/` |
| [corpora-auth](https://github.com/exegia/corpora-auth) | `docs/content/auth/` |
| [corpora-ref](https://github.com/exegia/corpora-ref) | `docs/content/ref/` |
| [corpora-ui](https://github.com/exegia/corpora-ui), [corpora-web](https://github.com/exegia/corpora-web) | `docs/content/project/` |
| [corpora-linking](https://github.com/exegia/corpora-linking) | `docs/content/cli/reference-linking.mdx` |
| [corpora-template](https://github.com/exegia/corpora-template) | Source of the release workflow in `.github/` |
