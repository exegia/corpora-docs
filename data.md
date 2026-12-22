# Data (https://docs.exegia.co/data)

Data owns the persistence contracts used by the backend. The API authenticates a save request. Data defines how that save is represented and which storage policies apply.

| When changing… | Work in Data on… |
| --- | --- |
| How a consumer connects to Supabase | SDK access and local versus remote environment configuration |
| The shape of stored data | Versioned Postgres schema changes and forward migrations |
| Where an uploaded source file goes | Supabase Storage layout and access policies for conversion inputs |
| How to retrieve a saved corpus version | Hugging Face corpus storage and the database reference to its immutable revision |

A project's `type` is one of Core's [document types](/core#document-types): `book`, `scripture`, `document` or `letter`. The hosted database rejects any other value. The previous types (`bible`, `tanakh`, `lexicon`, …) were removed on 2026-12-15 by migration `20261215080000_document_types` ([corpora-data #28](https://github.com/exegia/corpora-data/pull/28)); existing scriptural projects became `scripture`.

For a schema change, follow the repository’s [migration and bootstrap guide](https://github.com/exegia/corpora-data/blob/dev/supabase/bootstrap/README.md). Core owns the corpus format version. Data owns the database schema version. [Repository responsibilities](/api/architecture#repository-responsibilities)