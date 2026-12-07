# Global options (https://docs.exegia.co/cli/globals)

| Option | Purpose |
| --- | --- |
| `-h`, `--help` | List commands at the root or options for one subcommand. |
| `--show-completion` | Print the completion script for the current shell. |
| `--install-completion` | Install completion for the current shell. |

```bash
corpora --help
corpora show --help
```

Set `CORPORA_CORE_PYTHON` and `CORPORA_VALIDATE_BIN` to use the [local reader](/cli#set-up-the-reader). Flags such as `--json` belong to the individual commands that list them.
