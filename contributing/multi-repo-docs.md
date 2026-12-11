# Updating documentation (https://docs.exegia.co/contributing/multi-repo-docs)

Edit shared guides and navigation in `exegia/corpora-docs`. Runtime repositories own their code, migrations, release notes and schemas. A change to this site ships through the docs repository's release PR.

| Change | Source of truth | Update here |
| --- | --- | --- |
| Hosted HTTP API | Deployed [OpenAPI](https://api.exegia.co/v1/openapi.json) | Review `docs/openapi.json`, examples, endpoint index and auth requirements. Keep published operation URLs. |
| GraphQL and hosted MCP | Gateway SDL and tool definitions in the API release | Refresh the SDL and local explorer instructions. Verify the tools and host prompts on the intended MCP server. Label development-only capabilities. |
| CLI and local MCP | Released CLI in `exegia/corpora-cli` | Each CLI release starts the **Update CLI guide** workflow, which opens a PR into `dev` when readers would notice a change. Review it against the released commands: CLI help, installation, sidecar, and saved-job examples. |
| Core | Released models, generated bindings and validators in `exegia/corpora-core` | Run `python3 docs/scripts/refresh-core-reference.py /path/to/corpora-core <reviewed-revision>`. Commit the snapshot and verify model downloads. |
| Data and Python | Reviewed database migrations and published Python releases | Update public contracts, prerequisites and compatibility notes. Confirm deployment before describing a migration as live. |
| Auth, UI, Text-Fabric and other libraries | Their release tags or registered source documentation | Review the appropriate guide in `docs/content/`. Register a new release source in `sections/releases.json`. |

Whenever a Core, CLI or API feature merges to production, update the owning repository’s section here. Link the docs change to the production merge, describe the released behavior, and verify the published page after the docs release.

## From an upstream release to a docs PR [#from-an-upstream-release-to-a-docs-pr]

1. The [documentation update workflow](https://github.com/exegia/corpora-docs/actions/workflows/mirror-sections.yml) checks stable GitHub releases and the live API contract daily at 06:00 UTC. It also accepts manual runs, the existing `docs-updated` dispatch and `docs-release`.
2. Changed inputs open a draft PR against `dev`. Read the changes since the previous tag. Edit affected prose and examples. For releases without new features, explain when the existing guides already cover the release. A pending refresh PR keeps its edits until review concludes. The next run picks up subsequent changes.
3. Mark the PR ready, verify its Vercel preview, then merge it into `dev` for promotion to `next`. Merging the release PR to `main` publishes the site. Check the public guide, its sidebar entry and any changed downloads.

Source release workflows can notify the docs job as soon as a release is published. Reuse the organization automation App to mint a token scoped to `exegia/corpora-docs` with contents write access. The sender only needs to dispatch the event:

```sh
gh api --method POST repos/exegia/corpora-docs/dispatches -f event_type=docs-release
```

The receiving workflow independently fetches source data. The docs App needs read access to the private Data, Python and Text-Fabric repositories for release tags. Only public-facing guides and the reviewed tag enter the docs PR.

## Library guides [#library-guides]

Library guides live in `docs/content/<library>/`. Each folder's `meta.json` sets its sidebar order, and `docs/press.config.tsx` sets the stable URLs for the libraries. The Auth guide is maintained in this repository. The Context-Fabric snapshot is archived under `docs/content/archive/`.
