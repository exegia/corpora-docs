# How the pieces connect (https://docs.exegia.co/api/architecture)

![A desktop or web app sends HTTPS requests to the Corpora API. The API checks identities and metadata in Supabase, reads private archive bytes from Hugging Face, and runs Corpora Core to validate or read the text.](/images/api-connections.svg)

This diagram follows the existing hosted read path. For local conversion, sidecar progress, and repository ownership, see [Repository responsibilities](#repository-responsibilities).

<Accordions>
<Accordion title="Responsibilities of each service">
| Piece | Its job |
| --- | --- |
| Desktop, website, or curl | Sends requests and displays results |
| Corpora API | Checks access, limits requests, and coordinates work |
| Supabase | Holds authentication, ownership, visibility, metadata, operation receipts, and the authoritative corpus version pointer; ingestion jobs also use private Storage |
| Hugging Face | Stores corpus archive bytes in a private repository per corpus |
| Corpora Core and its readers | Validate archives, load their structure, and return text or findings |
</Accordion>
</Accordions>

## What happens when you read a corpus? [#what-happens-when-you-read-a-corpus]

1. Your app asks for a view, such as `/v1/corpora/ID/content`.
2. The API checks current access in Supabase. Anonymous access needs a public, ready corpus.
3. The API reads the archive at the recorded immutable Hub revision and verifies its size and hash.
4. An isolated core reader loads the archive and produces the requested view.
5. The API returns JSON to your app. Successful corpus detail responses use `Cache-Control: no-store`.

An **immutable revision** names exact saved bytes. A **hash** is a fingerprint used to check that those bytes match the recorded version.

## What does public mean? [#what-does-public-mean]

**Public means anyone can read the allowed views through the API. The Hugging Face repository remains private.** The API keeps the storage credential on the server. Readers never need that credential.

Metadata revisions and content versions are different. Changing a title or visibility advances a metadata revision. Importing corpus data creates a content version. Keep the latest values returned by the API rather than guessing them.

## Repository responsibilities [#repository-responsibilities]

Corpora lets people convert source documents into corpora, validate the results, and keep track of the versions they store. This section defines who owns each part of the backend and where a conversion should run.

![In the target conversion workflow, Core supplies the CLI sidecar with tools. The sidecar reports progress and validation results to the API, which persists records using Data-owned storage contracts.](/images/backend-responsibilities.svg)

| Repository | Intended responsibility |
| --- | --- |
| `corpora-core` | Defines conversion algorithms, validation rules, corpus versioning, shared models and types, and reusable utilities. The CLI, API, MCP tools, GraphQL adapters, and database integrations can reuse those contracts. |
| `corpora-cli` | Runs Core tools on the user’s machine, from the terminal UI or as a sidecar alongside a client app. It owns CPU- or GPU-intensive conversion and validation, job progress at the execution site, and local MCP and Context-Fabric CLI integrations. |
| `corpora-api` | Authenticates requests and exposes endpoints for Core features and persisted data. It records and serves job state, sidecar-reported conversion progress, and validation results. New conversion and other compute-heavy work runs in the local sidecar. |
| `corpora-data` | Owns Supabase SDK persistence, local and remote environment configuration, migrations, and database schema versions. It manages storage for uploaded conversion inputs and corpus artifacts on Hugging Face, including the stored reference to each corpus revision. |

## From an EPUB to a saved corpus [#from-an-epub-to-a-saved-corpus]

For an EPUB import, the CLI sidecar runs Core’s converter and validator locally. The sidecar reports progress and findings to the API so an authenticated client can check the job later. When the user saves the corpus, the API checks access. Data-owned storage and schema rules govern the uploaded source, the corpus artifact on Hugging Face, and the database record that identifies its revision.

This is the intended workflow. The [API endpoint guide](/api/endpoints) documents existing hosted operations, including bounded conversion routes. Use the [CLI guide](/cli) for commands available today.

## Where do the websites fit? [#where-do-the-websites-fit]

GitHub Pages serves these guides and the interactive reference at `docs.exegia.co`. The hosted REST API and MCP services run on Vercel at `api.exegia.co/v1`. Use the search field in these guides to search the static documentation index.