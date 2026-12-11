# Sidecar (https://docs.exegia.co/cli/sidecar)

For the desktop app, not for typing by hand. It serves EPUB jobs as newline-delimited JSON on stdin/stdout.

```bash
corpora sidecar --protocol 1
```

Job options are `repair` and `max_slots`, with the same meaning and defaults as `convert`. See the [protocol](/cli/sidecar-protocol-v1).

A client that runs one conversion per process can spawn `sidecar convert` instead. It takes the same arguments as `corpora convert` and prints one JSON event per line.

```bash
corpora sidecar convert book.epub -o book-tf --save-job
corpora sidecar job "$JOB_ID"
corpora sidecar job "$JOB_ID" -o book.zip
```

`sidecar job` reads a [saved job's](/cli#save-an-epub-job) progress, or with `-o` downloads its verified bundle to a new file.
