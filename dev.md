# Dev (https://docs.exegia.co/dev)

| Repository | What it owns | CI |
| --- | --- | --- |
| [corpora-core](https://github.com/exegia/corpora-core) | Conversion, corpus validation and shared model definitions | [Actions](https://github.com/exegia/corpora-core/actions) |
| [corpora-api](https://github.com/exegia/corpora-api) | Hosted HTTP and MCP | [Actions](https://github.com/exegia/corpora-api/actions) |
| [corpora-cli](https://github.com/exegia/corpora-cli) | CLI, terminal UI and installation | [Actions](https://github.com/exegia/corpora-cli/actions) |
| [corpora-data](https://github.com/exegia/corpora-data) | Shared migrations and database contracts | [Actions](https://github.com/exegia/corpora-data/actions) |
| [corpora-docs](https://github.com/exegia/corpora-docs) | This site, its navigation and published reference snapshots | [Documentation updates](/contributing/multi-repo-docs) |

## Runtime branches and releases [#runtime-branches-and-releases]

<Steps>
<Step>

### Open a feature PR into dev [#open-a-feature-pr-into-dev]

Branch from `dev` using a type prefix such as `feat/` or `fix/`. Use a Conventional Commit PR title. [Branch rules](https://github.com/exegia/corpora-api/blob/dev/.github/BRANCH-AND-RELEASE-POLICY.md)

</Step>
<Step>

### Run CI and promote to next [#run-ci-and-promote-to-next]

Mark the PR ready for review to run checks. Squash into `dev` after review. The promotion workflow opens the PR into `next`. [PR checks](https://github.com/exegia/corpora-api/actions/workflows/pr.yml) · [Promotions](https://github.com/exegia/corpora-api/actions/workflows/promote.yml)

</Step>
<Step>

### Verify the release [#verify-the-release]

A push to `next` cuts a versioned release branch and opens the release PR into `main`. Check required migrations before production deployment. After merge, verify the tag, publishing run and deployed endpoint. [Release workflow](https://github.com/exegia/corpora-api/actions/workflows/release.yml) · [Published releases](https://github.com/exegia/corpora-api/releases)

</Step>
<Step>

### Refresh the docs [#refresh-the-docs]

Each published release notifies [corpora-docs](https://github.com/exegia/corpora-docs), which opens a draft PR into `dev` with the updated version and reference pages. Review and merge it like any other docs change. The source repository sends the notification with the [release notification template](/support/agents#keep-the-docs-current-on-release).

</Step>
</Steps>
