# Commands and arguments (https://docs.exegia.co/cli/commands)

## convert [#convert]

```console
$ corpora convert field-guide.epub -o field-guide-tf
validating: Checking the EPUB
converting: Writing Text-Fabric
finalizing: Publishing the bundle
/Users/you/field-guide-tf
```

```bash
corpora convert edition.xml -o edition-tf -- --choice edited
corpora convert scan.pdf -o scan-tf -- --languages eng+heb
```

<Accordions>
<Accordion title="Options and arguments">

| Option | What it does |
| --- | --- |
| `SOURCE` | An EPUB, a TEI file or folder, or a PDF |
| `-f`, `--format` | `epub`, `tei` or `pdf`. Guessed from the extension |
| `-o`, `--output` | A new folder for the bundle. Default `./<source-name>-tf`; an existing one is never overwritten |
| `--repair` | EPUB only: apply the core's audited fixes, such as HTML entities like `&nbsp;`. Every fix is logged in the bundle |
| `--max-slots` | EPUB: character limit, default `8000000`, with no upper ceiling. TEI: word limit, default the converter's `1000000` |
| `--job-id UUID` | EPUB only: [save progress and the bundle](/cli#save-an-epub-job) to your account. Reuse the ID to retry |
| `--save-job` | EPUB only: create that job ID for you and print it |
| `--api-url` | API origin for the saved job |
| `-- OPTIONS` | TEI and PDF only: passed to `tei-to-tf` or `pdf-to-tf` unchanged |

</Accordion>
</Accordions>

Standard output has one line: the bundle path, or the job ID when you pass `--job-id` or `--save-job`.

**Limits.** An EPUB can be up to 500 MiB (500 MiB unpacked, 128 MiB per file, 1,024 files). A book longer than `--max-slots` characters stops early:

```console
$ corpora convert field-guide.epub -o tiny-tf --max-slots 100
validating: Checking the EPUB
❌ error: EPUB_LIMIT: Reading and note projection exceeds 100 character slots (<archive>)
❌ error: EPUB validation found blocking issues.
```

Raise the limit and run it again, for example `--max-slots 20000000`. Covers and other pages marked outside the reading order are kept, but separately from the main text.

## validate [#validate]

![Recorded terminal output for a valid corpus, with passing Text-Fabric and Context-Fabric loader checks.](/images/cli/corpora-validate.svg)

`CORPUS` is a bundle folder from `convert`, or a raw Text-Fabric `.zip` or a `.corpus` archive. `--json` prints the verdict as one JSON object, errors included.

For a converted TEI bundle, `--tei-report DIR` writes an offline feature coverage report to a new folder and prints that folder instead of running the loader checks. A failed coverage check exits 1. Run `corpora validate` again without the option when you need both.

## show [#show]

```console
$ corpora show edition-tf --ref "6a340ca4cc9f344c3a03 2:body"

📄 6a340ca4cc9f344c3a03 2:body
ref                               passage
──────────────────────────────────────────────────────────────
6a340ca4cc9f344c3a03 2:body 1     First letterDear Ada, é😀. Asmall note
                                  remains.See above.
```

<Accordions>
<Accordion title="Options and arguments">

| Option | What it does |
| --- | --- |
| `CORPUS` | A bundle folder or an archive, as for `validate` |
| *(none)* | Print the section tree and node types |
| `--ref` | Print the passages under a section. `--text-format` picks a Text-Fabric format |
| `--node` | Print one node: type, slots, features and context |
| `--sections` | List one level of sections; `--parent REF` lists the ones under a section |
| `--versions` | Print the version history |
| `--offset`, `--limit` | Page through passages or sections. Default limit `50` |
| `--json` | Print core's result as one JSON object |

</Accordion>
</Accordions>

## schema and reconcile [#schema-and-reconcile]

`validate` asks whether a corpus is sound. These two ask whether it still matches its source.

```bash
corpora schema book.epub -o book.schema.json
corpora reconcile book-tf --schema book.schema.json --yes --report report.md
```

<Accordions>
<Accordion title="Options and arguments">

| `schema` option | What it does |
| --- | --- |
| `DOCUMENT` | Source: EPUB, TEI/XML, Markdown or text |
| `-f`, `--format` | `auto` `epub` `xml` `markdown`. Default `auto` |
| `--levels` | Level names, outermost first, such as `book,chapter` |
| `-o`, `--output` | Default `./<stem>.schema.json` |
| `--force` | Overwrite an existing file |

| `reconcile` option | What it does |
| --- | --- |
| `CORPUS` | A bundle folder, a folder of `.tf` files, or an archive |
| `--schema` | **Required.** The JSON from `corpora schema` |
| `--map REF=CORPUS` | Pair a schema level with a corpus section type. Repeatable |
| `--map-file` | Read and save the confirmed mapping as JSON |
| `-y`, `--yes` | Accept the guessed mapping without asking (for CI) |
| `--level` / `--ref-level` | Compare a single level pair |
| `--label-feature` | Feature holding section labels |
| `--tolerance` | Slots a boundary may drift. Default `3` |
| `--report` / `--json` | Write a Markdown or JSON report |
| `--patch-dir` | Write append-only `.tf` patches for missing units |
| `-q`, `--quiet` | No report on screen |

</Accordion>
</Accordions>

## references [#references]

Works offline from text snapshots. A stale or ambiguous anchor fails instead of guessing.

```bash
corpora references check reference.json
corpora references retrieve target.json --snapshot target-snapshot.json
```

<Accordions>
<Accordion title="Subcommands and options">

| Subcommand | Options |
| --- | --- |
| `check REFERENCE` | Validate a reference JSON file and print it unchanged |
| `retrieve ENDPOINT` | `--snapshot` (required). Print the exact selected text |
| `select` | `--snapshot` (required), then `--quote` **or** `--start`/`--end`, and `-o` |
| `create` | `--source`, `--target`, `--source-snapshot`, `--creator` (required); `--target-snapshot`, `--relationship` (default `core:related`), `-o` |

</Accordion>
</Accordions>

## explore and graph [#explore-and-graph]

```console
$ corpora explore book-tf -o inventory
inventory
$ corpora graph book-tf -o graph
graph
```

![Recorded terminal run of corpora explore and corpora graph, listing the pages of the exported site.](/images/cli/corpora-explore.gif)

`explore` writes `inventory.json`, the node types and features of a dataset. `graph` writes a site with `index.html`, `diagram.html` and `knowledge_graph.json`. Both print the output folder on standard output and write the worker's log to standard error.

<Accordions>
<Accordion title="Options and arguments">

| Option | What it does |
| --- | --- |
| `SOURCE` | A TF folder or a bundle folder from `convert` |
| `-o`, `--output` | **Required.** A new folder for the report |
| `--report` | `explore` only: `inventory` (default), `site`, `markdown` for the site plus Markdown feature pages, or `analyze` for a model-written analysis |
| *other options* | Passed to the worker unchanged. `--report analyze` needs `--model`, and accepts `--provider` and `--cache` |

</Accordion>
</Accordions>

Both run Core's report worker. Install `corpora-report-worker` on your path or set `CORPORA_REPORT_WORKER_BIN`. Both names are new in [Corpora CLI v4.0.1](https://github.com/exegia/corpora-cli/releases/tag/v4.0.1); earlier releases look for `corpora-doc4cf` and `CORPORA_DOC4CF_BIN`. For the hosted equivalent, use [corpus reports](/api/endpoints#checks-and-conversion): send a signed-in user's token and JSON containing `operation` and `archive_base64` to `POST /v1/corpus-reports`. The response includes the report's `cache_key`, `source_digest`, and base64-encoded archive.
