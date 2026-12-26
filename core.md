# Core (https://docs.exegia.co/core)

Core defines the conversion algorithms, validation rules, corpus versions, and shared types used across the backend. The CLI runs these tools locally. API, MCP, GraphQL, and persistence adapters can reuse the same contracts. [Repository responsibilities](/api/architecture#repository-responsibilities)

<Cards>
<Card title="Services" href="/core/services" description="Find the converter, validator, reader or report service for your task." />

<Card title="Types and models" href="/core/models" description="Inspect properties and relationships, then copy or download the type." />
</Cards>

## Set up Core [#set-up-core]

<Tabs items={["Hosted API","Local tools"]}>
<Tab value="Hosted API">
Use curl and jq. [Sign in and set `USER_TOKEN`](/api/authentication#user-access-token) for validation and drafts. For public ready corpus reads, omit the bearer header.
</Tab>

<Tab value="Local tools">
[Install the CLI and Core reader](/cli#set-up-the-reader), then inspect one passage without an API account:

```bash
curl -fsSL https://docs.exegia.co/fixtures/tiny.corpus -o tiny.corpus
corpora show tiny.corpus --ref Mini --limit 1 --json
```

Look for `passages[0].text` in the result.
</Tab>
</Tabs>

## Validate an archive [#validate-an-archive]

[Create and complete a signed upload](/api/corpus-workflow#create-and-complete-a-signed-upload)
for `tiny.corpus` using your signed-in user token. Stop before importing the file.
Keep `UPLOAD_ID` and `USER_TOKEN` in the same shell. The hosted preflight accepts up
to 200,000,000 bytes. Run `corpora validate tiny.corpus` locally for a full load.

<Tabs items={["Request","Response"]}>
<Tab value="Request">
```bash
curl --fail-with-body -sS https://api.exegia.co/v1/validate \
  -H "Authorization: Bearer $USER_TOKEN" -H 'Content-Type: application/json' \
  -d "$(jq -n --arg id "$UPLOAD_ID" '{upload_id:$id}')" |
  jq '{filename,valid,verification,reasons}'
```
</Tab>

<Tab value="Response">
HTTP 200, selected fields:

```json
{"filename":"tiny.corpus","valid":true,"verification":"unverified","reasons":[]}
```
</Tab>
</Tabs>

Check `valid` even on HTTP 200. A supported but invalid archive returns `valid: false` and reasons. A missing user token returns 401. [Full validation response](/api/validate_corpus_upload_v1_validate_post)

## Read a managed corpus [#read-a-managed-corpus]

After [importing the tutorial corpus](/api/corpus-workflow), use its UUID as `CORPUS_ID`. This GET takes query parameters and has no request body. The example reads one passage from the section named `Mini`.

<Tabs items={["Request","Response"]}>
<Tab value="Request">
```bash
curl --fail-with-body -sS --get \
  "https://api.exegia.co/v1/corpora/$CORPUS_ID/content" \
  -H "Authorization: Bearer $USER_TOKEN" \
  --data-urlencode 'ref=Mini' --data 'offset=0' --data 'limit=1' |
  jq '{total, text: .passages[0].text}'
```
</Tab>

<Tab value="Response">
HTTP 200, selected fields:

```json
{"total":1,"text":"In the gap and out."}
```
</Tab>
</Tabs>

For a node, use `GET /v1/corpora/{corpus_id}/nodes/{node}`; for child sections, use `GET /v1/corpora/{corpus_id}/sections?parent=Mini`. An authorized user can read a private corpus. Public ready corpus views also accept a request with no Authorization header. [Read and edit a corpus](/api/corpus-workflow)

## Create a private working draft [#create-a-private-working-draft]

`POST /v1/ai/drafts` takes the ID of a completed conversion job owned by the signed-in user. Send JSON with `Content-Type: application/json` and the user's bearer token. The following UUIDs and digest illustrate the wire format.

<Tabs items={["Payload","Response"]}>
<Tab value="Payload">
```json
{"job_id":"00000000-0000-4000-8000-000000000001"}
```
</Tab>

<Tab value="Response">
The first request returns **201 Created**. Repeating it for the same job returns **200** and its existing draft. An unknown or inaccessible job returns **404**.

```json
{
  "id":"00000000-0000-4000-8000-000000000002",
  "corpus":"draft:00000000-0000-4000-8000-000000000002",
  "revision":"00000000-0000-4000-8000-000000000003",
  "digest":"sha256:0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef",
  "version":"1.0",
  "state":"draft",
  "archive_url":"/v1/ai/drafts/00000000-0000-4000-8000-000000000002/archive"
}
```
</Tab>
</Tabs>

Use the returned draft ID to browse its manifest, sections, nodes, content and version history. Corpus-wide suggestion changes require preview and confirmation. Undo requires a separate confirmation. The chat contract reserves HTTP 501 for a well-formed authenticated request. [Curation operations](/api/endpoints#references-and-ai)

## Document types [#document-types]

A document type decides how a converted corpus is addressed and which node types it has. Core has four, and each one counts words as slots ([corpora-core #209](https://github.com/exegia/corpora-core/pull/209), [#211](https://github.com/exegia/corpora-core/pull/211), on `main` since [#214](https://github.com/exegia/corpora-core/pull/214)).

| Type | Section address | Use for |
| --- | --- | --- |
| `book` | chapter, paragraph | A book with chapters, optionally grouped in parts |
| `scripture` | book, chapter, verse | A verse-numbered text. Chapters and verses are milestones, because sentences and paragraphs may cross them |
| `document` | section, paragraph | A single document structured by its headings. The default when no type is chosen |
| `letter` | part, paragraph | A letter: opener, body, closer and postscript |

The TEI converter takes the type that the TEI header declares, then the `--document-type` option, else `document`. It reads words from TEI `w` elements. For TEI without them, the `corpora-segment` tool ([#210](https://github.com/exegia/corpora-core/pull/210)) first adds words, sentences and clauses without changing the text. Bundles from this converter report the format `corpora-tei-to-tf/2`. The [converter README](https://github.com/exegia/corpora-core/blob/main/packages/tei-to-tf/README.md) lists every option and node type. The type model and the reasons for it are in [decision 0001](https://github.com/exegia/corpora-core/blob/main/decisions/0001-type-driven-structure.md).

Released in [Corpora CLI v4.2.0](https://github.com/exegia/corpora-cli/releases/tag/v4.2.0) and [Corpora API v1.1.2](https://github.com/exegia/corpora-api/releases/tag/v1.1.2). Projects in the database and the web app use the same four types ([corpora-data #28](https://github.com/exegia/corpora-data/pull/28), [corpora-web #143](https://github.com/exegia/corpora-web/pull/143)).

### What changed [#what-changed]

- **Slots are words.** Converted TEI and PDF bundles count one slot per word instead of one per character. Punctuation and spaces are kept on the word in the `before` and `after` features, so the full text is still reproduced exactly.
- **Node types come from the document type.** Instead of the generic `document`, `region` and `block`, a bundle has the node types its type names, such as `chapter`, `verse`, `section`, `heading`, `paragraph`, `sentence`, `clause` and `word`.
- **One segmenter for TEI and PDF.** `corpora-segment` adds `w`, `s` and `cl` elements. The TEI converter no longer splits words itself, and the PDF converter runs the segmenter on the TEI it builds.
- **Projects use the same four types.** The old classification values (`bible`, `tanakh`, `quran`, `commentary`, `lexicon` and others) are gone from the database and the web app. Scriptural projects were moved to `scripture` and the rest left unclassified.

### Why [#why]

Before this change every converter decided on its own what a section was, every route used character slots, and none produced words, sentences or clauses. A corpus could not be searched by word or sentence, and texts of the same kind came out with different structures depending on their source format.

Word slots are also much lighter. Measured on a 567,000-word text:

| | Character slots | Word slots |
| --- | --- | --- |
| Nodes | 4.51 M | 0.75 M |
| `.tf` files | 19.5 MB | 7.6 MB |
| Text-Fabric first load | 35.7 s | 7.4 s |
| Context-Fabric first load | 38.8 s | 4.5 s |

The old project classification mixed genre and tradition and had no effect on conversion. A document type now decides the structure the converter builds.

### Use it [#use-it]

Pick the type when you convert. The CLI passes options after `--` to the converter:

```bash
corpora convert psalms.xml -- --document-type scripture
corpora convert letter.xml -- --document-type letter
```

Then query by word, sentence or verse. Reference units and logical units are separate hierarchies over the same words, so a sentence that crosses a verse boundary is one sentence. Go from one hierarchy to the other with intersection (`L.i`, or `&&` in a query), not containment:

```python
for sentence in F.otype.s("sentence"):
    verses = L.i(sentence, otype="verse")  # every verse this sentence touches
```

TEI and PDF conversions in the CLI need `corpora-segment`; see [CLI setup](/cli#set-up-the-reader). The API conversion endpoints already include it. Corpora converted before this release have character slots: convert them again from source to get the new structure.

## API ownership and reference [#api-ownership-and-reference]

The supported HTTP contract is the [versioned OpenAPI](https://api.exegia.co/v1/openapi.json). Managed corpus edits use UUID-based `/v1/corpora` routes, and project reference exchange uses `/v1/projects`. The existing service owns unversioned routes, including `/convert`. Typed Core converters use `/v1/conversions`.

See the [endpoint directory](/api/endpoints) for payloads and responses, [QA guide](/core/qa-testing) for disposable fixtures, and the [Core repository](https://github.com/exegia/corpora-core) for contributor instructions.

## Troubleshooting [#troubleshooting]

<Accordions>
<Accordion title="Validation returned 200 but the archive failed">
Read `valid` and `reasons` in the response. Download a fresh [known-good archive](/fixtures/tiny.corpus) to compare. A 413 means the upload exceeded the size limit.
</Accordion>

<Accordion title="A corpus or draft returned 404">
Check the UUID, the signed-in owner, and whether the conversion completed. An inaccessible object and an unknown ID both return 404. [Status code guide](/api/testing#understand-an-error)
</Accordion>
</Accordions>