# Sidecar (https://docs.exegia.co/cli/sidecar)

For the desktop app, not for typing by hand. It serves EPUB jobs as newline-delimited JSON on stdin/stdout.

```bash
corpora sidecar --protocol 1
```

Job options are `repair` and `max_slots`, with the same meaning and defaults as `convert`. See the [protocol](/cli/sidecar-protocol-v1).
