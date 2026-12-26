# CLI (https://docs.exegia.co/cli)

The CLI is the local execution layer. Its terminal UI and client-side sidecar run Core tools for demanding conversion and validation jobs. Local MCP and Context-Fabric CLI integrations also belong here. [Repository responsibilities](/api/architecture#repository-responsibilities)

## Install [#install]

With Python 3.13 or newer on your path:

```bash
curl -fsSL https://raw.githubusercontent.com/exegia/corpora-cli/main/install.sh | bash
corpora --help
```

The script builds `corpora` into `~/.corpora` and links it into `~/.local/bin`. Pass `-s -- --version vX.Y.Z` to Bash to pin a release, or `-s -- --uninstall` to remove it.

From v4.0.0 the CLI is no longer distributed through Homebrew. If you installed it with `brew install exegia/corpora/cli`, uninstall that copy and use the script.

## Set up the reader [#set-up-the-reader]

With Git, uv, and Python 3.13, install the Core validator and reader in their locked environment. Run these commands from the directory where you want to keep the Core checkout.

```bash
git clone https://github.com/exegia/corpora-core.git
uv sync --locked --project corpora-core/packages/corpus-validate
export CORPORA_VALIDATE_BIN="$PWD/corpora-core/packages/corpus-validate/.venv/bin/corpora-validate"
export CORPORA_CORE_PYTHON="$PWD/corpora-core/packages/corpus-validate/.venv/bin/python"
```

Try the five-word example:

```bash
curl -fsSL https://docs.exegia.co/fixtures/tiny.corpus -o tiny.corpus
corpora validate tiny.corpus --json
corpora show tiny.corpus --ref Mini --limit 1 --json
```

The first command after download reports `valid: true`. The second returns the passage “In the gap and out.”

<Accordions>
<Accordion title="Set up conversion tools for EPUB, TEI, or PDF">
Install the helper for your source format and place it on `PATH`, or set its executable path explicitly.

| For | Tools | Variables |
| --- | --- | --- |
| EPUB | `corpora-epub-check`, `epub-to-tf` | `CORPORA_EPUB_CHECK_BIN`, `CORPORA_EPUB_TO_TF_BIN` |
| TEI | `tei-to-tf`, and `corpora-segment` for TEI without `w` elements | `CORPORA_TEI_TO_TF_BIN`, `CORPORA_SEGMENT_BIN` |
| PDF | `pdf-to-tf`, `corpora-pdf-extract`, `corpora-segment` | `CORPORA_PDF_TO_TF_BIN`, `CORPORA_PDF_EXTRACT_BIN`, `CORPORA_SEGMENT_BIN` |
| `validate`, `show` | `corpora-validate` | `CORPORA_VALIDATE_BIN`, `CORPORA_CORE_PYTHON` |
| `explore`, `graph` | `corpora-report-worker` | `CORPORA_REPORT_WORKER_BIN` |
| `tui` | [Cargo](https://doc.rust-lang.org/cargo/), for the first launch | `CORPORA_RATATUI_BIN` to use a built binary |

From v4.2.0, TEI and PDF conversions produce word slots and need the Core segmenter. Build it from the directory that holds your Core checkout and point the CLI at it:

```bash
cargo build --release --manifest-path corpora-core/Cargo.toml -p corpora-core --features segment --bin corpora-segment
export CORPORA_SEGMENT_BIN="$PWD/corpora-core/target/release/corpora-segment"
```

PDF conversion stops with exit code 2 and names the tool when it is missing. TEI that already has `w` elements converts without it. A `--segmenter PATH` you pass after `--` takes precedence.

Follow the Core setup for [EPUB](https://github.com/exegia/corpora-core/tree/dev/packages/epub-to-tf), [TEI](https://github.com/exegia/corpora-core/tree/dev/packages/tei-to-tf), or [PDF](https://github.com/exegia/corpora-core/tree/dev/packages/pdf-to-tf).
</Accordion>
</Accordions>

## Save an EPUB job [#save-an-epub-job]

A signed-in owner can follow a local EPUB conversion and download its full bundle afterwards. The conversion still runs on your computer with Core's `corpora-epub-check` and `epub-to-tf`. Set `CORPORA_USER_TOKEN` to your Supabase user access token.

```sh
JOB_ID=$(uuidgen)
corpora convert book.epub -o book-tf --job-id "$JOB_ID"
```

Use `--save-job` instead of `--job-id` to have the CLI create the ID and print it. `--api-url` selects a local or preview API, and `--repair` or `--max-slots` configure conversion. Retry with the same ID, source, output and options to resume a transfer.

```sh
corpora sidecar job "$JOB_ID"              # current progress
corpora sidecar job "$JOB_ID" -o book.zip  # download the verified bundle
```

[Poll the job and download the ZIP over HTTP](/api/endpoints#local-epub-jobs).

## Commands [#commands]

<Tabs items={["Convert and check","Read and link","Explore","Integrate"]}>
<Tab value="Convert and check">
<a id="convert" href="/cli/commands#convert">Convert a source</a> into a TF bundle. <a id="validate" href="/cli/commands#validate">Validate the bundle</a> with both loaders. <a id="schema-and-reconcile" href="/cli/commands#schema-and-reconcile">Compare it to the source</a> to find missing structure.
</Tab>

<Tab value="Read and link">
<a id="show" href="/cli/commands#show">Browse a section or node</a>, open the <a id="tui" href="/cli/tui">terminal app</a>, or <a id="references" href="/cli/commands#references">link exact passages</a> from offline snapshots.
</Tab>

<Tab value="Explore">
<a id="explore" href="/cli/commands#explore-and-graph">Write an inventory</a> of a dataset's node types and features, or <a id="graph" href="/cli/commands#explore-and-graph">export its knowledge graph</a> as a site you can browse.
</Tab>

<Tab value="Integrate">
<a id="sidecar" href="/cli/sidecar">Serve EPUB jobs to the desktop app</a>, or <a id="save-job" href="#save-an-epub-job">save a job to your account</a>.
</Tab>
</Tabs>

These commands ship in [Corpora CLI v6.4.0](https://github.com/exegia/corpora-cli/releases/tag/v6.4.0). Use `corpora COMMAND --help` for command-specific options.

<Accordions>
<Accordion title="Changed in v4.0.0">
| Before | Now |
| --- | --- |
| `brew install exegia/corpora/cli` | The [install script](#install) |
| `corpora epub-handoff` | `corpora convert --job-id` and `corpora sidecar job` |
| `corpora convert-epub` | `corpora convert` |
| `corpora doc4cf inventory` | `corpora explore` and `corpora graph` |
| `corpora rex` | Removed |
</Accordion>
</Accordions>

## Run the same operations over HTTP [#run-the-same-operations-over-http]

The commands above run locally. To use the hosted API from a shell, use a signed upload for archive validation and a corpus UUID for reads. The examples use the [five-word tutorial archive](https://docs.exegia.co/fixtures/tiny.corpus).

| Task | Local command | Hosted endpoint and credential |
| --- | --- | --- |
| Validate an archive | `corpora validate tiny.corpus --json` | `POST /v1/validate` with JSON field `upload_id` and a signed-in user's token |
| Read one passage | `corpora show tiny.corpus --ref Mini --limit 1 --json` | `GET /v1/corpora/{corpus_id}/content?ref=Mini&limit=1` after import. Send a user token for a private corpus |
| Convert TEI | `corpora convert edition.xml -o edition-tf -- --choice edited` | `POST /v1/conversions/tei-to-tf?choice=edited` with multipart field `file` and a trusted service token |

**Validate.** [Create and complete a signed upload](/api/corpus-workflow#create-and-complete-a-signed-upload)
for `tiny.corpus` using your signed-in user token. Stop before importing the file.
Keep `UPLOAD_ID` and `USER_TOKEN` in the same shell. The hosted preflight accepts up
to 200,000,000 bytes. Run `corpora validate tiny.corpus` locally for a full load.

```bash
curl --fail-with-body -sS https://api.exegia.co/v1/validate \
  -H "Authorization: Bearer $USER_TOKEN" -H 'Content-Type: application/json' \
  -d "$(jq -n --arg id "$UPLOAD_ID" '{upload_id:$id}')" |
  jq '{filename,valid,verification,reasons}'
```

```json
{"filename":"tiny.corpus","valid":true,"verification":"unverified","reasons":[]}
```

**Read.** Set `CORPUS_ID` to the managed corpus containing that archive. This request takes no body. The selected response fields show the first passage.

```bash
curl --fail-with-body -sS \
  "https://api.exegia.co/v1/corpora/$CORPUS_ID/content?ref=Mini&limit=1" \
  -H "Authorization: Bearer $USER_TOKEN" | jq '{total,text:.passages[0].text}'
```

```json
{"total":1,"text":"In the gap and out."}
```

**Convert TEI.** From a trusted service environment, send the TEI file and write the **HTTP 200 ZIP response** to disk. The response headers include `X-Conversion-Status`, `X-Source-SHA256`, and `X-Artifact-SHA256`.

```bash
curl --fail -sS -D edition.headers -o edition.zip \
  -H "Authorization: Bearer $SERVICE_TOKEN" -F 'file=@edition.xml' \
  'https://api.exegia.co/v1/conversions/tei-to-tf?choice=edited'
```

The existing unversioned `/convert` service has its own contract. [Hosted endpoint directory](/api/endpoints) · [Core request and response examples](/core)

## Exit codes [#exit-codes]

If `corpora --help` works but `show` or `validate` exits 2, check both executable paths in [reader setup](#set-up-the-reader). For a conversion error, inspect stderr. Use `--json` on `validate` to inspect the verdict.

| Code | Meaning |
| --- | --- |
| `0` | Success |
| `1` | The work ran and failed, for example blocking EPUB issues, a PDF below the score gate or an invalid corpus |
| `2` | The request was wrong, for example a missing file, a bad option, an existing output or a missing corpora-core tool |
| `130` | A conversion was cancelled |