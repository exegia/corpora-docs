<div align="center">
  <img src="docs/public/corpora-logo.svg" alt="Corpora" width="120" />

# corpora-docs

[![Release](https://img.shields.io/github/v/release/exegia/corpora-docs?style=flat-square)](https://github.com/exegia/corpora-docs/releases)
[![Pages](https://img.shields.io/github/actions/workflow/status/exegia/corpora-docs/pages.yml?branch=main&label=pages&style=flat-square)](https://github.com/exegia/corpora-docs/actions/workflows/pages.yml)
[![Site](https://img.shields.io/website?url=https%3A%2F%2Fdocs.exegia.co&label=docs.exegia.co&style=flat-square)](https://docs.exegia.co)
[![Secret scan](https://img.shields.io/github/actions/workflow/status/exegia/corpora-docs/secret-scan.yml?branch=main&label=secret%20scan&style=flat-square)](https://github.com/exegia/corpora-docs/actions/workflows/secret-scan.yml)

**📚 One documentation site for every Corpora project: guides, API reference and product specs, published at [docs.exegia.co](https://docs.exegia.co).**

[Read the docs](https://docs.exegia.co) · [Releases](https://github.com/exegia/corpora-docs/releases) · [Changelog](CHANGELOG.md)

</div>

## Overview

This repository builds and publishes [docs.exegia.co](https://docs.exegia.co).
The site is an [Astro](https://astro.build) application using Fumapress, and
it lives in `docs/`. Every guide is an MDX file under `docs/content/`.

The source code of each Corpora project lives in its own repository. This one
holds the documentation for all of them, so readers have a single place to
look.

## ✨ What is on the site

| Section | Covers | Source |
| --- | --- | --- |
| [Install](https://docs.exegia.co/install) and [Develop](https://docs.exegia.co/dev) | Getting the tools and a local stack running | `docs/content/install.mdx`, `dev.mdx` |
| [API](https://docs.exegia.co/api) and [GraphQL](https://docs.exegia.co/graphql) | Every hosted HTTP operation, generated from the deployed OpenAPI contract, plus the GraphQL schema and explorer | `docs/content/api/`, `graphql/`, `docs/openapi.json` |
| [CLI](https://docs.exegia.co/cli) | Converting, validating and inspecting corpora from a terminal | `docs/content/cli/` |
| [MCP tools](https://docs.exegia.co/mcp-tools) | Tools that AI assistants can call | `docs/content/mcp-tools/` |
| [Data](https://docs.exegia.co/data) and [Backend](https://docs.exegia.co/backend) | Database, storage and the local Supabase stack | `docs/content/data/`, `docs/content/backend/` |
| [Auth](https://docs.exegia.co/auth) | The Supabase authentication plugin and its components | `docs/content/auth/` |
| [The project](https://docs.exegia.co/project/overview) | Product overview, specification and design briefs | `docs/content/project/` |

## 🚀 Quick start

You need [Bun](https://bun.sh), Node 24 and Python 3.

```bash
git clone https://github.com/exegia/corpora-docs.git
cd corpora-docs/docs
bun install
bun run dev
```

Open the address that `bun run dev` prints. Edit any file under
`docs/content/` and the page reloads.

To add a page, create an `.mdx` file with a `title` and `description` in its
front matter, then list it in the `meta.json` of the same folder so it appears
in the sidebar. Images go in `docs/public/` and are linked from the site root,
for example `/images/cli/corpora-help.svg`.

## ✅ Checks

Run the same checks as CI from the repository root before you open a PR:

```bash
make ci
```

| Command | What it does |
| --- | --- |
| `make setup` | Installs the locked site dependencies |
| `make ci` | Typechecks, builds the site and verifies the sidebar, API pages and cross-guide links |
| `make pack` | Runs `make ci`, then archives the static site as `dist/corpora-docs.tar.gz` |
| `make bump-info` | Shows the version the next release would get |
| `make help` | Lists every target |

## 📦 Publishing

Work moves through three branches, and each step is a pull request.

```mermaid
graph LR
    A[feature branch] -->|PR| B[dev]
    B -->|promote| C[next]
    C -->|release/vX.Y.Z| D[main]
    D -->|build| E[gh-pages]
    E --> F[docs.exegia.co]
```

1. Open a PR against `dev`. Name the branch `<type>/<slug>` and give the PR a
   Conventional Commit title, for example `docs(cli): describe saved jobs`.
2. A daily promotion opens a `dev` → `next` PR. You can also start it by hand
   from the **Promote to next** workflow.
3. A push to `next` cuts a draft `release/vX.Y.Z` PR into `main`.
4. Merging that PR tags the release, builds the static site and pushes it to
   `gh-pages`. GitHub Pages serves it at `docs.exegia.co`.

To restore an earlier version of the site, revert its publication commit on
`gh-pages`.

## 🔗 Corpora repositories

Each guide documents a project that lives in its own repository. When one of
them ships a release, review the matching section here.

| Repository | What it is | Documented in |
| --- | --- | --- |
| [corpora-api](https://github.com/exegia/corpora-api) | Hosted HTTP and GraphQL API | [API](https://docs.exegia.co/api), [GraphQL](https://docs.exegia.co/graphql) |
| [corpora-cli](https://github.com/exegia/corpora-cli) | Terminal tools for converting and validating corpora | [CLI](https://docs.exegia.co/cli) |
| [corpora-py](https://github.com/exegia/corpora-py) 🔒 | Python FastAPI service and MCP tools | [MCP tools](https://docs.exegia.co/mcp-tools) |
| [corpora-data](https://github.com/exegia/corpora-data) 🔒 | Supabase schema, migrations and local stack | [Data](https://docs.exegia.co/data), [Backend](https://docs.exegia.co/backend) |
| [corpora-auth](https://github.com/exegia/corpora-auth) | Supabase authentication plugin for Tauri v2, with an auth UI kit | [Auth](https://docs.exegia.co/auth) |
| [corpora-ui](https://github.com/exegia/corpora-ui) | Shared UI components and libraries | [The project](https://docs.exegia.co/project/overview) |
| [corpora-web](https://github.com/exegia/corpora-web) | Web application | [The project](https://docs.exegia.co/project/overview) |
| [corpora-desktop](https://github.com/exegia/corpora-desktop) | Desktop application: a Tauri v2 shell for corpora-web | [The project](https://docs.exegia.co/project/overview) |
| [gpui-corpora](https://github.com/exegia/gpui-corpora) | Desktop workspace built with Rust, GPUI and Ely | Not yet documented |
| [corpora-linking](https://github.com/exegia/corpora-linking) | Reference linking integration | [Reference linking](https://docs.exegia.co/cli/reference-linking) |
| [corpora-tf](https://github.com/exegia/corpora-tf) 🔒 | Adapter between the Corpora model and Text-Fabric | Not yet documented |
| [corpora-context-fabric](https://github.com/exegia/corpora-context-fabric) | Context-Fabric, the successor to Text-Fabric | Not yet documented |
| [corpora-template](https://github.com/exegia/corpora-template) | Repository template that this release workflow comes from | — |

🔒 marks a private repository. You need access to the `exegia` organization to
open it.

## 🤝 Contributing

Read [Documentation ownership and release updates](docs/content/contributing/multi-repo-docs.mdx)
before you change a guide. It says which repository owns each section and what
to review when that repository ships a release.

Keep claims tied to released behaviour. When a guide describes a shipped
feature, link the release or the merged change that shipped it.
