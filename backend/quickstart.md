# Quickstart (https://docs.exegia.co/backend/quickstart)

This archived guide describes the original backend project. See the [current backend brief](/backend) and [deployed API](/api).

## Prerequisites [#prerequisites]

Install the required tooling:

```bash
# Install Supabase CLI
brew install supabase/tap/supabase

# Install Deno (only runtime needed)
brew install deno
```

You also need [Docker Desktop](https://www.docker.com/products/docker-desktop), which Supabase local development requires.

## Setup [#setup]

```bash
# Start Supabase
supabase start

# Get your API keys
supabase status
```

## Local development [#local-development]

```bash
# Serve Edge Functions
supabase functions serve

# Open Studio
open http://localhost:54323

# Run dev server (optional)
deno run --allow-net --allow-env index.ts
```

## Environment variables [#environment-variables]

Edge Functions automatically load environment variables from `.env.local`:

```bash
cp .env.example .env.local
```

Get the keys from `supabase status`:

```dotenv
SUPABASE_URL=http://localhost:54321
SUPABASE_ANON_KEY=your-anon-key
SUPABASE_SERVICE_ROLE_KEY=your-service-role-key
```

## Local services [#local-services]

| Service | URL |
| --- | --- |
| API | `http://localhost:54321` |
| Studio | `http://localhost:54323` |
| Database | `postgresql://localhost:54322` |
| Dev Server | `http://localhost:3000` |

## Project structure [#project-structure]

```text
exegia-backend/
├── supabase/
│   ├── functions/          # Edge Functions (Deno)
│   │   └── convert-corpus/ # Corpus conversion API
│   └── seeds/              # 30+ pre-loaded corpora
└── index.ts                # Local dev server
```

The shared application schema is maintained in [corpora-data](https://github.com/exegia/corpora-data/tree/dev/supabase/migrations). For a fresh local database or an existing project, follow the [corpora-data bootstrap guide](https://github.com/exegia/corpora-data/blob/dev/supabase/bootstrap/README.md).

## Troubleshooting [#troubleshooting]





**Supabase won't start**

    - Ensure Docker is running
    - Check ports: `lsof -i :54321,54322,54323`
    - Reset: `supabase stop && supabase start`




**Function errors**

    - Check logs: `supabase functions serve --debug`
    - Verify env vars: `cat .env.local`




**Database issues**

    - Follow the [corpora-data bootstrap guide](https://github.com/exegia/corpora-data/blob/dev/supabase/bootstrap/README.md) to create a disposable local database.
    - Connect directly: `psql postgresql://postgres:postgres@localhost:54322/postgres`







## Resources [#resources]

- [Supabase Docs](https://supabase.com/docs)
- [Deno Manual](https://docs.deno.com)
- [Text-Fabric Docs](https://annotation.github.io/text-fabric/)
