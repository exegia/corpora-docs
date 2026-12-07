# Data (https://docs.exegia.co/data)

Data owns the persistence contracts used by the backend. The API authenticates a save request. Data defines how that save is represented and which storage policies apply.

| When changing… | Work in Data on… |
| --- | --- |
| How a consumer connects to Supabase | SDK access and local versus remote environment configuration |
| The shape of stored data | Versioned Postgres schema changes and forward migrations |
| Where an uploaded source file goes | Supabase Storage layout and access policies for conversion inputs |
| How to retrieve a saved corpus version | Hugging Face corpus storage and the database reference to its immutable revision |

For a schema change, follow the repository’s [migration and bootstrap guide](https://github.com/exegia/corpora-data/blob/dev/supabase/bootstrap/README.md). Core owns the corpus format version. Data owns the database schema version. [Backend project brief](/backend)
