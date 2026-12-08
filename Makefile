# Corpora Docs uses the release lifecycle from exegia/corpora-template.
SHELL := /bin/bash
.DEFAULT_GOAL := help
TRUNK ?= main
BUMP ?= auto
TO ?= origin/dev
export TRUNK
SCRIPTS := scripts
RELEASE := $(SCRIPTS)/release.sh

.PHONY: help ci validate-docs pack
help: ## Show this help message.
	@grep -E '^[a-zA-Z_-]+:.*?## .*$$' $(MAKEFILE_LIST) | sort \
	  | awk 'BEGIN {FS = ":.*?## "}; {printf "  \033[36m%-18s\033[0m %s\n", $$1, $$2}'

# ── checks ────────────────────────────────────────────────────────────────────
.PHONY: doctor setup fmt

doctor: ## Check the documentation build tools.
	@node --version && npm --version && python3 --version

setup: ## Install the locked site dependencies.
	npm ci --prefix docs

fmt: ## Check the patch for whitespace errors.
	git diff --check

ci: setup validate-docs ## Typecheck, build and verify the hosted documentation.
	npm run --prefix docs types:check
	npm run --prefix docs build
	python3 scripts/check_site.py docs/dist

validate-docs: ## Check docs.json parses and every page it lists exists.
	@python3 .github/scripts/validate_docs.py
	@python3 scripts/check_cli_protocol.py

pack: ci ## Package the verified GitHub Pages site for a release PR.
	@mkdir -p dist
	tar -C docs/dist -czf dist/corpora-docs.tar.gz .

.PHONY: pkg-version
pkg-version: ## Print the project version from the manifests.
	@$(SCRIPTS)/version.sh get

.PHONY: version-set
version-set: ## Write VERSION=X.Y.Z into every manifest.
	@$(SCRIPTS)/version.sh set "$(VERSION)"

.PHONY: bump-info
bump-info: ## Show the SemVer bump and next version implied by commits since the last tag (TO=origin/dev).
	@echo "latest: $$($(SCRIPTS)/semver.sh latest)"; \
	echo "bump:   $$($(SCRIPTS)/semver.sh bump $(TO))"; \
	echo "next:   v$$($(SCRIPTS)/semver.sh next auto $(TO))"

.PHONY: next-version
next-version: ## Print the next version (BUMP=auto|major|minor|patch, TO=origin/dev).
	@$(SCRIPTS)/semver.sh next $(BUMP) $(TO)

.PHONY: changelog
changelog: ## Print the CHANGELOG section for VERSION=X.Y.Z from TO (default origin/dev).
	@$(SCRIPTS)/changelog.sh section "$(VERSION)" $(TO)

.PHONY: release-notes
release-notes: ## Print "- subject" lines for RANGE (default origin/main..HEAD).
	@$(RELEASE) release-notes

.PHONY: pr-guard
pr-guard: ## Validate a PR's base, branch name and title (env: BASE, HEAD, TITLE).
	@$(SCRIPTS)/pr-guard.sh

.PHONY: bootstrap-lanes
bootstrap-lanes: ## Create origin/dev and origin/next if they do not exist.
	@$(RELEASE) bootstrap-lanes

.PHONY: promote-pr
promote-pr: ## Open or refresh the dev -> next PR (env: VERSION, BUMP).
	@$(RELEASE) promote-pr

.PHONY: cut-release
cut-release: ## Cut or refresh release/v<VERSION> from origin/next (env: VERSION).
	@$(RELEASE) cut-release

.PHONY: release-branch
release-branch: cut-release ## Alias of cut-release.

.PHONY: release-pr
release-pr: ## Open or refresh the draft release PR into main (env: BRANCH).
	@$(RELEASE) release-pr

.PHONY: tag-release
tag-release: ## Tag HEAD as v<project version> and publish the GitHub Release.
	@$(RELEASE) tag-release

.PHONY: delete-branch
delete-branch: ## Delete a remote branch, tolerating one already gone (env: BRANCH).
	@$(RELEASE) delete-branch

.PHONY: sync-lanes
sync-lanes: ## Merge main back into next and dev via PRs.
	@$(RELEASE) sync-lanes

.PHONY: cleanup-cycle
cleanup-cycle: ## Delete remote feature branches merged into dev and stale release/v*.
	@$(RELEASE) cleanup-cycle

.PHONY: rulesets-diff
rulesets-diff: ## List the rulesets GitHub currently has, by id and name.
	@.github/scripts/apply-rulesets.sh diff

.PHONY: rulesets-apply
rulesets-apply: ## Push .github/rulesets/*.json to GitHub (BYPASS_ACTORS_JSON optional).
	@.github/scripts/apply-rulesets.sh apply
