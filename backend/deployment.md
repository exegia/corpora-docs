# Deployment (https://docs.exegia.co/backend/deployment)

This archived guide describes the original backend project. See the [current backend brief](/backend) and [deployed API](/api).


## Database migrations [#database-migrations]

The shared application schema is maintained in [corpora-data](https://github.com/exegia/corpora-data/tree/dev/supabase/migrations). For a fresh local database or an existing project, follow the [corpora-data bootstrap guide](https://github.com/exegia/corpora-data/blob/dev/supabase/bootstrap/README.md).

## Deploy edge functions [#deploy-edge-functions]

```bash
# Link to remote project
supabase link --project-ref <your-ref>

# Deploy functions
supabase functions deploy convert-corpus
```

## Environment variables [#environment-variables]

Production deployments need the same variables as local development, pointed at the remote project:

| Variable | Purpose |
| --- | --- |
| `SUPABASE_URL` | Supabase project URL |
| `SUPABASE_ANON_KEY` | Anon/publishable key for client-side access |
| `SUPABASE_SERVICE_ROLE_KEY` | Service role key (server/functions only) |


**Warning**

Never hardcode secrets in source files or commit service role keys to version control.
