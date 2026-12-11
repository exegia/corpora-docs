"""Print the help text of every `corpora` command, to compare two CLI releases.

Run with the interpreter of an environment that has the CLI installed:

    venv/bin/python .github/scripts/cli_help.py > help.txt
"""

import os
import subprocess
import sys
from pathlib import Path

import typer
from corpora_cli.cli import app

CORPORA = Path(sys.executable).with_name("corpora")
# Fixed width and no colour, so two releases differ only where the help does.
ENV = {**os.environ, "COLUMNS": "100", "NO_COLOR": "1", "TERM": "dumb"}


def walk(group: typer.Typer, path: list[str]) -> None:
    """Print the help of a command group, then of everything registered on it."""
    show(path)
    children: list[tuple[str, typer.Typer | None]] = []
    for command in group.registered_commands:
        if not command.hidden:
            name = command.name or command.callback.__name__.replace("_", "-")
            children.append((name, None))
    for sub in group.registered_groups:
        if not sub.hidden:
            children.append((sub.name or sub.typer_instance.info.name, sub.typer_instance))
    for name, typer_app in sorted(children, key=lambda child: child[0]):
        if typer_app is None:
            show([*path, name])
        else:
            walk(typer_app, [*path, name])


def show(path: list[str]) -> None:
    result = subprocess.run(
        [CORPORA, *path, "--help"], env=ENV, capture_output=True, text=True, check=False
    )
    if result.returncode:
        sys.stderr.write(result.stderr)
        sys.exit(f"corpora {' '.join([*path, '--help'])} exited {result.returncode}")
    print(f"$ corpora {' '.join([*path, '--help'])}")
    print("\n".join(line.rstrip() for line in result.stdout.splitlines()))
    print()


if __name__ == "__main__":
    walk(app, [])
