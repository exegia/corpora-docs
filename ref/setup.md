# Setup (https://docs.exegia.co/ref/setup)

## As a consumer [#as-a-consumer]

Add the private repository as a submodule that follows `main`, then install the Python package from that path:

```bash
git submodule add -b main https://github.com/exegia/corpora-ref.git <path>
git submodule update --remote <path>   # move the pin to the latest main
pip install <path-to-submodule>
```

There are no releases. Your app's lockstep is the submodule's commit SHA. To update it, move the pin, review the diff, and commit the new gitlink.

The repository is private. Consumer CI needs a token that can read `exegia/corpora-ref`; the default `GITHUB_TOKEN` only reads the repository where the workflow runs. Store a read token as a GitHub Actions secret and pass it to checkout:

```yaml
- uses: actions/checkout@v4
  with:
    submodules: true
    token: ${{ secrets.CORPORA_REF_READ_TOKEN }}
```

The token belongs in the repository's Actions secrets. A fine-grained PAT or GitHub App token needs read access to the private submodule. Do not put the token in the workflow file.

[`corpora-cli/.gitmodules`](https://github.com/exegia/corpora-cli/blob/main/.gitmodules) is the worked example: it pins `corpora-ref` at the repository's `main` branch.

## As an editor [#as-an-editor]

Clone the repo and install its hooks:

```bash
git clone https://github.com/exegia/corpora-ref.git
cd corpora-ref
make hooks
```

`make ci` runs pre-commit on all files and `uv run pytest`. `make test` runs the Python tests. `make oracle` runs differential tests against the GPL PyPI CITE stack as a **development-only test oracle**; it skips when that stack is absent and needs no network. corpora-ref itself has no runtime dependencies. Do not install the GPL stack to use the library.

Branch from `dev` as `<type>/<slug>`. Use a Conventional Commit PR title and target `dev`. `main` accepts `dev` through a merge commit. Never commit credentials or bypass hooks with `--no-verify`.

The build is tracked in the [corpora-ref issue list](https://github.com/exegia/corpora-ref/issues).