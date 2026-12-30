# Reference linking in the CLI and Homebrew tap (https://docs.exegia.co/cli/reference-linking)

Use these offline commands to validate a reference and retrieve its selected text:

```bash
corpora references check reference.json
corpora references retrieve endpoint.json --snapshot snapshot.json
```

`check` validates the public Reference model and returns JSON with the same ID.
It does not validate target existence, approve a link, or publish it. `retrieve`
requires exactly one text locator and a full trusted TextSnapshot. It verifies
the pinned CTS URN (including its revision), stream, Unicode-scalar half-open offsets,
exact quote and surrounding context. A stale/missing selection exits 1 with no
stdout; malformed inputs, unsupported selectors or missing core exit 2.
Successful output is JSON: `{"text":"Selected words"}`. It never relocates a
quote, guesses a work, calls Supabase, or writes a document.

The snapshot and immutable identity come from your trusted extraction/inventory
provider. An arbitrary file claiming a revision is not independently proven
original-file evidence. Native PDF/EPUB/HTML selection adapters and authenticated
review belong to the Python service, outside these offline commands.

## Availability [#availability]

As of [Corpora CLI v6.2.0](https://github.com/exegia/corpora-cli/releases/tag/v6.2.0),
the `references` commands use the [`corpora-ref` core](/ref) instead of the dropped
`corpora-linking` 0.1.0 package. `corpora-linking` will never be released again; use
the [corpora-ref guide](/ref) for the current reference and linking library.
The CLI repository carries it as the `corpora-ref` submodule, and each release
attaches the pinned `corpora-ref` wheel. Identity is a revision-pinned CTS URN.
A snapshot is one named stream of text.

From a checkout, initialise the submodule and install the core:

```bash
git submodule update --init corpora-ref
uv pip install ./corpora-ref
```

Normal CLI commands and `references --help` import the core lazily. If it is
missing, a `references` command exits 2 and tells you to install `corpora-ref`
or reinstall the CLI.

Example snapshot (synthetic text and URN):

```json
{"urn":"urn:cts:demo:group.work.r1:","stream_id":"body","text":"Before. Linked words. After."}
```

Matching endpoint:

```json
{"urn":"urn:cts:demo:group.work.r1:","locators":[{"stream_id":"body","start":8,"end":20,"exact":"Linked words","prefix":"Before. ","suffix":". After.","normalization":"preserve"}]}
```

## Release sequence [#release-sequence]

1. Verify CLI tests and the installed CLI wheel against the released core.
2. Release the CLI through dev → next → release → main with a new VERSION.
3. The release workflow requests the formula bump for the actual **CLI tag**. It
   calculates the tarball checksum and updates Formula/cli.rb on main.
4. The bump workflow validates the updated main formula on macOS. Its test
   retrieves an exact selection through the installed CLI and rejects a stale
   revision, alongside the existing conversion/validation round trip.

The corpora-py dependency floor remains unchanged: these offline commands use
the standalone core directly and do not require an authenticated API. Format adapters, persistent review and the API remain Corpora services.
No fabricated package version or release checksum is used.

## Create a link and try retrieval [#create-a-link-and-try-retrieval]

![Actual command output from the offline demo](/images/cli/corpora-references.gif)

From a [CLI checkout](https://github.com/exegia/corpora-cli), install dependencies with `uv sync`, then run:

```bash
# Use a fresh directory: the example refuses to replace an existing stable ID.
uv run python recordings/reference_demo.py demo-link
uv run corpora references check demo-link/reference.json
uv run corpora references retrieve demo-link/target.json \
  --snapshot demo-link/target-snapshot.json
```

The Python example creates a manual link from a selected sentence in a reader’s
notes to a passage in another work. It verifies both quotes against their pinned
snapshots and saves the reference plus both endpoints. The target contains an
emoji, demonstrating that offsets count Unicode scalars rather than UTF-16 units.
Quotes that occur more than once are rejected instead of picking the first.

Retrieval prints:

```json
{"text": "Love your neighbor as yourself."}
```

The link is resolved, pending review, and draft. Local creation does not approve
it, upload it, or publish it into C-USX. The sample hashes its synthetic text
streams to distinguish versions; this is not original PDF/EPUB/HTML evidence.
No paragraph IDs or sentence numbering are required.

Try the same selection against the revised snapshot:

```bash
uv run corpora references retrieve demo-link/target.json \
  --snapshot demo-link/stale-snapshot.json
```

It exits 1 with no selected text on stdout, even though the quote still appears
in the new version. Nothing is silently relocated.

### Select text and create a reference [#select-text-and-create-a-reference]

Select the source and target passages, then create the reference:

```bash
corpora references select --snapshot demo-link/source-snapshot.json \
  --quote "Love your neighbor." -o demo-link/cli-source.json
corpora references select --snapshot demo-link/target-snapshot.json \
  --quote "Love your neighbor as yourself." -o demo-link/cli-target.json
corpora references create --source demo-link/cli-source.json --target demo-link/cli-target.json \
  --source-snapshot demo-link/source-snapshot.json \
  --target-snapshot demo-link/target-snapshot.json \
  --relationship core:related --creator local-reader -o demo-link/cli-reference.json
```

A repeated quote requires explicit zero-based, half-open `--start` / `--end`
bounds in the named stream. Offsets count Unicode scalars using the snapshot’s
normalization policy. Creation verifies selected source/target text against their
snapshots, preserves a stable ID, and leaves review pending and publication draft.
A whole-work target needs no locator or target snapshot; its identity is retained
as unresolved because this offline command has no catalog authority. Scripture
and native-format targets likewise remain unresolved for the service to verify.
Existing output files are refused, so another invocation cannot replace a link ID.

### C-USX direction [#c-usx-direction]

The released CLI converter still outputs `.corpus`. Corpora’s Python integration
can bind anchors and export approved links into supplied C-USX XML. General
source-document-to-C-USX conversion is being added separately; naming an output
file `.cusx` does not make a corpus archive into C-USX.

Working references remain database-authoritative; approved C-USX exports carry
matching IDs. Native-format adapters, review, permissions and synchronization
belong to the service integration, outside these offline commands.

### Re-record the GIF [#re-record-the-gif]

```bash
uv run --with pillow python recordings/record_reference_demo.py
```

The recorder executes the actual example and CLI, verifies outputs and exit
codes, and renders captured command results into a GIF plus a text transcript.
Pillow is a documentation-only rendering dependency.