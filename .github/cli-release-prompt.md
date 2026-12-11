You are updating the Corpora documentation site after a new release of the
Corpora CLI. Readers use the pages under `docs/content/cli/` to install the CLI
and run its commands, so those pages must describe the released behaviour.

The release is `{{VERSION}}`; the release before it is `{{PREVIOUS}}`.

## What you have

- `.cli-release/help.diff`: a unified diff of the help text of every command
  between the two releases. This is the most reliable record of what a reader
  can now type. `.cli-release/help-new.txt` is the full help of the new release.
- `.cli-release/release-notes.md`, `.cli-release/commits.md` and
  `.cli-release/files-changed.txt`: the release notes, commit subjects and
  changed files.
- `.cli-release/src-new/`: the CLI source at the new release, including its
  `README.md` and `install.sh`. Read the code when the help text does not
  settle how something behaves.
- `docs/content/cli/`: the guide to update. `AGENTS.md` and
  `docs/content/contributing/multi-repo-docs.mdx` describe how this site is maintained.

## What to do

1. Work out which changes a reader of the guide would notice: commands,
   options, defaults, limits, exit codes, installation, the terminal app and
   the sidecar protocol. Internal refactors, tests and CI changes are not
   documented here.
2. If nothing a reader would notice changed, edit nothing. That is a correct
   outcome; do not make cosmetic edits to justify the run.
3. Otherwise edit the pages under `docs/content/cli/` so they match the new
   release. Remove text about commands or options that no longer exist, add
   what is new where a reader would look for it, and correct examples. Follow
   the style of the surrounding page: short sentences, real commands, tables
   for options. Other pages under `docs/content/` may be edited only where
   they name a CLI command or option that changed.
4. Update the sentence on `docs/content/cli/index.mdx` that says which CLI
   release the commands ship in, so it links to
   `https://github.com/exegia/corpora-cli/releases/tag/{{VERSION}}`.
5. Only state what the help text or the source shows. If you cannot confirm a
   behaviour, leave the existing text and list it under "Needs a human" in the
   summary instead of guessing.
6. Do not edit images, `sections/`, workflow files, or anything
   outside `docs/content/` and `.cli-release/summary.md`. Do not run git or
   open a pull request; the workflow does that.

## When you finish

Write `.cli-release/summary.md` in Markdown, for the person who will review
the pull request:

- **Changed:** one bullet per page you edited, saying what you changed and
  which help-text or source change it follows from.
- **Not documented:** release changes you judged invisible to readers, in one
  line.
- **Needs a human:** anything you could not confirm, and any screenshot or
  recording that now shows outdated output.

If you edited nothing, still write the summary, with a single line explaining
why no change was needed.
