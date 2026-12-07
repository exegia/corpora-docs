# Common Commands (https://docs.exegia.co/backend/commands)

This archived guide describes the original backend project. See the [current backend brief](/backend) and [deployed API](/api).


## Database migrations [#database-migrations]

The shared application schema is maintained in [corpora-data](https://github.com/exegia/corpora-data/tree/dev/supabase/migrations). For a fresh local database or an existing project, follow the [corpora-data bootstrap guide](https://github.com/exegia/corpora-data/blob/dev/supabase/bootstrap/README.md).

## Deno tasks [#deno-tasks]

Quick shortcuts defined in `deno.json`:

```bash
# Stack lifecycle
deno task start             # Start Supabase
deno task stop              # Stop Supabase
deno task restart           # Restart Supabase
deno task status            # Show Supabase status

# Functions
deno task functions:serve   # Serve all functions
deno task functions:check   # Type check all functions
deno task functions:deploy  # Deploy functions
deno task functions:new     # Create new function

# Development
deno task dev               # Run dev server with --watch
deno task studio            # Open Studio UI
deno task logs              # Watch function logs (debug mode)
deno task test              # Run Deno tests
```

## Direct Supabase CLI [#direct-supabase-cli]

```bash
# Functions
supabase functions serve                   # Serve all functions
deno check supabase/functions/*/index.ts   # Type check
supabase functions deploy <name>           # Deploy specific function

# Utilities
supabase start              # Start Supabase
supabase stop               # Stop Supabase
supabase status             # Show service URLs and keys
```
