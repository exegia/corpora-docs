# Agents and skills (https://docs.exegia.co/support/agents)

<ResourceFile href="/reference/agents/SKILL.md" label="Text-Fabric skill" />
<ResourceFile href="/reference/agents/SYSTEM.md" label="Agent instructions" />

Install the skill as `text-fabric-expert/SKILL.md` in your agent's skills directory. Use the system instructions when configuring a dedicated Text-Fabric assistant. The [bundle README](https://github.com/exegia/corpora-core/blob/0d9678925fcef76ba8ff18111fcc3d066cb2fa0c/agent/text-fabric-expert/README.md) lists its companion resources and verification steps.

## Keep the docs current on release [#keep-the-docs-current-on-release]

Source repositories announce each published release to the docs repository. The docs workflow then refreshes the Fumapress pages and opens a draft PR into `dev`. Copy the template below into the repository's `.github/workflows/notify-docs.yml`.

The template lives in `corpora-docs` at `.github/workflow-templates/notify-docs-release.yml`. Keep the copy in sync with it.

Requirements:

- Secrets `AUTOMATION_APP_ID` and `AUTOMATION_APP_PRIVATE_KEY`, at organization or repository level.
- The GitHub App needs **Contents: write** on `exegia/corpora-docs`.
- A release created with `GITHUB_TOKEN` does not start `release` workflows. Call this template from the release workflow with `uses:` and pass the tag, or trigger it manually with `workflow_dispatch`.

```yaml
# Copy to .github/workflows/notify-docs.yml in a source repository (for example
# corpora-core, corpora-api or homebrew-corpora). When a release is published, it
# sends the docs-release event that corpora-docs listens for, and the docs workflow
# refreshes the Fumapress site in a draft PR against dev.
#
# Required secrets (org or repo level): AUTOMATION_APP_ID, AUTOMATION_APP_PRIVATE_KEY.
# The GitHub App needs Contents: write on corpora-docs.
#
# A release created with GITHUB_TOKEN does not trigger `release` workflows. Call this
# workflow from the release workflow instead (see the `workflow_call` trigger).
name: Notify docs of release

on:
  release:
    types: [published]
  workflow_dispatch:
    inputs:
      tag:
        description: Release tag to announce, for example v1.2.3
        required: true
        type: string
  workflow_call:
    inputs:
      tag:
        description: Release tag to announce, for example v1.2.3
        required: true
        type: string

permissions:
  contents: read

concurrency:
  group: notify-docs-${{ github.repository }}
  cancel-in-progress: false

jobs:
  notify-docs:
    if: github.event_name != 'release' || !github.event.release.prerelease
    runs-on: ubuntu-latest
    steps:
      - name: Resolve release tag
        id: release
        env:
          EVENT_TAG: ${{ github.event.release.tag_name }}
          INPUT_TAG: ${{ inputs.tag }}
        run: echo "tag=${EVENT_TAG:-$INPUT_TAG}" >> "$GITHUB_OUTPUT"

      - name: Create docs token
        id: docs
        uses: actions/create-github-app-token@64ab729a6294000f5aa4a4bc0b73d1f32bc45510 # v3
        with:
          app-id: ${{ secrets.AUTOMATION_APP_ID }}
          private-key: ${{ secrets.AUTOMATION_APP_PRIVATE_KEY }}
          owner: exegia
          repositories: corpora-docs
          permission-contents: write

      - name: Dispatch docs-release
        env:
          GH_TOKEN: ${{ steps.docs.outputs.token }}
          SOURCE_REPO: ${{ github.repository }}
          RELEASE_TAG: ${{ steps.release.outputs.tag }}
        run: |
          set -euo pipefail
          test -n "$RELEASE_TAG"
          gh api --method POST repos/exegia/corpora-docs/dispatches \
            -f event_type=docs-release \
            -F "client_payload[repo]=$SOURCE_REPO" \
            -F "client_payload[tag]=$RELEASE_TAG"
```

Check the result in the docs repository's [review workflow](https://github.com/exegia/corpora-docs/actions/workflows/mirror-sections.yml), which handles `docs-release` events.
