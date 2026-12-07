# Database Schema (https://docs.exegia.co/backend/database)

This archived guide describes the original backend project. See the [current backend brief](/backend) and [deployed API](/api).


## The corpora table [#the-corpora-table]

| Column | Type | Description |
| --- | --- | --- |
| `id` | `uuid` | Primary key |
| `name` | `text` | Unique identifier |
| `type` | `text` | bible, commentary, lexicon |
| `language` | `text` | hebrew, greek, arabic, etc. |
| `period` | `text` | Historical period |
| `repository` | `text` | Source URL |
| `category` | `text[]` | biblical, religious, etc. |
| `download_uri` | `text` | Storage URL |

## Example queries [#example-queries]

```sql
-- Query corpora by language
SELECT name, type, language, period
FROM corpora
WHERE language = 'hebrew'
ORDER BY created_at DESC;
```

## Security [#security]

- **Row-level security** is enabled on the `corpora` table.
- **Reads are public** — anyone with the anon key can query corpora.
- **Writes are auth-protected** — inserting, updating, or deleting rows requires authentication.

## Schema migrations [#schema-migrations]

The shared application schema is maintained in [corpora-data](https://github.com/exegia/corpora-data/tree/dev/supabase/migrations). For a fresh local database or an existing project, follow the [corpora-data bootstrap guide](https://github.com/exegia/corpora-data/blob/dev/supabase/bootstrap/README.md). The guarded baseline and subsequent migrations are in `supabase/migrations/`. The archived SQL in `supabase/history/` records migration history. Manual repairs have a separate runbook.
